namespace CVOptimizerAI.Application.DTOs.Common;

public record MatchScoreDto(
    int OverallScore,
    int SkillsScore,
    int ExperienceScore,
    int KeywordsScore
);

public record AnalysisFeedbackDto(
    IReadOnlyList<string> KeyStrengths,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> MissingKeywords,
    IReadOnlyList<string> ImprovementSuggestions,
    string? AtsOptimizationNotes
);
