using CVOptimizerAI.Application.Common;
using CVOptimizerAI.Application.DTOs.Common;
using CVOptimizerAI.Application.DTOs.Requests;
using CVOptimizerAI.Application.DTOs.Responses;
using CVOptimizerAI.Application.Interfaces.Services;
using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.Exceptions;
using CVOptimizerAI.Domain.Interfaces;
using CVOptimizerAI.Domain.Interfaces.Repositories;

namespace CVOptimizerAI.Application.Services;

public class OptimizationAppService : IOptimizationAppService
{
    private readonly IPdfExtractor _pdfExtractor;
    private readonly IPdfGenerator _pdfGenerator;
    private readonly IAiResumeOptimizer _aiResumeOptimizer;
    private readonly IResumeRepository _resumeRepository;
    private readonly IJobPositionRepository _jobPositionRepository;
    private readonly IOptimizationSessionRepository _sessionRepository;

    public OptimizationAppService(
        IPdfExtractor pdfExtractor,
        IPdfGenerator pdfGenerator,
        IAiResumeOptimizer aiResumeOptimizer,
        IResumeRepository resumeRepository,
        IJobPositionRepository jobPositionRepository,
        IOptimizationSessionRepository sessionRepository)
    {
        _pdfExtractor = pdfExtractor;
        _pdfGenerator = pdfGenerator;
        _aiResumeOptimizer = aiResumeOptimizer;
        _resumeRepository = resumeRepository;
        _jobPositionRepository = jobPositionRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<Result<OptimizationResponseDto>> OptimizeFromPdfAsync(
        OptimizeResumeRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request.PdfStream is null || request.PdfStream.Length == 0)
                return Result<OptimizationResponseDto>.Failure("O arquivo PDF do currículo é obrigatório.");

            if (string.IsNullOrWhiteSpace(request.JobTitle))
                return Result<OptimizationResponseDto>.Failure("O título da vaga é obrigatório.");

            if (string.IsNullOrWhiteSpace(request.JobDescription))
                return Result<OptimizationResponseDto>.Failure("A descrição da vaga é obrigatória.");

            // 1. Extração do texto do PDF
            var extractedText = await _pdfExtractor.ExtractTextAsync(request.PdfStream, cancellationToken);
            if (string.IsNullOrWhiteSpace(extractedText))
                return Result<OptimizationResponseDto>.Failure("Não foi possível extrair o texto do arquivo PDF fornecido.");

            // 2. Criação das entidades de domínio
            var jobPosition = new JobPosition(
                request.JobTitle,
                request.JobDescription,
                request.CompanyName,
                request.Seniority,
                request.Location);

            var resume = new Resume(
                string.IsNullOrWhiteSpace(request.FileName) ? "curriculo.pdf" : request.FileName,
                extractedText);

            return await ProcessOptimizationAsync(resume, jobPosition, cancellationToken);
        }
        catch (DomainException ex)
        {
            return Result<OptimizationResponseDto>.Failure($"Erro de validação: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<OptimizationResponseDto>.Failure($"Erro inesperado no processamento: {ex.Message}");
        }
    }

