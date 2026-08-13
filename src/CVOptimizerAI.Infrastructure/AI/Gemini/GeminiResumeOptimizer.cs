using CVOptimizerAI.Application.Interfaces.AI;
using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.Enums;
using CVOptimizerAI.Domain.Interfaces;
using CVOptimizerAI.Domain.ValueObjects;
using CVOptimizerAI.Infrastructure.AI.Gemini.Models;

namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiResumeOptimizer : IAiResumeOptimizer
{
    private readonly GeminiApiClient _geminiClient;
    private readonly IAiPromptBuilder _promptBuilder;

    public GeminiResumeOptimizer(GeminiApiClient geminiClient, IAiPromptBuilder promptBuilder)
    {
        _geminiClient = geminiClient;
        _promptBuilder = promptBuilder;
    }

    public async Task<AiOptimizationOutput> OptimizeResumeAsync(
        Resume resume,
        JobPosition jobPosition,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = _promptBuilder.BuildOptimizationSystemPrompt();
        var userPrompt = _promptBuilder.BuildOptimizationUserPrompt(
            resume.RawText,
            jobPosition.Title,
            jobPosition.Description);

        var structuredResult = await _geminiClient.GenerateStructuredContentAsync<GeminiStructuredOptimizationResult>(
            systemPrompt,
            userPrompt,
            cancellationToken);

        var matchScore = new MatchScore(
            structuredResult.Score.OverallScore,
            structuredResult.Score.SkillsScore,
            structuredResult.Score.ExperienceScore,
            structuredResult.Score.KeywordsScore);

        var feedback = new AnalysisFeedback(
            structuredResult.Feedback.KeyStrengths,
            structuredResult.Feedback.MissingSkills,
            structuredResult.Feedback.MissingKeywords,
            structuredResult.Feedback.ImprovementSuggestions,
            structuredResult.Feedback.AtsOptimizationNotes);

        var optimizedExperiences = structuredResult.OptimizedExperiences.Select(exp =>
        {
            DateTime? startDate = DateTime.TryParse(exp.StartDate, out var sDate) ? sDate : null;
            DateTime? endDate = DateTime.TryParse(exp.EndDate, out var eDate) ? eDate : null;

            return new WorkExperience(
                exp.CompanyName,
                exp.Position,
                exp.Description,
                exp.Location,
                startDate,
                endDate,
                exp.IsCurrentRole,
                exp.KeyAchievements,
                exp.TechnologiesUsed);
        }).ToList();

        var optimizedSkills = structuredResult.OptimizedSkills.Select(s =>
        {
            var category = Enum.TryParse<SkillCategory>(s.Category, true, out var parsedCategory)
                ? parsedCategory
                : SkillCategory.Technical;

            return new Skill(s.Name, category, s.Level);
        }).ToList();

        return new AiOptimizationOutput(
            matchScore,
            feedback,
            structuredResult.OptimizedSummary,
            optimizedExperiences.AsReadOnly(),
            optimizedSkills.AsReadOnly(),
            structuredResult.OptimizedMarkdown);
    }

    public Task<Resume> ParseResumeFromRawTextAsync(
        string originalFileName,
        string rawText,
        CancellationToken cancellationToken = default)
    {
        var resume = new Resume(originalFileName, rawText);
        return Task.FromResult(resume);
    }
}
