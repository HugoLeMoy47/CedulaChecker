using System.ComponentModel.DataAnnotations;

namespace CedulaChecker.Api.Models;

public class Upload
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Filename { get; set; } = null!;
    public string StoragePath { get; set; } = null!;
    public Guid? UploadedBy { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING, PROCESSING, EXTRACTED, VERIFIED, NOT_FOUND, ERROR, API_ERROR
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ExtractedData? ExtractedData { get; set; }
    public ICollection<ExternalResponse>? ExternalResponses { get; set; }
}
