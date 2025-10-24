using CedulaChecker.Api.Data;
using CedulaChecker.Api.Models;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CedulaChecker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Microsoft.AspNetCore.Authorization.Authorize]
public class UploadsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IBackgroundJobClient _jobs;
    private readonly IConfiguration _configuration;

    public UploadsController(AppDbContext db, IWebHostEnvironment env, IBackgroundJobClient jobs, IConfiguration configuration)
    {
        _db = db;
        _env = env;
        _jobs = jobs;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Upload([FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0) return BadRequest("No files provided");

        var storageBase = _configuration.GetSection("Storage").GetValue<string>("BasePath") ?? "Storage";
        var results = new List<object>();

        foreach (var file in files)
        {
            if (file.ContentType != "application/pdf")
            {
                results.Add(new { file.FileName, error = "Invalid MIME type" });
                continue;
            }

            var id = Guid.NewGuid();
            var filename = Path.GetFileName(file.FileName);
            var saveDir = Path.Combine(_env.ContentRootPath, storageBase);
            Directory.CreateDirectory(saveDir);
            var filePath = Path.Combine(saveDir, id + "_" + filename);

            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            var upload = new Upload
            {
                Id = id,
                Filename = filename,
                StoragePath = filePath,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Uploads.Add(upload);
            await _db.SaveChangesAsync();

            // Enqueue Hangfire job
            _jobs.Enqueue<Services.UploadProcessor>(x => x.ProcessUpload(upload.Id));

            results.Add(new { uploadId = upload.Id, filename = upload.Filename, status = upload.Status });
        }

        return Ok(results);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int size = 25)
    {
        var query = _db.Uploads.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
        var items = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();

        var result = items.Select(x => new { x.Id, x.Filename, x.Status, x.CreatedAt }).ToList();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var upload = await _db.Uploads.Include(u => u.ExtractedData).Include(u => u.ExternalResponses).FirstOrDefaultAsync(u => u.Id == id);
        if (upload == null) return NotFound();

        return Ok(new
        {
            upload.Id,
            upload.Filename,
            upload.Status,
            upload.StoragePath,
            extractedData = upload.ExtractedData != null ? new { upload.ExtractedData.DataJson, upload.ExtractedData.OcrText, upload.ExtractedData.Confidence } : null,
            externalResponses = upload.ExternalResponses?.Select(er => new { er.RequestJson, er.ResponseJson, er.ResultsStatus, er.CreatedAt })
        });
    }

    [HttpPost("{id}/reprocess")]
    public async Task<IActionResult> Reprocess(Guid id)
    {
        var upload = await _db.Uploads.FindAsync(id);
        if (upload == null) return NotFound();

        upload.Status = "PENDING";
        upload.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _jobs.Enqueue<Services.UploadProcessor>(x => x.ProcessUpload(upload.Id));
        return Ok(new { upload.Id, upload.Status });
    }
}
