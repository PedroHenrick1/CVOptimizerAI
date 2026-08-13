using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Enums;
using CVOptimizerAI.Domain.Exceptions;
using CVOptimizerAI.Domain.ValueObjects;

namespace CVOptimizerAI.Domain.Entities;

public class OptimizationSession : Entity
{
    public Guid ResumeId { get; private set; }
    public Resume? Resume { get; private set; }

    public Guid JobPositionId { get; private set; }
    public JobPosition? JobPosition { get; private set; }

    public OptimizationStatus Status { get; private set; }
    public MatchScore? Score { get; private set; }
    public AnalysisFeedback? Feedback { get; private set; }

    public string? OptimizedSummary { get; private set; }
    public string? OptimizedMarkdownContent { get; private set; }
    public string? OptimizedPdfPath { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private readonly List<WorkExperience> _optimizedExperiences = new();
    public IReadOnlyCollection<WorkExperience> OptimizedExperiences => _optimizedExperiences.AsReadOnly();

    private readonly List<Skill> _optimizedSkills = new();
    public IReadOnlyCollection<Skill> OptimizedSkills => _optimizedSkills.AsReadOnly();

    // Construtor protegido para ORM / serialização
    protected OptimizationSession() { }

    public OptimizationSession(Guid resumeId, Guid jobPositionId)
    {
        if (resumeId == Guid.Empty)
            throw new DomainException("O ID do currículo é obrigatório.");

        if (jobPositionId == Guid.Empty)
            throw new DomainException("O ID da vaga é obrigatório.");

        ResumeId = resumeId;
        JobPositionId = jobPositionId;
        Status = OptimizationStatus.Pending;
    }

    public void MarkAsPdfExtracted()
    {
        Status = OptimizationStatus.PdfExtracted;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsAnalyzingWithAi()
    {
        Status = OptimizationStatus.AnalyzingWithAi;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CompleteOptimization(
        MatchScore score,
        AnalysisFeedback feedback,
        string? optimizedSummary,
        string? optimizedMarkdownContent,
        IEnumerable<WorkExperience>? optimizedExperiences = null,
        IEnumerable<Skill>? optimizedSkills = null)
    {
        Score = score ?? throw new DomainException("A pontuação de compatibilidade não pode ser nula.");
        Feedback = feedback ?? throw new DomainException("O feedback de análise não pode ser nulo.");
        OptimizedSummary = optimizedSummary?.Trim();
        OptimizedMarkdownContent = optimizedMarkdownContent?.Trim();

        _optimizedExperiences.Clear();
        if (optimizedExperiences != null)
            _optimizedExperiences.AddRange(optimizedExperiences);

        _optimizedSkills.Clear();
        if (optimizedSkills != null)
            _optimizedSkills.AddRange(optimizedSkills);

        Status = OptimizationStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetOptimizedPdfPath(string pdfPath)
    {
        if (string.IsNullOrWhiteSpace(pdfPath))
            throw new DomainException("O caminho do PDF gerado é inválido.");

        OptimizedPdfPath = pdfPath.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = OptimizationStatus.Failed;
        ErrorMessage = errorMessage?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
