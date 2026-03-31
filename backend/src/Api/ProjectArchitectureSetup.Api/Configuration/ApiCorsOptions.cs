namespace ProjectArchitectureSetup.Api.Configuration;

public sealed class ApiCorsOptions
{
    public string[] AllowedOrigins { get; init; } = [];
}
