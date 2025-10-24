namespace CedulaChecker.Api.Services;

public interface IExternalVerificationClient
{
    /// <summary>
    /// Send verification request and return raw JSON response.
    /// </summary>
    Task<string> VerifyAsync(object requestBody, CancellationToken cancellationToken = default);
}
