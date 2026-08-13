using System.Text.Json;
using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVOptimizerAI.Infrastructure.Data.Configurations;

public class OptimizationSessionConfiguration : IEntityTypeConfiguration<OptimizationSession>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<OptimizationSession> builder)
    {
        builder.ToTable("OptimizationSessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(s => s.Resume)
            .WithMany()
            .HasForeignKey(s => s.ResumeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.JobPosition)
            .WithMany()
            .HasForeignKey(s => s.JobPositionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(s => s.Score, score =>
        {
            score.Property(sc => sc.OverallScore).HasColumnName("ScoreOverall");
            score.Property(sc => sc.SkillsScore).HasColumnName("ScoreSkills");
            score.Property(sc => sc.ExperienceScore).HasColumnName("ScoreExperience");
            score.Property(sc => sc.KeywordsScore).HasColumnName("ScoreKeywords");
        });

        builder.Property(s => s.Feedback)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<AnalysisFeedback>(v, JsonOptions))
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(s => s.OptimizedSummary)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(s => s.OptimizedMarkdownContent)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(s => s.OptimizedPdfPath)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(s => s.ErrorMessage)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(s => s.OptimizedExperiences)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<WorkExperience>>(v, JsonOptions) ?? new List<WorkExperience>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<WorkExperience>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<WorkExperience>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<WorkExperience>()));
        builder.Property(s => s.OptimizedExperiences)
            .HasColumnType("nvarchar(max)")
            .HasField("_optimizedExperiences")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(s => s.OptimizedSkills)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<Skill>>(v, JsonOptions) ?? new List<Skill>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<Skill>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<Skill>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<Skill>()));
        builder.Property(s => s.OptimizedSkills)
            .HasColumnType("nvarchar(max)")
            .HasField("_optimizedSkills")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.UpdatedAt).IsRequired(false);
        builder.Property(s => s.CompletedAt).IsRequired(false);
    }
}
