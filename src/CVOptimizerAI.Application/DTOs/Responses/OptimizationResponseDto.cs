using CVOptimizerAI.Application.DTOs.Common;
using CVOptimizerAI.Domain.Enums;

namespace CVOptimizerAI.Application.DTOs.Responses;

public class OptimizationResponseDto
{
    public Guid SessionId { get; set; }
    public Guid ResumeId { get; set; }
    public Guid JobPositionId { get; set; }
    public OptimizationStatus Status { get; set; }

    public MatchScoreDto? Score { get; set; }
    public AnalysisFeedbackDto? Feedback { get; set; }

    public string? OptimizedSummary { get; set; }
    public IReadOnlyList<WorkExperienceDto> OptimizedExperiences { get; set; } = new List<WorkExperienceDto>();
    public IReadOnlyList<SkillDto> OptimizedSkills { get; set; } = new List<SkillDto>();
    public string? OptimizedMarkdownContent { get; set; }
    public string? OptimizedPdfPath { get; set; }
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
