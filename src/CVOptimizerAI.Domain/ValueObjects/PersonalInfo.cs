using System.Text.RegularExpressions;
using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class PersonalInfo : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string FullName { get; }
    public string? Email { get; }
    public string? PhoneNumber { get; }
    public string? Location { get; }
    public string? LinkedInUrl { get; }
    public string? GitHubUrl { get; }
    public string? PortfolioUrl { get; }

    public PersonalInfo(
        string fullName,
        string? email = null,
        string? phoneNumber = null,
        string? location = null,
        string? linkedInUrl = null,
        string? gitHubUrl = null,
        string? portfolioUrl = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("O nome completo é obrigatório.");

        if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email.Trim()))
            throw new DomainException("O e-mail informado é inválido.");

        FullName = fullName.Trim();
        Email = email?.Trim();
        PhoneNumber = phoneNumber?.Trim();
        Location = location?.Trim();
        LinkedInUrl = linkedInUrl?.Trim();
        GitHubUrl = gitHubUrl?.Trim();
        PortfolioUrl = portfolioUrl?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FullName.ToLowerInvariant();
        yield return Email?.ToLowerInvariant();
        yield return PhoneNumber;
        yield return Location?.ToLowerInvariant();
        yield return LinkedInUrl?.ToLowerInvariant();
        yield return GitHubUrl?.ToLowerInvariant();
        yield return PortfolioUrl?.ToLowerInvariant();
    }
}
