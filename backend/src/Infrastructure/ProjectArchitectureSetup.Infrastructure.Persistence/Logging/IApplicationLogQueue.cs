namespace ProjectArchitectureSetup.Infrastructure.Persistence.Logging;

public interface IApplicationLogQueue
{
    bool TryEnqueue(ApplicationLogEntry entry);

    ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken);

    bool TryDequeue(out ApplicationLogEntry? entry);
}
