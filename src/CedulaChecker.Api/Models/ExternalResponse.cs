using System.ComponentModel.DataAnnotations;

namespace CedulaChecker.Api.Models;

public class ExternalResponse
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UploadId { get; set; }
    public string RequestJson { get; set; } = "{}";
    public string ResponseJson { get; set; } = "{}";
    public string? ResultsStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Upload? Upload { get; set; }
}
