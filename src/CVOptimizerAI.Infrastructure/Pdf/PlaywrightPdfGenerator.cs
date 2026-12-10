using CVOptimizerAI.Domain.Entities;
using CVOptimizerAI.Domain.Interfaces;
using Microsoft.Playwright;

namespace CVOptimizerAI.Infrastructure.Pdf;

/// <summary>
/// Gera currículos em PDF A4 renderizando HTML/CSS corporativo via Microsoft Playwright.
/// </summary>
public class PlaywrightPdfGenerator : IPdfGenerator
{
    private readonly PlaywrightBrowserProvider _browserProvider;
    private readonly ResumeHtmlTemplateBuilder _templateBuilder;

    public PlaywrightPdfGenerator(
        PlaywrightBrowserProvider browserProvider,
        ResumeHtmlTemplateBuilder templateBuilder)
    {
        _browserProvider = browserProvider;
        _templateBuilder = templateBuilder;
    }

    public async Task<byte[]> GenerateOptimizedPdfAsync(
        Resume originalResume,
        OptimizationSession session,
        CancellationToken cancellationToken = default)
    {
        var html = _templateBuilder.BuildHtml(originalResume, session);
        var browser = await _browserProvider.GetBrowserAsync(cancellationToken);

        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        try
        {
            await page.SetContentAsync(html, new PageSetContentOptions
            {
                WaitUntil = WaitUntilState.Load
            });

            return await page.PdfAsync(new PagePdfOptions
            {
                Format = "A4",
                PrintBackground = true,
                PreferCSSPageSize = true
            });
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
