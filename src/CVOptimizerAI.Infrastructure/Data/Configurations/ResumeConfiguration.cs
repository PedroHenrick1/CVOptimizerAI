using System.Text.Json;
using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVOptimizerAI.Infrastructure.Data.Configurations;

public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<Resume> builder)
    {
        builder.ToTable("Resumes");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(r => r.RawText)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(r => r.ProfessionalSummary)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.OwnsOne(r => r.PersonalInfo, personalInfo =>
        {
            personalInfo.Property(p => p.FullName).HasColumnName("CandidateFullName").HasMaxLength(150);
            personalInfo.Property(p => p.Email).HasColumnName("CandidateEmail").HasMaxLength(150);
            personalInfo.Property(p => p.PhoneNumber).HasColumnName("CandidatePhone").HasMaxLength(50);
            personalInfo.Property(p => p.Location).HasColumnName("CandidateLocation").HasMaxLength(150);
            personalInfo.Property(p => p.LinkedInUrl).HasColumnName("CandidateLinkedIn").HasMaxLength(300);
            personalInfo.Property(p => p.GitHubUrl).HasColumnName("CandidateGitHub").HasMaxLength(300);
            personalInfo.Property(p => p.PortfolioUrl).HasColumnName("CandidatePortfolio").HasMaxLength(300);
        });

        builder.Property(r => r.Experiences)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<WorkExperience>>(v, JsonOptions) ?? new List<WorkExperience>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<WorkExperience>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<WorkExperience>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<WorkExperience>()));
        builder.Property(r => r.Experiences)
            .HasColumnType("nvarchar(max)")
            .HasField("_experiences")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(r => r.Educations)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<Education>>(v, JsonOptions) ?? new List<Education>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<Education>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<Education>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<Education>()));
        builder.Property(r => r.Educations)
            .HasColumnType("nvarchar(max)")
            .HasField("_educations")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(r => r.Skills)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<Skill>>(v, JsonOptions) ?? new List<Skill>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<Skill>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<Skill>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<Skill>()));
        builder.Property(r => r.Skills)
            .HasColumnType("nvarchar(max)")
            .HasField("_skills")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(r => r.Certifications)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<Certification>>(v, JsonOptions) ?? new List<Certification>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<Certification>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<Certification>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<Certification>()));
        builder.Property(r => r.Certifications)
            .HasColumnType("nvarchar(max)")
            .HasField("_certifications")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(r => r.Languages)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<string>>(v, JsonOptions) ?? new List<string>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyCollection<string>>(
                (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
                c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
                c => JsonSerializer.Deserialize<List<string>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<string>()));
        builder.Property(r => r.Languages)
            .HasColumnType("nvarchar(max)")
            .HasField("_languages")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt).IsRequired(false);
    }
}
