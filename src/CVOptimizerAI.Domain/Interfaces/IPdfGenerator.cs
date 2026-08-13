using CVOptimizerAI.Domain.Entities;

namespace CVOptimizerAI.Domain.Interfaces;

public interface IPdfGenerator
{
    Task<byte[]> GenerateOptimizedPdfAsync(
        Resume originalResume,
        OptimizationSession session,
        CancellationToken cancellationToken = default);
}
