using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Logging;

public sealed class DatabaseLoggerProvider(
    IApplicationLogQueue logQueue,
    DatabaseLogOptions options) : ILoggerProvider, ISupportExternalScope
{
    private IExternalScopeProvider scopeProvider = new LoggerExternalScopeProvider();

    public ILogger CreateLogger(string categoryName)
    {
        return new DatabaseLogger(categoryName, logQueue, options, () => scopeProvider);
    }

    public void SetScopeProvider(IExternalScopeProvider scopeProvider)
    {
        this.scopeProvider = scopeProvider;
    }

    public void Dispose()
    {
    }

    private sealed class DatabaseLogger(
        string categoryName,
        IApplicationLogQueue logQueue,
        DatabaseLogOptions options,
        Func<IExternalScopeProvider> scopeProviderAccessor) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return scopeProviderAccessor().Push(state);
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return options.Enabled
                && logLevel != LogLevel.None
                && logLevel >= options.GetMinimumLogLevel();
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var message = formatter(state, exception);
            if (string.IsNullOrWhiteSpace(message) && exception is null)
            {
                return;
            }

            var scopeValues = ExtractScopeValues();
            var entry = new ApplicationLogEntry
            {
                Level = logLevel.ToString(),
                Category = categoryName,
                Message = message,
                Exception = exception?.ToString(),
                TraceId = Activity.Current?.TraceId.ToString(),
                SpanId = Activity.Current?.SpanId.ToString(),
                CorrelationId = GetValue(scopeValues, "CorrelationId"),
                RequestPath = GetValue(scopeValues, "RequestPath"),
                HttpMethod = GetValue(scopeValues, "HttpMethod"),
                StatusCode = TryGetInt(scopeValues, "StatusCode"),
                UserId = GetValue(scopeValues, "UserId"),
                AdditionalDataJson = scopeValues.Count == 0 ? null : JsonSerializer.Serialize(scopeValues)
            };

            logQueue.TryEnqueue(entry);
        }

        private Dictionary<string, object?> ExtractScopeValues()
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            scopeProviderAccessor().ForEachScope((scope, state) =>
            {
                if (scope is IEnumerable<KeyValuePair<string, object?>> keyValuePairs)
                {
                    foreach (var pair in keyValuePairs)
                    {
                        if (pair.Key == "{OriginalFormat}")
                        {
                            continue;
                        }

                        state[pair.Key] = pair.Value;
                    }
                }
            }, values);

            return values;
        }

        private static string? GetValue(Dictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out var value) ? value?.ToString() : null;
        }

        private static int? TryGetInt(Dictionary<string, object?> values, string key)
        {
            if (!values.TryGetValue(key, out var value) || value is null)
            {
                return null;
            }

            return int.TryParse(value.ToString(), out var parsed) ? parsed : null;
        }
    }
}
