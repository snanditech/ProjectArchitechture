using System.Threading.Channels;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Logging;

public sealed class ApplicationLogQueue : IApplicationLogQueue
{
    private readonly Channel<ApplicationLogEntry> channel = Channel.CreateBounded<ApplicationLogEntry>(
        new BoundedChannelOptions(5000)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.DropOldest
        });

    public bool TryEnqueue(ApplicationLogEntry entry)
    {
        return channel.Writer.TryWrite(entry);
    }

    public ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken)
    {
        return channel.Reader.WaitToReadAsync(cancellationToken);
    }

    public bool TryDequeue(out ApplicationLogEntry? entry)
    {
        return channel.Reader.TryRead(out entry);
    }
}
