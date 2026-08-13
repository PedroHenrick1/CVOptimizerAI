using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class Certification : ValueObject
{
    public string Name { get; }
    public string IssuingOrganization { get; }
    public DateTime? IssueDate { get; }
    public DateTime? ExpirationDate { get; }
    public string? CredentialUrl { get; }

    public Certification(
        string name,
        string issuingOrganization,
        DateTime? issueDate = null,
        DateTime? expirationDate = null,
        string? credentialUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome da certificação é obrigatório.");

        if (string.IsNullOrWhiteSpace(issuingOrganization))
            throw new DomainException("A organização emissora da certificação é obrigatória.");

        Name = name.Trim();
        IssuingOrganization = issuingOrganization.Trim();
        IssueDate = issueDate;
        ExpirationDate = expirationDate;
        CredentialUrl = credentialUrl?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name.ToLowerInvariant();
        yield return IssuingOrganization.ToLowerInvariant();
        yield return IssueDate;
    }
}
