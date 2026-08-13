using CVOptimizerAI.Application.Common;
using CVOptimizerAI.Application.DTOs.Common;
using CVOptimizerAI.Application.Interfaces.AI;
using CVOptimizerAI.Infrastructure.AI.Gemini.Models;

namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiAiResumeService : IAiResumeService
{
    private readonly GeminiApiClient _geminiClient;
    private readonly IAiPromptBuilder _promptBuilder;

    public GeminiAiResumeService(GeminiApiClient geminiClient, IAiPromptBuilder promptBuilder)
    {
        _geminiClient = geminiClient;
        _promptBuilder = promptBuilder;
    }

    public async Task<Result<AiOptimizationResultDto>> OptimizeResumeAsync(
        string resumeRawText,
        string jobTitle,
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var systemPrompt = _promptBuilder.BuildOptimizationSystemPrompt();
            var userPrompt = _promptBuilder.BuildOptimizationUserPrompt(resumeRawText, jobTitle, jobDescription);

            var result = await _geminiClient.GenerateStructuredContentAsync<GeminiStructuredOptimizationResult>(
                systemPrompt,
                userPrompt,
                cancellationToken);

            var dto = new AiOptimizationResultDto(
                new MatchScoreDto(
                    result.Score.OverallScore,
                    result.Score.SkillsScore,
                    result.Score.ExperienceScore,
                    result.Score.KeywordsScore),
                new AnalysisFeedbackDto(
                    result.Feedback.KeyStrengths,
                    result.Feedback.MissingSkills,
                    result.Feedback.MissingKeywords,
                    result.Feedback.ImprovementSuggestions,
                    result.Feedback.AtsOptimizationNotes),
                result.OptimizedSummary,
                result.OptimizedExperiences.Select(exp => new WorkExperienceDto(
                    exp.CompanyName,
                    exp.Position,
                    exp.Description,
                    exp.Location,
                    DateTime.TryParse(exp.StartDate, out var sDate) ? sDate : null,
                    DateTime.TryParse(exp.EndDate, out var eDate) ? eDate : null,
                    exp.IsCurrentRole,
                    exp.KeyAchievements,
                    exp.TechnologiesUsed)).ToList(),
                result.OptimizedSkills.Select(s => new SkillDto(
                    s.Name,
                    s.Category,
                    s.Level)).ToList(),
                result.OptimizedMarkdown);

            return Result<AiOptimizationResultDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<AiOptimizationResultDto>.Failure($"Erro ao processar otimização com Gemini: {ex.Message}");
        }
    }

    public async Task<Result<MatchScoreDto>> CalculateMatchScoreAsync(
        string resumeRawText,
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var systemPrompt = _promptBuilder.BuildScoreSystemPrompt();
            var userPrompt = _promptBuilder.BuildScoreUserPrompt(resumeRawText, jobDescription);

            var result = await _geminiClient.GenerateStructuredContentAsync<GeminiScoreOutput>(
                systemPrompt,
                userPrompt,
                cancellationToken);

            var scoreDto = new MatchScoreDto(
                result.OverallScore,
                result.SkillsScore,
                result.ExperienceScore,
                result.KeywordsScore);

            return Result<MatchScoreDto>.Success(scoreDto);
        }
        catch (Exception ex)
        {
            return Result<MatchScoreDto>.Failure($"Erro ao calcular score de compatibilidade: {ex.Message}");
        }
    }

    public async Task<Result<AnalysisFeedbackDto>> GenerateFeedbackAsync(
        string resumeRawText,
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var optResult = await OptimizeResumeAsync(resumeRawText, "Vaga Alvo", jobDescription, cancellationToken);
            if (optResult.IsFailure || optResult.Value is null)
                return Result<AnalysisFeedbackDto>.Failure(optResult.Error ?? "Falha ao gerar feedback.");

            return Result<AnalysisFeedbackDto>.Success(optResult.Value.Feedback);
        }
        catch (Exception ex)
        {
            return Result<AnalysisFeedbackDto>.Failure($"Erro ao gerar feedback: {ex.Message}");
        }
    }

    public async Task<Result<string>> GenerateOptimizedSummaryAsync(
        string currentSummary,
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var systemPrompt = "Você é um redator sênior de currículos. Reescreva o resumo profissional fornecido para maximizar a aderência à vaga. Retorne estritamente o texto do resumo reformulado.";
            var userPrompt = $"Resumo Atual:\n{currentSummary}\n\nVaga:\n{jobDescription}";

            // Chamada direta
            var result = await _geminiClient.GenerateStructuredContentAsync<GeminiStructuredOptimizationResult>(
                systemPrompt,
                userPrompt,
                cancellationToken);

            return Result<string>.Success(result.OptimizedSummary);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Erro ao reformular resumo: {ex.Message}");
        }
    }
}
