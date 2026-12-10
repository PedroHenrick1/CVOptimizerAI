using System.ComponentModel.DataAnnotations;
using CVOptimizerAI.Application.DTOs.Requests;
using CVOptimizerAI.Application.DTOs.Responses;
using CVOptimizerAI.Application.Interfaces.Services;
using CVOptimizerAI.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CVOptimizerAI.Controllers;

public class OptimizeFromPdfFormRequest
{
    [Required(ErrorMessage = "O arquivo PDF do currículo é obrigatório.")]
    public IFormFile File { get; set; } = null!;

    [Required(ErrorMessage = "O título da vaga é obrigatório.")]
    public string JobTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição da vaga é obrigatória.")]
    public string JobDescription { get; set; } = string.Empty;

    public string? CompanyName { get; set; }

    public SeniorityLevel Seniority { get; set; } = SeniorityLevel.NotSpecified;

    public string? Location { get; set; }
}

[ApiController]
[Route("api/optimizer")]
[Produces("application/json")]
public class ResumeOptimizerController : ControllerBase
{
    private readonly IOptimizationAppService _optimizationAppService;
    private readonly ILogger<ResumeOptimizerController> _logger;

    public ResumeOptimizerController(
        IOptimizationAppService optimizationAppService,
        ILogger<ResumeOptimizerController> logger)
    {
        _optimizationAppService = optimizationAppService;
        _logger = logger;
    }

    /// <summary>
    /// Otimiza um currículo enviado em formato PDF com base na descrição da vaga desejada.
    /// </summary>
    [HttpPost("optimize-pdf")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(OptimizationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> OptimizeFromPdf(
        [FromForm] OptimizeFromPdfFormRequest formRequest,
        CancellationToken cancellationToken = default)
    {
        if (formRequest.File == null || formRequest.File.Length == 0)
            return BadRequest(new { error = "Por favor, selecione um arquivo PDF de currículo válido." });

        if (!formRequest.File.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "O arquivo enviado deve estar no formato PDF." });

        using var stream = formRequest.File.OpenReadStream();

        var request = new OptimizeResumeRequest
        {
            JobTitle = formRequest.JobTitle,
            JobDescription = formRequest.JobDescription,
            CompanyName = formRequest.CompanyName,
            Seniority = formRequest.Seniority,
            Location = formRequest.Location,
            FileName = formRequest.File.FileName,
            PdfStream = stream
        };

        var result = await _optimizationAppService.OptimizeFromPdfAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            _logger.LogWarning("Falha ao otimizar currículo via PDF: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Otimiza um currículo enviado em formato de texto bruto com base na descrição da vaga desejada.
    /// </summary>
    [HttpPost("optimize-text")]
    [ProducesResponseType(typeof(OptimizationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> OptimizeFromText(
        [FromBody] OptimizeResumeFromTextRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _optimizationAppService.OptimizeFromTextAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            _logger.LogWarning("Falha ao otimizar currículo via texto: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta o status e resultado de uma sessão de otimização pelo seu identificador único.
    /// </summary>
    [HttpGet("sessions/{id:guid}")]
    [ProducesResponseType(typeof(OptimizationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSessionById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _optimizationAppService.GetSessionByIdAsync(id, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Gera e retorna o currículo otimizado em formato PDF (inline para preview ou attachment para download).
    /// </summary>
    [HttpGet("sessions/{id:guid}/pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSessionPdf(
        [FromRoute] Guid id,
        [FromQuery] bool download = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _optimizationAppService.GenerateSessionPdfAsync(id, cancellationToken);

        if (result.IsFailure)
        {
            _logger.LogWarning("Falha ao gerar PDF da sessão {SessionId}: {Error}", id, result.Error);

            if (result.Error is not null && result.Error.Contains("não encontrad", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new { error = result.Error });
            }

            return BadRequest(new { error = result.Error });
        }

        var pdf = result.Value!;
        if (download)
        {
            return File(pdf.Content, "application/pdf", pdf.FileName);
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{pdf.FileName}\"";
        return File(pdf.Content, "application/pdf");
    }
}
