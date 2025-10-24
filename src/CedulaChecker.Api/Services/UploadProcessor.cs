using CedulaChecker.Api.Data;
using CedulaChecker.Api.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CedulaChecker.Api.Services;

public class UploadProcessor
{
    private readonly AppDbContext _db;
    private readonly IOcrAdapter _ocr;
    private readonly ICedulaParser _parser;
    private readonly IExternalVerificationClient _external;

    public UploadProcessor(AppDbContext db, IOcrAdapter ocr, ICedulaParser parser, IExternalVerificationClient external)
    {
        _db = db;
        _ocr = ocr;
        _parser = parser;
        _external = external;
    }

    // This method will be enqueued by Hangfire
    public async Task ProcessUpload(Guid uploadId)
    {
        var upload = await _db.Uploads.FindAsync(uploadId);
        if (upload == null) return;

        try
        {
            upload.Status = "PROCESSING";
            upload.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var ocrText = await _ocr.ExtractTextAsync(upload.StoragePath);

            var extracted = _parser.Parse(ocrText);

            var extractedEntity = new ExtractedData
            {
                UploadId = upload.Id,
                DataJson = JsonConvert.SerializeObject(new { nombre = extracted.Nombre, paterno = extracted.Paterno, materno = extracted.Materno, idCedula = extracted.IdCedula }),
                OcrText = ocrText,
                Confidence = extracted.Confidence
            };
            _db.ExtractedData.Add(extractedEntity);
            await _db.SaveChangesAsync();

            if (string.IsNullOrEmpty(extracted.IdCedula))
            {
                upload.Status = "ERROR";
                upload.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return;
            }

            // Prepare request body
            var requestBody = new { nombre = extracted.Nombre, paterno = extracted.Paterno, materno = extracted.Materno, idCedula = extracted.IdCedula };

            try
            {
                var resp = await _external.VerifyAsync(requestBody);
                var externalEntity = new ExternalResponse
                {
                    UploadId = upload.Id,
                    RequestJson = JsonConvert.SerializeObject(requestBody),
                    ResponseJson = resp
                };
                // try to parse results.status
                try
                {
                    dynamic? parsed = JsonConvert.DeserializeObject(resp);
                    externalEntity.ResultsStatus = parsed?.results?.status ?? null;
                }
                catch { }

                _db.ExternalResponses.Add(externalEntity);
                await _db.SaveChangesAsync();

                upload.Status = externalEntity.ResultsStatus == "FOUND" ? "VERIFIED" : "NOT_FOUND";
                upload.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var externalEntity = new ExternalResponse
                {
                    UploadId = upload.Id,
                    RequestJson = JsonConvert.SerializeObject(requestBody),
                    ResponseJson = JsonConvert.SerializeObject(new { error = ex.Message }),
                    ResultsStatus = null
                };
                _db.ExternalResponses.Add(externalEntity);
                upload.Status = "API_ERROR";
                upload.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

        }
        catch (Exception)
        {
            upload.Status = "ERROR";
            upload.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}