    public async Task<Result<OptimizationResponseDto>> OptimizeFromTextAsync(
        OptimizeResumeFromTextRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.ResumeRawText))
                return Result<OptimizationResponseDto>.Failure("O texto do currículo é obrigatório.");

            if (string.IsNullOrWhiteSpace(request.JobTitle))
                return Result<OptimizationResponseDto>.Failure("O título da vaga é obrigatório.");

            if (string.IsNullOrWhiteSpace(request.JobDescription))
                return Result<OptimizationResponseDto>.Failure("A descrição da vaga é obrigatória.");

            var jobPosition = new JobPosition(
                request.JobTitle,
                request.JobDescription,
                request.CompanyName,
                request.Seniority,
                request.Location);

            var resume = new Resume(
                "manual-input.txt",
                request.ResumeRawText,
                !string.IsNullOrWhiteSpace(request.CandidateName) ? new Domain.ValueObjects.PersonalInfo(request.CandidateName) : null);

            return await ProcessOptimizationAsync(resume, jobPosition, cancellationToken);
        }
        catch (DomainException ex)
        {
            return Result<OptimizationResponseDto>.Failure($"Erro de validação: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<OptimizationResponseDto>.Failure($"Erro inesperado no processamento: {ex.Message}");
        }
    }

    public async Task<Result<OptimizationResponseDto>> GetSessionByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetWithDetailsAsync(sessionId, cancellationToken);
        if (session is null)
            return Result<OptimizationResponseDto>.Failure("Sessão de otimização não encontrada.");

        return Result<OptimizationResponseDto>.Success(MapToDto(session));
    }

    public async Task<Result<GeneratedPdfDto>> GenerateSessionPdfAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetWithDetailsAsync(sessionId, cancellationToken);
        if (session is null)
            return Result<GeneratedPdfDto>.Failure("Sessão de otimização não encontrada.");

        if (session.Resume is null)
            return Result<GeneratedPdfDto>.Failure("Currículo associado à sessão não encontrado.");

        if (string.IsNullOrWhiteSpace(session.OptimizedMarkdownContent) &&
            string.IsNullOrWhiteSpace(session.OptimizedSummary) &&
            session.OptimizedExperiences.Count == 0)
        {
            return Result<GeneratedPdfDto>.Failure("Esta sessão não possui conteúdo otimizado para gerar o PDF.");
        }

        try
        {
            var pdfBytes = await _pdfGenerator.GenerateOptimizedPdfAsync(
                session.Resume,
                session,
                cancellationToken);

            var fileName = $"curriculo-otimizado-{session.Id.ToString("N")[..8]}.pdf";
            return Result<GeneratedPdfDto>.Success(new GeneratedPdfDto(pdfBytes, fileName));
        }
        catch (Exception ex)
        {
            return Result<GeneratedPdfDto>.Failure($"Erro ao gerar o PDF do currículo: {ex.Message}");
        }
    }

    private async Task<Result<OptimizationResponseDto>> ProcessOptimizationAsync(
        Resume resume,
        JobPosition jobPosition,
        CancellationToken cancellationToken)
    {
        // 1. Salva entidades base
        await _jobPositionRepository.AddAsync(jobPosition, cancellationToken);
        await _resumeRepository.AddAsync(resume, cancellationToken);

        // 2. Cria sessão de otimização
        var session = new OptimizationSession(resume.Id, jobPosition.Id);
        session.MarkAsAnalyzingWithAi();
        await _sessionRepository.AddAsync(session, cancellationToken);

        try
        {
            // 3. Executa otimização com Gemini
            var aiOutput = await _aiResumeOptimizer.OptimizeResumeAsync(resume, jobPosition, cancellationToken);

            // 4. Atualiza o estado da sessão com os resultados
            session.CompleteOptimization(
                aiOutput.Score,
                aiOutput.Feedback,
                aiOutput.OptimizedSummary,
                aiOutput.OptimizedMarkdown,
                aiOutput.OptimizedExperiences,
                aiOutput.OptimizedSkills);

            await _sessionRepository.UpdateAsync(session, cancellationToken);

            return Result<OptimizationResponseDto>.Success(MapToDto(session));
        }
        catch (Exception ex)
        {
            session.MarkAsFailed($"Falha ao processar com IA: {ex.Message}");
            await _sessionRepository.UpdateAsync(session, cancellationToken);
            return Result<OptimizationResponseDto>.Failure($"Falha na análise de IA: {ex.Message}");
        }
    }

    private static OptimizationResponseDto MapToDto(OptimizationSession session)
    {
        return new OptimizationResponseDto
        {
            SessionId = session.Id,
            ResumeId = session.ResumeId,
            JobPositionId = session.JobPositionId,
            Status = session.Status,
            Score = session.Score != null
                ? new MatchScoreDto(
                    session.Score.OverallScore,
                    session.Score.SkillsScore,
                    session.Score.ExperienceScore,
                    session.Score.KeywordsScore)
                : null,
            Feedback = session.Feedback != null
                ? new AnalysisFeedbackDto(
                    session.Feedback.KeyStrengths,
                    session.Feedback.MissingSkills,
                    session.Feedback.MissingKeywords,
                    session.Feedback.ImprovementSuggestions,
                    session.Feedback.AtsOptimizationNotes)
                : null,
            OptimizedSummary = session.OptimizedSummary,
            OptimizedExperiences = session.OptimizedExperiences.Select(e => new WorkExperienceDto(
                e.CompanyName,
                e.Position,
                e.Description,
                e.Location,
                e.StartDate,
                e.EndDate,
                e.IsCurrentRole,
                e.KeyAchievements,
                e.TechnologiesUsed)).ToList(),
            OptimizedSkills = session.OptimizedSkills.Select(s => new SkillDto(
                s.Name,
                s.Category.ToString(),
                s.Level)).ToList(),
            OptimizedMarkdownContent = session.OptimizedMarkdownContent,
            OptimizedPdfPath = session.OptimizedPdfPath,
            ErrorMessage = session.ErrorMessage,
            CreatedAt = session.CreatedAt,
            CompletedAt = session.CompletedAt
        };
    }
}
