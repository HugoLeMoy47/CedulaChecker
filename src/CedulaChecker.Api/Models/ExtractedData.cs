using System.ComponentModel.DataAnnotations;

namespace CedulaChecker.Api.Models;

public class ExtractedData
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UploadId { get; set; }
    public string DataJson { get; set; } = "{}"; // JSON with nombre/paterno/materno/idCedula
    public string? OcrText { get; set; }
    public double? Confidence { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Upload? Upload { get; set; }
}
