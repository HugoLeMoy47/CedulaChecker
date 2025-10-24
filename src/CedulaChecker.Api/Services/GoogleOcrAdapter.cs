using Google.Cloud.Vision.V1;

namespace CedulaChecker.Api.Services;

public class GoogleOcrAdapter : IOcrAdapter
{
    private readonly ImageAnnotatorClient _client;

    public GoogleOcrAdapter()
    {
        // Requires environment variable GOOGLE_APPLICATION_CREDENTIALS pointing to service account JSON
        _client = ImageAnnotatorClient.Create();
    }

    public async Task<string> ExtractTextAsync(string pdfPath, CancellationToken cancellationToken = default)
    {
        // Google Vision supports PDF/TIFF async batch requests which require GCS – for the scaffold we will
        // read the file and run text detection on the first page as an image fallback. For production use
        // the Vision async batch annotate files API with GCS.

        // Attempt to load file bytes and call DocumentTextDetection
        var image = Image.FromFile(pdfPath);
        var response = await _client.DetectDocumentTextAsync(image);
        return response.Text ?? string.Empty;
    }
}
