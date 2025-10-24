namespace CedulaChecker.Api.Services;

public class StorageOptions
{
    public string? BasePath { get; set; }
}

public class ExternalProviderOptions
{
    public string? Endpoint { get; set; }
    public string? ApiKey { get; set; }
}
