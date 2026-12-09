using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class WorkExperience : ValueObject
{
    public string CompanyName { get; }
    public string Position { get; }
    public string? Location { get; }
    public DateTime? StartDate { get; }
    public DateTime? EndDate { get; }
    public bool IsCurrentRole { get; }
    public string Description { get; }
    public IReadOnlyList<string> KeyAchievements { get; }
    public IReadOnlyList<string> TechnologiesUsed { get; }

    public WorkExperience(
        string companyName,
        string position,
        string description,
        string? location = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool isCurrentRole = false,
        IReadOnlyList<string>? keyAchievements = null,
        IReadOnlyList<string>? technologiesUsed = null)
    {
        if (string.IsNullOrWhiteSpace(companyName))
            throw new DomainException("O nome da empresa é obrigatório na experiência profissional.");

        if (string.IsNullOrWhiteSpace(position))
            throw new DomainException("O cargo/posição é obrigatório na experiência profissional.");

        if (startDate.HasValue && endDate.HasValue && endDate < startDate && !isCurrentRole)
            throw new DomainException("A data final da experiência não pode ser anterior à data de início.");

        CompanyName = companyName.Trim();
        Position = position.Trim();
        Description = description?.Trim() ?? string.Empty;
        Location = location?.Trim();
        StartDate = startDate;
        EndDate = isCurrentRole ? null : endDate;
        IsCurrentRole = isCurrentRole;
        KeyAchievements = keyAchievements?.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a.Trim()).ToList().AsReadOnly()
                          ?? new List<string>().AsReadOnly();
        TechnologiesUsed = technologiesUsed?.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToList().AsReadOnly()
                           ?? new List<string>().AsReadOnly();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return CompanyName.ToLowerInvariant();
        yield return Position.ToLowerInvariant();
        yield return StartDate;
        yield return EndDate;
        yield return IsCurrentRole;
    }
}
