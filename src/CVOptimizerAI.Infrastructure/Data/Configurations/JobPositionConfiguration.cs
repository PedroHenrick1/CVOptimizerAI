using CVOptimizerAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVOptimizerAI.Infrastructure.Data.Configurations;

public class JobPositionConfiguration : IEntityTypeConfiguration<JobPosition>
{
    public void Configure(EntityTypeBuilder<JobPosition> builder)
    {
        builder.ToTable("JobPositions");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(j => j.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(j => j.CompanyName)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(j => j.Location)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(j => j.Seniority)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(j => j.CreatedAt)
            .IsRequired();

        builder.Property(j => j.UpdatedAt)
            .IsRequired(false);
    }
}
