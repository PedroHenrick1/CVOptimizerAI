using CVOptimizerAI.Application.Interfaces.AI;
using CVOptimizerAI.Domain.Interfaces;
using CVOptimizerAI.Domain.Interfaces.Repositories;
using CVOptimizerAI.Infrastructure.AI.Gemini;
using CVOptimizerAI.Infrastructure.Data;
using CVOptimizerAI.Infrastructure.Data.Repositories;
using CVOptimizerAI.Infrastructure.Pdf;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVOptimizerAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Banco de Dados SQL Server
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "A connection string 'DefaultConnection' não foi configurada. " +
                "Defina-a via variável de ambiente 'ConnectionStrings__DefaultConnection', " +
                "appsettings.Development.json (local, ignorado no Git) ou dotnet user-secrets.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            }));

        // 2. Repositórios
        services.AddScoped<IResumeRepository, ResumeRepository>();
        services.AddScoped<IJobPositionRepository, JobPositionRepository>();
        services.AddScoped<IOptimizationSessionRepository, OptimizationSessionRepository>();

        // 3. Extrator e Gerador de PDF
        services.AddScoped<IPdfExtractor, PdfPigExtractor>();
        services.AddSingleton<PlaywrightBrowserProvider>();
        services.AddSingleton<ResumeHtmlTemplateBuilder>();
        services.AddScoped<IPdfGenerator, PlaywrightPdfGenerator>();

        // 4. Configurações e Cliente Google Gemini AI
        services.Configure<GeminiOptions>(configuration.GetSection(GeminiOptions.SectionName));
        services.AddHttpClient<GeminiApiClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
        });

        services.AddScoped<IAiPromptBuilder, GeminiPromptBuilder>();
        services.AddScoped<IAiResumeOptimizer, GeminiResumeOptimizer>();
        services.AddScoped<IAiResumeService, GeminiAiResumeService>();

        return services;
    }
}
