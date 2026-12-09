using CVOptimizerAI.Domain.Common;

namespace CVOptimizerAI.Domain.ValueObjects;

public class AnalysisFeedback : ValueObject
{
    public IReadOnlyList<string> KeyStrengths { get; }
    public IReadOnlyList<string> MissingSkills { get; }
    public IReadOnlyList<string> MissingKeywords { get; }
    public IReadOnlyList<string> ImprovementSuggestions { get; }
    public string? AtsOptimizationNotes { get; }

    public AnalysisFeedback(
        IReadOnlyList<string>? keyStrengths = null,
        IReadOnlyList<string>? missingSkills = null,
        IReadOnlyList<string>? missingKeywords = null,
        IReadOnlyList<string>? improvementSuggestions = null,
        string? atsOptimizationNotes = null)
    {
        KeyStrengths = keyStrengths?.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList().AsReadOnly()
                       ?? new List<string>().AsReadOnly();

        MissingSkills = missingSkills?.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList().AsReadOnly()
                        ?? new List<string>().AsReadOnly();

        MissingKeywords = missingKeywords?.Where(k => !string.IsNullOrWhiteSpace(k)).Select(k => k.Trim()).ToList().AsReadOnly()
                          ?? new List<string>().AsReadOnly();

        ImprovementSuggestions = improvementSuggestions?.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList().AsReadOnly()
                                 ?? new List<string>().AsReadOnly();

        AtsOptimizationNotes = atsOptimizationNotes?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return string.Join("|", KeyStrengths);
        yield return string.Join("|", MissingSkills);
        yield return string.Join("|", MissingKeywords);
        yield return string.Join("|", ImprovementSuggestions);
        yield return AtsOptimizationNotes;
    }
}
