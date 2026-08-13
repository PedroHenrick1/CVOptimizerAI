using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.ValueObjects;

namespace CVOptimizerAI.Domain.Interfaces;

public record AiOptimizationOutput(
    MatchScore Score,
    AnalysisFeedback Feedback,
    string OptimizedSummary,
    IReadOnlyList<WorkExperience> OptimizedExperiences,
    IReadOnlyList<Skill> OptimizedSkills,
    string OptimizedMarkdown
);

public interface IAiResumeOptimizer
{
    Task<AiOptimizationOutput> OptimizeResumeAsync(
        Resume resume,
        JobPosition jobPosition,
        CancellationToken cancellationToken = default);

    Task<Resume> ParseResumeFromRawTextAsync(
        string originalFileName,
        string rawText,
        CancellationToken cancellationToken = default);
}
