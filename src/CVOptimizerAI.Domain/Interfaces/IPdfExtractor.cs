namespace CVOptimizerAI.Domain.Interfaces;

public interface IPdfExtractor
{
    Task<string> ExtractTextAsync(Stream pdfStream, CancellationToken cancellationToken = default);
    Task<string> ExtractTextAsync(byte[] pdfBytes, CancellationToken cancellationToken = default);
}
