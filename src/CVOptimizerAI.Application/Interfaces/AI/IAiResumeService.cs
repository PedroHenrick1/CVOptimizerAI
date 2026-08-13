using CVOptimizerAI.Application.Common;
using CVOptimizerAI.Application.DTOs.Common;

namespace CVOptimizerAI.Application.Interfaces.AI;

public record AiOptimizationResultDto(
    MatchScoreDto Score,
    AnalysisFeedbackDto Feedback,
    string OptimizedSummary,
    IReadOnlyList<WorkExperienceDto> OptimizedExperiences,
    IReadOnlyList<SkillDto> OptimizedSkills,
    string OptimizedMarkdown
);

public interface IAiResumeService
{
    Task<Result<AiOptimizationResultDto>> OptimizeResumeAsync(
        string resumeRawText,
        string jobTitle,
        string jobDescription,
        CancellationToken cancellationToken = default);

    Task<Result<MatchScoreDto>> CalculateMatchScoreAsync(
        string resumeRawText,
        string jobDescription,
        CancellationToken cancellationToken = default);

    Task<Result<AnalysisFeedbackDto>> GenerateFeedbackAsync(
        string resumeRawText,
        string jobDescription,
        CancellationToken cancellationToken = default);

    Task<Result<string>> GenerateOptimizedSummaryAsync(
        string currentSummary,
        string jobDescription,
        CancellationToken cancellationToken = default);
}
