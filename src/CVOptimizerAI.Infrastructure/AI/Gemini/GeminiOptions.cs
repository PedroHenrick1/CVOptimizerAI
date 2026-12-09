namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiOptions
{
    public const string SectionName = "GeminiSettings";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-4-hydrogen";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
    public int MaxOutputTokens { get; set; } = 32768;
}
