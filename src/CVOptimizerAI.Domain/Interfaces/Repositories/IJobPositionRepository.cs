using CVOptimizerAI.Domain.Entities;

namespace CVOptimizerAI.Domain.Interfaces.Repositories;

public interface IJobPositionRepository
{
    Task<JobPosition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(JobPosition jobPosition, CancellationToken cancellationToken = default);
    Task UpdateAsync(JobPosition jobPosition, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
