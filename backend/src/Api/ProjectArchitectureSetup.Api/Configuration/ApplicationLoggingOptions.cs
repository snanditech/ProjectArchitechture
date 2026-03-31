namespace ProjectArchitectureSetup.Api.Configuration;

public sealed class ApplicationLoggingOptions
{
    public bool UseJsonConsole { get; init; } = true;

    public bool IncludeScopes { get; init; } = true;

    public string CorrelationIdHeader { get; init; } = "X-Correlation-ID";

    public int SlowRequestThresholdMs { get; init; } = 1500;
}
