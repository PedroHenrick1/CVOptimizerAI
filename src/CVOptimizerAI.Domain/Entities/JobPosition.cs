using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Enums;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.Entities;

public class JobPosition : Entity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? CompanyName { get; private set; }
    public SeniorityLevel Seniority { get; private set; }
    public string? Location { get; private set; }

    // Construtor protegido para ORM / serialização
    protected JobPosition() { }

    public JobPosition(
        string title,
        string description,
        string? companyName = null,
        SeniorityLevel seniority = SeniorityLevel.NotSpecified,
        string? location = null)
    {
        SetTitle(title);
        SetDescription(description);
        CompanyName = companyName?.Trim();
        Seniority = seniority;
        Location = location?.Trim();
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("O título da vaga é obrigatório.");

        Title = title.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("A descrição da vaga é obrigatória.");

        Description = description.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string? companyName,
        SeniorityLevel seniority,
        string? location)
    {
        CompanyName = companyName?.Trim();
        Seniority = seniority;
        Location = location?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
