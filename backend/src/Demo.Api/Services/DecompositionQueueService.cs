using System.Threading.Channels;

namespace Demo.Api.Services;

/// <summary>Passes decomposition job ids to the background worker.</summary>
public sealed class DecompositionQueueService
{
    private readonly Channel<string> _channel = Channel.CreateUnbounded<string>(new UnboundedChannelOptions
    {
        SingleReader = true,
        SingleWriter = false
    });

    public ValueTask EnqueueAsync(string jobId, CancellationToken cancellationToken = default) =>
        _channel.Writer.WriteAsync(jobId, cancellationToken);

    public ChannelReader<string> Reader => _channel.Reader;
}
