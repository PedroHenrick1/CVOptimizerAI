using System.Text;
using CVOptimizerAI.Domain.Exceptions;
using CVOptimizerAI.Domain.Interfaces;
using UglyToad.PdfPig;

namespace CVOptimizerAI.Infrastructure.Pdf;

public class PdfPigExtractor : IPdfExtractor
{
    public Task<string> ExtractTextAsync(Stream pdfStream, CancellationToken cancellationToken = default)
    {
        if (pdfStream is null || pdfStream.Length == 0)
            throw new DomainException("O fluxo do arquivo PDF não pode ser nulo ou vazio.");

        try
        {
            // Garantir que a posição do stream está no início se for seekable
            if (pdfStream.CanSeek && pdfStream.Position > 0)
            {
                pdfStream.Position = 0;
            }

            using var memoryStream = new MemoryStream();
            pdfStream.CopyTo(memoryStream);
            var bytes = memoryStream.ToArray();

            return Task.FromResult(ExtractFromBytes(bytes));
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException($"Falha ao ler e extrair texto do documento PDF: {ex.Message}", ex);
        }
    }

    public Task<string> ExtractTextAsync(byte[] pdfBytes, CancellationToken cancellationToken = default)
    {
        if (pdfBytes is null || pdfBytes.Length == 0)
            throw new DomainException("Os bytes do arquivo PDF não podem ser nulos ou vazios.");

        try
        {
            return Task.FromResult(ExtractFromBytes(pdfBytes));
        }
        catch (Exception ex)
        {
            throw new DomainException($"Falha ao extrair texto dos bytes do PDF: {ex.Message}", ex);
        }
    }

    private static string ExtractFromBytes(byte[] pdfBytes)
    {
        var textBuilder = new StringBuilder();

        using var document = PdfDocument.Open(pdfBytes);
        foreach (var page in document.GetPages())
        {
            var pageText = page.Text;
            if (!string.IsNullOrWhiteSpace(pageText))
            {
                textBuilder.AppendLine(pageText);
                textBuilder.AppendLine();
            }
        }

        var extracted = textBuilder.ToString().Trim();
        if (string.IsNullOrWhiteSpace(extracted))
        {
            throw new DomainException("Nenhum texto pôde ser extraído do PDF. Verifique se o arquivo não é uma imagem escaneada sem OCR.");
        }

        return extracted;
    }
}
