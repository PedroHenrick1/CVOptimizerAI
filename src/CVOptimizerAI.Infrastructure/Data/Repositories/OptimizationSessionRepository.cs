using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CVOptimizerAI.Infrastructure.Data.Repositories;

public class OptimizationSessionRepository : IOptimizationSessionRepository
{
    private readonly ApplicationDbContext _context;

    public OptimizationSessionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OptimizationSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.OptimizationSessions
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<OptimizationSession?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.OptimizationSessions
            .Include(s => s.Resume)
            .Include(s => s.JobPosition)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task AddAsync(OptimizationSession session, CancellationToken cancellationToken = default)
    {
        await _context.OptimizationSessions.AddAsync(session, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(OptimizationSession session, CancellationToken cancellationToken = default)
    {
        _context.OptimizationSessions.Update(session);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _context.OptimizationSessions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
