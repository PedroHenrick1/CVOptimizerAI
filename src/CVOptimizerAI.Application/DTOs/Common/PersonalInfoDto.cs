namespace CVOptimizerAI.Application.DTOs.Common;

public record PersonalInfoDto(
    string FullName,
    string? Email,
    string? PhoneNumber,
    string? Location,
    string? LinkedInUrl,
    string? GitHubUrl,
    string? PortfolioUrl
);
