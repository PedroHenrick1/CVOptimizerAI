using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class Education : ValueObject
{
    public string Institution { get; }
    public string Degree { get; }
    public string? FieldOfStudy { get; }
    public DateTime? StartDate { get; }
    public DateTime? EndDate { get; }
    public bool IsInProgress { get; }
    public string? Description { get; }

    public Education(
        string institution,
        string degree,
        string? fieldOfStudy = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool isInProgress = false,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(institution))
            throw new DomainException("A instituição de ensino é obrigatória.");

        if (string.IsNullOrWhiteSpace(degree))
            throw new DomainException("O grau/curso de formação é obrigatório.");

        if (startDate.HasValue && endDate.HasValue && endDate < startDate && !isInProgress)
            throw new DomainException("A data de término da formação não pode ser anterior à data de início.");

        Institution = institution.Trim();
        Degree = degree.Trim();
        FieldOfStudy = fieldOfStudy?.Trim();
        StartDate = startDate;
        EndDate = isInProgress ? null : endDate;
        IsInProgress = isInProgress;
        Description = description?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Institution.ToLowerInvariant();
        yield return Degree.ToLowerInvariant();
        yield return FieldOfStudy?.ToLowerInvariant();
        yield return StartDate;
        yield return EndDate;
        yield return IsInProgress;
    }
}
