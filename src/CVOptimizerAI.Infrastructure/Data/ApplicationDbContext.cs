using CVOptimizerAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CVOptimizerAI.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<JobPosition> JobPositions => Set<JobPosition>();
    public DbSet<OptimizationSession> OptimizationSessions => Set<OptimizationSession>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
