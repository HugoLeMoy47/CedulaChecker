namespace CedulaChecker.Api.Services;

// NOTE: This is a stub implementation. For production, integrate Tesseract or cloud OCR.
public class TesseractOcrAdapter : IOcrAdapter
{
    public Task<string> ExtractTextAsync(string pdfPath, CancellationToken cancellationToken = default)
    {
        // For scaffold/demo return a simple placeholder. Replace with real OCR.
        var sample = "Juan Carlos Pérez López\nCédula: ABC123456\nMás texto...";
        return Task.FromResult(sample);
    }
}
