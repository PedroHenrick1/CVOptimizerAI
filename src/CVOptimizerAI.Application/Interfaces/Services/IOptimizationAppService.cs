using CVOptimizerAI.Application.Common;
using CVOptimizerAI.Application.DTOs.Requests;
using CVOptimizerAI.Application.DTOs.Responses;

namespace CVOptimizerAI.Application.Interfaces.Services;

public interface IOptimizationAppService
{
    Task<Result<OptimizationResponseDto>> OptimizeFromPdfAsync(
        OptimizeResumeRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<OptimizationResponseDto>> OptimizeFromTextAsync(
        OptimizeResumeFromTextRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<OptimizationResponseDto>> GetSessionByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task<Result<GeneratedPdfDto>> GenerateSessionPdfAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);
}
