using Microsoft.Extensions.Logging;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

public sealed class DatabaseLogOptions
{
    public bool Enabled { get; init; }

    public string TableName { get; init; } = "ApplicationLogs";

    public string MinimumLevel { get; init; } = "Error";

    public int BatchSize { get; init; } = 20;

    public int FlushIntervalSeconds { get; init; } = 5;

    public LogLevel GetMinimumLogLevel()
    {
        return Enum.TryParse<LogLevel>(MinimumLevel, ignoreCase: true, out var level)
            ? level
            : LogLevel.Error;
    }
}
