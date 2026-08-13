using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class MatchScore : ValueObject
{
    public int OverallScore { get; }
    public int SkillsScore { get; }
    public int ExperienceScore { get; }
    public int KeywordsScore { get; }

    public MatchScore(int overallScore, int skillsScore, int experienceScore, int keywordsScore)
    {
        ValidateScoreRange(overallScore, nameof(overallScore));
        ValidateScoreRange(skillsScore, nameof(skillsScore));
        ValidateScoreRange(experienceScore, nameof(experienceScore));
        ValidateScoreRange(keywordsScore, nameof(keywordsScore));

        OverallScore = overallScore;
        SkillsScore = skillsScore;
        ExperienceScore = experienceScore;
        KeywordsScore = keywordsScore;
    }

    private static void ValidateScoreRange(int score, string paramName)
    {
        if (score < 0 || score > 100)
            throw new DomainException($"A pontuação '{paramName}' deve estar entre 0 e 100.");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return OverallScore;
        yield return SkillsScore;
        yield return ExperienceScore;
        yield return KeywordsScore;
    }
}
