using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace CedulaChecker.Api.Services;

public class ExternalVerificationClient : IExternalVerificationClient
{
    private readonly ExternalProviderOptions _options;
    private readonly HttpClient _http;

    public ExternalVerificationClient(IOptions<ExternalProviderOptions> options)
    {
        _options = options.Value;
        _http = new HttpClient();
        if (!string.IsNullOrEmpty(_options.ApiKey)) _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_options.ApiKey}");
    }

    public async Task<string> VerifyAsync(object requestBody, CancellationToken cancellationToken = default)
    {
        // Stub: If Endpoint is not configured, return a fake FOUND response. Otherwise perform HTTP POST.
        if (string.IsNullOrEmpty(_options.Endpoint))
        {
            var fake = new { results = new { status = "FOUND" } };
            return JsonConvert.SerializeObject(fake);
        }

        var json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync(_options.Endpoint!, content, cancellationToken);
        var respText = await resp.Content.ReadAsStringAsync(cancellationToken);
        return respText;
    }
}
