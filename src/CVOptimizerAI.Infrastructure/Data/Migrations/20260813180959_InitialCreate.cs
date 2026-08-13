using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CVOptimizerAI.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobPositions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Seniority = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPositions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RawText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CandidateFullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CandidateEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CandidatePhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CandidateLocation = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CandidateLinkedIn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CandidateGitHub = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CandidatePortfolio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProfessionalSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Experiences = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Educations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Skills = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Certifications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Languages = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OptimizationSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResumeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ScoreOverall = table.Column<int>(type: "int", nullable: true),
                    ScoreSkills = table.Column<int>(type: "int", nullable: true),
                    ScoreExperience = table.Column<int>(type: "int", nullable: true),
                    ScoreKeywords = table.Column<int>(type: "int", nullable: true),
                    Feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptimizedSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptimizedMarkdownContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptimizedPdfPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OptimizedExperiences = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptimizedSkills = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptimizationSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptimizationSessions_JobPositions_JobPositionId",
                        column: x => x.JobPositionId,
                        principalTable: "JobPositions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptimizationSessions_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationSessions_JobPositionId",
                table: "OptimizationSessions",
                column: "JobPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationSessions_ResumeId",
                table: "OptimizationSessions",
                column: "ResumeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptimizationSessions");

            migrationBuilder.DropTable(
                name: "JobPositions");

            migrationBuilder.DropTable(
                name: "Resumes");
        }
    }
}
