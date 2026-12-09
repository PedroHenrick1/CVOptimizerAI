using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using CVOptimizerAI.Domain.Exceptions;
using CVOptimizerAI.Infrastructure.AI.Gemini.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiApiClient
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;
    private readonly ILogger<GeminiApiClient> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public GeminiApiClient(
        HttpClient httpClient,
        IOptions<GeminiOptions> options,
        ILogger<GeminiApiClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<T> GenerateStructuredContentAsync<T>(
        string systemInstruction,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new DomainException("A chave de API do Google Gemini (ApiKey) não foi configurada. Defina-a em 'GeminiSettings:ApiKey' ou na variável de ambiente correspondente.");
        }

        var requestUrl = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.Model}:generateContent?key={_options.ApiKey}";

        var requestBody = new GeminiGenerateRequest
        {
            SystemInstruction = new GeminiContent(systemInstruction),
            Contents = new List<GeminiContent>
            {
                new(userPrompt, "user")
            },
            GenerationConfig = new GeminiGenerationConfig
            {
                Temperature = 0.2,
                MaxOutputTokens = _options.MaxOutputTokens > 0 ? _options.MaxOutputTokens : null,
                ResponseMimeType = "application/json"
            }
        };

        try
        {
            _logger.LogInformation("Enviando requisição para a API do Gemini (Modelo: {Model})...", _options.Model);

            var response = await _httpClient.PostAsJsonAsync(requestUrl, requestBody, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Erro na API do Gemini: Status {StatusCode}, Conteúdo: {Content}", response.StatusCode, responseContent);
                var errorResponse = TryDeserialize<GeminiGenerateResponse>(responseContent);
                var message = errorResponse?.Error?.Message ?? responseContent;
                throw new DomainException($"Erro na resposta do Gemini ({response.StatusCode}): {message}");
            }

            var geminiResponse = TryDeserialize<GeminiGenerateResponse>(responseContent)
                ?? throw new DomainException("Não foi possível desserializar a resposta da API do Gemini.");

            var candidate = geminiResponse.Candidates?.FirstOrDefault()
                ?? throw new DomainException("A API do Gemini não retornou nenhum candidato de resposta.");

            if (string.Equals(candidate.FinishReason, "MAX_TOKENS", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Resposta do Gemini truncada por limite de tokens (MaxOutputTokens={MaxTokens}).", _options.MaxOutputTokens);
                throw new DomainException(
                    $"A resposta do Gemini foi truncada pelo limite de tokens de saída ({_options.MaxOutputTokens}). " +
                    "Aumente 'GeminiSettings:MaxOutputTokens' ou reduza o tamanho do currículo/vaga.");
            }

            // Modelos recentes podem dividir a resposta em várias partes e incluir partes de raciocínio (thought).
            var answerParts = candidate.Content?.Parts?
                .Where(p => p.Thought != true && !string.IsNullOrEmpty(p.Text))
                .Select(p => p.Text)
                .ToList();

            if (answerParts is null || answerParts.Count == 0)
                throw new DomainException($"A resposta gerada pelo Gemini está vazia (finishReason: {candidate.FinishReason ?? "desconhecido"}).");

            var rawText = string.Concat(answerParts);

            var cleanJson = CleanJsonText(rawText);

            var result = JsonSerializer.Deserialize<T>(cleanJson, JsonOptions)
                ?? throw new DomainException("Falha ao converter o JSON retornado pelo Gemini para o tipo especificado.");

            return result;
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exceção ao comunicar com a API do Gemini.");
            throw new DomainException($"Falha de comunicação com o serviço Gemini: {ex.Message}", ex);
        }
    }

    private static string CleanJsonText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var clean = text.Trim();

        // Remove blocos ```json ... ``` ou ``` ... ``` se o Gemini incluir markdown
        clean = Regex.Replace(clean, @"^```(?:json)?\s*", "", RegexOptions.IgnoreCase);
        clean = Regex.Replace(clean, @"\s*```$", "", RegexOptions.IgnoreCase);

        return clean.Trim();
    }

    private static T? TryDeserialize<T>(string json) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }
}
