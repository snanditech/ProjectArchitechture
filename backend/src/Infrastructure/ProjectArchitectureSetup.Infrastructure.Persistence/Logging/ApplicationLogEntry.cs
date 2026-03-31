namespace ProjectArchitectureSetup.Infrastructure.Persistence.Logging;

public sealed class ApplicationLogEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTimeOffset LoggedUtc { get; init; } = DateTimeOffset.UtcNow;

    public string Level { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string? Exception { get; init; }

    public string? TraceId { get; init; }

    public string? SpanId { get; init; }

    public string? CorrelationId { get; init; }

    public string? RequestPath { get; init; }

    public string? HttpMethod { get; init; }

    public int? StatusCode { get; init; }

    public string? UserId { get; init; }

    public string? AdditionalDataJson { get; init; }
}
