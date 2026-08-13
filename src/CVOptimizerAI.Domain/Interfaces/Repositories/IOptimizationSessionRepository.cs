using CVOptimizerAI.Domain.Entities;

namespace CVOptimizerAI.Domain.Interfaces.Repositories;

public interface IOptimizationSessionRepository
{
    Task<OptimizationSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OptimizationSession?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(OptimizationSession session, CancellationToken cancellationToken = default);
    Task UpdateAsync(OptimizationSession session, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
