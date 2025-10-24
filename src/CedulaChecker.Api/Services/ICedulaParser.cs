namespace CedulaChecker.Api.Services;

public record CedulaExtractedResult(string Nombre, string Paterno, string Materno, string IdCedula, double Confidence);

public interface ICedulaParser
{
    CedulaExtractedResult Parse(string ocrText);
}
