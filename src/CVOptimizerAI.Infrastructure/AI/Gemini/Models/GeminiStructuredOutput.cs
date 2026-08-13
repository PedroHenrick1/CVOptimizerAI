using System.Text.Json.Serialization;

namespace CVOptimizerAI.Infrastructure.AI.Gemini.Models;

public class GeminiStructuredOptimizationResult
{
    [JsonPropertyName("score")]
    public GeminiScoreOutput Score { get; set; } = new();

    [JsonPropertyName("feedback")]
    public GeminiFeedbackOutput Feedback { get; set; } = new();

    [JsonPropertyName("optimizedSummary")]
    public string OptimizedSummary { get; set; } = string.Empty;

    [JsonPropertyName("optimizedExperiences")]
    public List<GeminiExperienceOutput> OptimizedExperiences { get; set; } = new();

    [JsonPropertyName("optimizedSkills")]
    public List<GeminiSkillOutput> OptimizedSkills { get; set; } = new();

    [JsonPropertyName("optimizedMarkdown")]
    public string OptimizedMarkdown { get; set; } = string.Empty;
}

public class GeminiScoreOutput
{
    [JsonPropertyName("overallScore")]
    public int OverallScore { get; set; }

    [JsonPropertyName("skillsScore")]
    public int SkillsScore { get; set; }

    [JsonPropertyName("experienceScore")]
    public int ExperienceScore { get; set; }

    [JsonPropertyName("keywordsScore")]
    public int KeywordsScore { get; set; }
}

public class GeminiFeedbackOutput
{
    [JsonPropertyName("keyStrengths")]
    public List<string> KeyStrengths { get; set; } = new();

    [JsonPropertyName("missingSkills")]
    public List<string> MissingSkills { get; set; } = new();

    [JsonPropertyName("missingKeywords")]
    public List<string> MissingKeywords { get; set; } = new();

    [JsonPropertyName("improvementSuggestions")]
    public List<string> ImprovementSuggestions { get; set; } = new();

    [JsonPropertyName("atsOptimizationNotes")]
    public string? AtsOptimizationNotes { get; set; }
}

public class GeminiExperienceOutput
{
    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("position")]
    public string Position { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string? Location { get; set; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }

    [JsonPropertyName("isCurrentRole")]
    public bool IsCurrentRole { get; set; }

    [JsonPropertyName("keyAchievements")]
    public List<string> KeyAchievements { get; set; } = new();

    [JsonPropertyName("technologiesUsed")]
    public List<string> TechnologiesUsed { get; set; } = new();
}

public class GeminiSkillOutput
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = "Technical";

    [JsonPropertyName("level")]
    public string? Level { get; set; }
}
