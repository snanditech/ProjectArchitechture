using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;
using ProjectArchitectureSetup.Infrastructure.Persistence.Database;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Logging;

public sealed class DatabaseLogBackgroundService(
    IApplicationLogQueue logQueue,
    SqlConnectionFactory connectionFactory,
    DatabaseLogOptions options,
    ILogger<DatabaseLogBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var batch = new List<ApplicationLogEntry>();
        var flushInterval = TimeSpan.FromSeconds(Math.Max(1, options.FlushIntervalSeconds));
        var nextFlushUtc = DateTimeOffset.UtcNow.Add(flushInterval);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var waitToReadTask = logQueue.WaitToReadAsync(stoppingToken).AsTask();
                var timeUntilFlush = nextFlushUtc - DateTimeOffset.UtcNow;
                if (timeUntilFlush < TimeSpan.Zero)
                {
                    timeUntilFlush = TimeSpan.Zero;
                }

                var delayTask = batch.Count > 0
                    ? Task.Delay(timeUntilFlush, stoppingToken)
                    : Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);

                var completedTask = await Task.WhenAny(waitToReadTask, delayTask);
                if (completedTask == delayTask)
                {
                    await FlushBatchAsync(batch, stoppingToken);
                    nextFlushUtc = DateTimeOffset.UtcNow.Add(flushInterval);
                    continue;
                }

                var canRead = await waitToReadTask;
                if (!canRead)
                {
                    break;
                }

                while (logQueue.TryDequeue(out var entry) && entry is not null)
                {
                    batch.Add(entry);

                    if (batch.Count >= Math.Max(1, options.BatchSize))
                    {
                        await FlushBatchAsync(batch, stoppingToken);
                        nextFlushUtc = DateTimeOffset.UtcNow.Add(flushInterval);
                    }
                }

                if (batch.Count > 0 && DateTimeOffset.UtcNow >= nextFlushUtc)
                {
                    await FlushBatchAsync(batch, stoppingToken);
                    nextFlushUtc = DateTimeOffset.UtcNow.Add(flushInterval);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (batch.Count > 0)
            {
                await FlushBatchAsync(batch, CancellationToken.None);
            }
        }
    }

    private async Task FlushBatchAsync(List<ApplicationLogEntry> batch, CancellationToken cancellationToken)
    {
        if (batch.Count == 0)
        {
            return;
        }

        const string sql = """
            INSERT INTO dbo.ApplicationLogs
            (
                Id,
                LoggedUtc,
                Level,
                Category,
                Message,
                Exception,
                TraceId,
                SpanId,
                CorrelationId,
                RequestPath,
                HttpMethod,
                StatusCode,
                UserId,
                AdditionalDataJson
            )
            VALUES
            (
                @Id,
                @LoggedUtc,
                @Level,
                @Category,
                @Message,
                @Exception,
                @TraceId,
                @SpanId,
                @CorrelationId,
                @RequestPath,
                @HttpMethod,
                @StatusCode,
                @UserId,
                @AdditionalDataJson
            );
            """;

        try
        {
            await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await connection.ExecuteAsync(new CommandDefinition(sql, batch, cancellationToken: cancellationToken));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to flush {Count} application log entries to SQL.", batch.Count);
        }
        finally
        {
            batch.Clear();
        }
    }
}
