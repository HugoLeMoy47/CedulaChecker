namespace CedulaChecker.Api.Services;

public interface IOcrAdapter
{
    /// <summary>
    /// Extract text from a PDF file path. Implementation may use Tesseract, Azure Vision, etc.
    /// </summary>
    Task<string> ExtractTextAsync(string pdfPath, CancellationToken cancellationToken = default);
}
