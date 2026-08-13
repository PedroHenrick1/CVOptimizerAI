using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Exceptions;
using CVOptimizerAI.Domain.ValueObjects;

namespace CVOptimizerAI.Domain.Entities;

public class Resume : Entity
{
    public string OriginalFileName { get; private set; }
    public string RawText { get; private set; }
    public PersonalInfo? PersonalInfo { get; private set; }
    public string? ProfessionalSummary { get; private set; }

    private readonly List<WorkExperience> _experiences = new();
    public IReadOnlyCollection<WorkExperience> Experiences => _experiences.AsReadOnly();

    private readonly List<Education> _educations = new();
    public IReadOnlyCollection<Education> Educations => _educations.AsReadOnly();

    private readonly List<Skill> _skills = new();
    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();

    private readonly List<Certification> _certifications = new();
    public IReadOnlyCollection<Certification> Certifications => _certifications.AsReadOnly();

    private readonly List<string> _languages = new();
    public IReadOnlyCollection<string> Languages => _languages.AsReadOnly();

    // Construtor protegido para ORM / serialização
    protected Resume()
    {
        OriginalFileName = string.Empty;
        RawText = string.Empty;
    }

    public Resume(string originalFileName, string rawText, PersonalInfo? personalInfo = null)
    {
        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new DomainException("O nome do arquivo original do currículo é obrigatório.");

        OriginalFileName = originalFileName.Trim();
        RawText = rawText?.Trim() ?? string.Empty;
        PersonalInfo = personalInfo;
    }

    public void UpdateRawText(string rawText)
    {
        RawText = rawText?.Trim() ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPersonalInfo(PersonalInfo personalInfo)
    {
        PersonalInfo = personalInfo ?? throw new DomainException("Informações pessoais não podem ser nulas.");
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetProfessionalSummary(string summary)
    {
        ProfessionalSummary = summary?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddExperience(WorkExperience experience)
    {
        if (experience is null)
            throw new DomainException("Experiência profissional não pode ser nula.");

        _experiences.Add(experience);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetExperiences(IEnumerable<WorkExperience> experiences)
    {
        _experiences.Clear();
        if (experiences != null)
        {
            _experiences.AddRange(experiences);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddEducation(Education education)
    {
        if (education is null)
            throw new DomainException("Formação acadêmica não pode ser nula.");

        _educations.Add(education);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetEducations(IEnumerable<Education> educations)
    {
        _educations.Clear();
        if (educations != null)
        {
            _educations.AddRange(educations);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddSkill(Skill skill)
    {
        if (skill is null)
            throw new DomainException("Competência não pode ser nula.");

        if (!_skills.Contains(skill))
        {
            _skills.Add(skill);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void SetSkills(IEnumerable<Skill> skills)
    {
        _skills.Clear();
        if (skills != null)
        {
            _skills.AddRange(skills.Distinct());
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddCertification(Certification certification)
    {
        if (certification is null)
            throw new DomainException("Certificação não pode ser nula.");

        _certifications.Add(certification);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetCertifications(IEnumerable<Certification> certifications)
    {
        _certifications.Clear();
        if (certifications != null)
        {
            _certifications.AddRange(certifications);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetLanguages(IEnumerable<string> languages)
    {
        _languages.Clear();
        if (languages != null)
        {
            _languages.AddRange(languages.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => l.Trim()).Distinct());
        }
        UpdatedAt = DateTime.UtcNow;
    }
}
