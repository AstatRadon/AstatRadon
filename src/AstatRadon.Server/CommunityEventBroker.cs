using System.Collections.Concurrent;
using System.Threading.Channels;

namespace AstatRadon.Server;

internal sealed class CommunityEventBroker
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<Guid, Channel<long>>> listeners = new(StringComparer.Ordinal);

    public Subscription Subscribe(string channel)
    {
        var id = Guid.NewGuid();
        var stream = Channel.CreateBounded<long>(new BoundedChannelOptions(32)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });
        var channelListeners = listeners.GetOrAdd(channel, _ => new ConcurrentDictionary<Guid, Channel<long>>());
        channelListeners[id] = stream;
        return new Subscription(stream.Reader, () =>
        {
            if (listeners.TryGetValue(channel, out var current))
            {
                current.TryRemove(id, out _);
                if (current.IsEmpty) listeners.TryRemove(new KeyValuePair<string, ConcurrentDictionary<Guid, Channel<long>>>(channel, current));
            }
        });
    }

    public void Publish(string channel, long messageId)
    {
        if (!listeners.TryGetValue(channel, out var channelListeners)) return;
        foreach (var listener in channelListeners.Values) listener.Writer.TryWrite(messageId);
    }

    internal sealed class Subscription(ChannelReader<long> reader, Action dispose) : IDisposable
    {
        public ChannelReader<long> Reader { get; } = reader;
        public void Dispose() => dispose();
    }
}
