using System.Text.RegularExpressions;

namespace CedulaChecker.Api.Services;

public class CedulaParser : ICedulaParser
{
    // Basic heuristics: look for 'Cédula' token and name lines. This is intentionally simple.
    public CedulaExtractedResult Parse(string ocrText)
    {
        if (string.IsNullOrWhiteSpace(ocrText))
            return new CedulaExtractedResult("", "", "", "", 0);

        var lines = ocrText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length > 0).ToList();

        string idCedula = "";
        // buscar token Cédula
        var idMatch = Regex.Match(ocrText, @"C[eé]dula[:\s]*([A-Za-z0-9-]+)", RegexOptions.IgnoreCase);
        if (idMatch.Success) idCedula = idMatch.Groups[1].Value.Trim();

        // fallback: buscar cualquier token que parezca id (4+ alnum)
        if (string.IsNullOrEmpty(idCedula))
        {
            var tokenMatch = Regex.Match(ocrText, @"\b([A-Za-z0-9]{4,})\b");
            if (tokenMatch.Success) idCedula = tokenMatch.Groups[1].Value;
        }

        // Name heuristics: primera linea o linea que contenga dos o tres tokens con capitalized words
        string nombre = "";
        string paterno = "";
        string materno = "";

        foreach (var line in lines.Take(5)) // revisar primeras 5 líneas
        {
            var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length >= 2 && tokens.Length <= 5 && tokens.All(t => char.IsUpper(t[0]) || char.IsLetter(t[0])))
            {
                if (tokens.Length == 2)
                {
                    nombre = tokens[0];
                    paterno = tokens[1];
                }
                else if (tokens.Length == 3)
                {
                    nombre = tokens[0];
                    paterno = tokens[1];
                    materno = tokens[2];
                }
                else
                {
                    // assume last two are apellidos
                    paterno = tokens[^2];
                    materno = tokens[^1];
                    nombre = string.Join(' ', tokens.Take(tokens.Length - 2));
                }
                break;
            }
        }

        // confidence heuristics rudimentarias
        double confidence = 0.5;
        if (!string.IsNullOrEmpty(idCedula)) confidence += 0.2;
        if (!string.IsNullOrEmpty(nombre)) confidence += 0.2;
        if (!string.IsNullOrEmpty(paterno)) confidence += 0.05;

        return new CedulaExtractedResult(nombre, paterno, materno, idCedula, Math.Min(confidence, 1.0));
    }
}
