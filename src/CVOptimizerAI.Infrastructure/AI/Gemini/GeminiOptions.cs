namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiOptions
{
    public const string SectionName = "GeminiSettings";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-1.5-pro";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
}
