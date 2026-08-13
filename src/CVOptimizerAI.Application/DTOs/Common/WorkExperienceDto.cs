namespace CVOptimizerAI.Application.DTOs.Common;

public record WorkExperienceDto(
    string CompanyName,
    string Position,
    string Description,
    string? Location,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsCurrentRole,
    IReadOnlyList<string> KeyAchievements,
    IReadOnlyList<string> TechnologiesUsed
);
