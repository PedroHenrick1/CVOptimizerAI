using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CVOptimizerAI.Infrastructure.Data.Repositories;

public class JobPositionRepository : IJobPositionRepository
{
    private readonly ApplicationDbContext _context;

    public JobPositionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<JobPosition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.JobPositions
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task AddAsync(JobPosition jobPosition, CancellationToken cancellationToken = default)
    {
        await _context.JobPositions.AddAsync(jobPosition, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(JobPosition jobPosition, CancellationToken cancellationToken = default)
    {
        _context.JobPositions.Update(jobPosition);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _context.JobPositions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
