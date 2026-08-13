namespace CVOptimizerAI.Application.DTOs.Common;

public record EducationDto(
    string Institution,
    string Degree,
    string? FieldOfStudy,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsInProgress,
    string? Description
);

public record SkillDto(
    string Name,
    string Category,
    string? Level
);

public record CertificationDto(
    string Name,
    string IssuingOrganization,
    DateTime? IssueDate,
    DateTime? ExpirationDate,
    string? CredentialUrl
);
