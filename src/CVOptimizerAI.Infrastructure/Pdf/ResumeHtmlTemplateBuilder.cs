using System.Globalization;
using System.Net;
using System.Text;
using CVOptimizerAI.Domain.Entities;
using Markdig;

namespace CVOptimizerAI.Infrastructure.Pdf;

/// <summary>
/// Constrói um documento HTML5 corporativo e compatível com ATS a partir do currículo otimizado em Markdown.
/// </summary>
public class ResumeHtmlTemplateBuilder
{
    private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .DisableHtml()
        .Build();

    public string BuildHtml(Resume originalResume, OptimizationSession session)
    {
        ArgumentNullException.ThrowIfNull(originalResume);
        ArgumentNullException.ThrowIfNull(session);

        var markdown = !string.IsNullOrWhiteSpace(session.OptimizedMarkdownContent)
            ? session.OptimizedMarkdownContent!
            : BuildFallbackMarkdown(originalResume, session);

        var bodyHtml = Markdown.ToHtml(markdown, _pipeline);
        var documentTitle = originalResume.PersonalInfo?.FullName ?? "Currículo Otimizado";

        return $$"""
        <!DOCTYPE html>
        <html lang="pt-BR">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1.0" />
          <title>{{WebUtility.HtmlEncode(documentTitle)}}</title>
          <style>
            @page {
              size: A4;
              margin: 14mm 16mm;
            }

            * {
              box-sizing: border-box;
            }

            html, body {
              margin: 0;
              padding: 0;
              background: #ffffff;
              color: #1f2937;
              font-family: 'Segoe UI', 'Liberation Sans', 'Helvetica Neue', Arial, sans-serif;
              font-size: 10pt;
              line-height: 1.45;
              -webkit-print-color-adjust: exact;
              print-color-adjust: exact;
            }

            main.resume-sheet {
              width: 100%;
              max-width: 100%;
            }

            h1 {
              margin: 0 0 4px 0;
              font-size: 19pt;
              font-weight: 700;
              line-height: 1.18;
              color: #0f172a;
              letter-spacing: -0.01em;
            }

            h1 + p {
              margin: 0 0 12px 0;
              font-size: 9pt;
              color: #4b5563;
            }

            h2 {
              margin: 14px 0 7px 0;
              padding-bottom: 3px;
              font-size: 10.5pt;
              font-weight: 700;
              text-transform: uppercase;
              letter-spacing: 0.06em;
              color: #1e3a5f;
              border-bottom: 1.25px solid #1e3a5f;
              break-after: avoid;
              page-break-after: avoid;
            }

            h3 {
              margin: 9px 0 2px 0;
              font-size: 10pt;
              font-weight: 700;
              color: #111827;
              break-after: avoid;
              page-break-after: avoid;
            }

            h4 {
              margin: 7px 0 2px 0;
              font-size: 9.5pt;
              font-weight: 600;
              color: #1f2937;
              break-after: avoid;
              page-break-after: avoid;
            }

            p {
              margin: 0 0 6px 0;
              orphans: 3;
              widows: 3;
            }

            h3 + p > em:only-child {
              display: inline-block;
              color: #4b5563;
              font-size: 9pt;
              font-style: normal;
            }

            ul, ol {
              margin: 3px 0 8px 0;
              padding-left: 18px;
            }

            li {
              margin-bottom: 3px;
              orphans: 3;
              widows: 3;
            }

            strong {
              font-weight: 600;
              color: #111827;
            }

            a {
              color: #1e3a5f;
              text-decoration: none;
            }

            hr {
              border: 0;
              border-top: 1px solid #d1d5db;
              margin: 10px 0;
            }

            table {
              width: 100%;
              border-collapse: collapse;
              margin: 6px 0 10px 0;
              font-size: 9.2pt;
            }

            th, td {
              border: 1px solid #d1d5db;
              padding: 5px 7px;
              text-align: left;
              vertical-align: top;
            }

            th {
              background: #f3f4f6;
              font-weight: 600;
              color: #111827;
            }

            code {
              font-family: inherit;
              background: #f3f4f6;
              padding: 1px 4px;
              border-radius: 3px;
              font-size: 9.2pt;
            }
          </style>
        </head>
        <body>
          <main class="resume-sheet">
            {{bodyHtml}}
          </main>
        </body>
        </html>
        """;
    }

    private static string BuildFallbackMarkdown(Resume originalResume, OptimizationSession session)
    {
        var sb = new StringBuilder();

        var fullName = originalResume.PersonalInfo?.FullName;
        sb.AppendLine($"# {(string.IsNullOrWhiteSpace(fullName) ? "Currículo Otimizado" : fullName)}");

        if (originalResume.PersonalInfo is { } info)
        {
            var contacts = new[]
            {
                info.Location,
                info.Email,
                info.PhoneNumber,
                info.LinkedInUrl,
                info.GitHubUrl,
                info.PortfolioUrl
            }.Where(v => !string.IsNullOrWhiteSpace(v));

            var contactLine = string.Join(" | ", contacts);
            if (!string.IsNullOrWhiteSpace(contactLine))
            {
                sb.AppendLine();
                sb.AppendLine(contactLine);
            }
        }

        if (!string.IsNullOrWhiteSpace(session.OptimizedSummary))
        {
            sb.AppendLine();
            sb.AppendLine("## Resumo Profissional");
            sb.AppendLine(session.OptimizedSummary);
        }

        if (session.OptimizedExperiences.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Experiência Profissional");

            foreach (var exp in session.OptimizedExperiences)
            {
                sb.AppendLine();
                sb.AppendLine($"### {exp.Position} — {exp.CompanyName}");

                var period = FormatPeriod(exp.StartDate, exp.EndDate, exp.IsCurrentRole);
                var metaParts = new[] { period, exp.Location }.Where(v => !string.IsNullOrWhiteSpace(v));
                var metaLine = string.Join(" | ", metaParts);
                if (!string.IsNullOrWhiteSpace(metaLine))
                {
                    sb.AppendLine($"*{metaLine}*");
                }

                if (!string.IsNullOrWhiteSpace(exp.Description))
                {
                    sb.AppendLine();
                    sb.AppendLine(exp.Description);
                }

                foreach (var achievement in exp.KeyAchievements)
                {
                    sb.AppendLine($"- {achievement}");
                }

                if (exp.TechnologiesUsed.Count > 0)
                {
                    sb.AppendLine($"- **Tecnologias:** {string.Join(", ", exp.TechnologiesUsed)}");
                }
            }
        }

        if (session.OptimizedSkills.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Habilidades");
            var skillNames = session.OptimizedSkills.Select(s =>
                string.IsNullOrWhiteSpace(s.Level) ? s.Name : $"{s.Name} ({s.Level})");
            sb.AppendLine(string.Join(" • ", skillNames));
        }

        return sb.ToString();
    }

    private static string? FormatPeriod(DateTime? startDate, DateTime? endDate, bool isCurrentRole)
    {
        if (!startDate.HasValue && !endDate.HasValue && !isCurrentRole)
            return null;

        var culture = new CultureInfo("pt-BR");
        var start = startDate?.ToString("MMM/yyyy", culture) ?? string.Empty;
        var end = isCurrentRole
            ? "Atual"
            : endDate?.ToString("MMM/yyyy", culture) ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(start) && !string.IsNullOrWhiteSpace(end))
            return $"{start} – {end}";

        return !string.IsNullOrWhiteSpace(start) ? start : end;
    }
}
