using System.Threading.Channels;

namespace AstatRadon.Server;

internal sealed class CommunityEventBroker
{
    private readonly object gate = new();
    private readonly Dictionary<string, Dictionary<Guid, Channel<long>>> listeners = new(StringComparer.Ordinal);

    public Subscription Subscribe(string channel)
    {
        var id = Guid.NewGuid();
        var stream = Channel.CreateBounded<long>(new BoundedChannelOptions(32)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });
        lock (gate)
        {
            if (!listeners.TryGetValue(channel, out var group))
                listeners[channel] = group = new Dictionary<Guid, Channel<long>>();
            group.Add(id, stream);
        }
        return new Subscription(stream.Reader, () =>
        {
            lock (gate)
            {
                if (listeners.TryGetValue(channel, out var group) && group.Remove(id))
                {
                    stream.Writer.TryComplete();
                    if (group.Count == 0) listeners.Remove(channel);
                }
            }
        });
    }

    public void Publish(string channel, long messageId)
    {
        lock (gate)
        {
            if (!listeners.TryGetValue(channel, out var group)) return;
            foreach (var listener in group.Values) listener.Writer.TryWrite(messageId);
        }
    }

    internal sealed class Subscription(ChannelReader<long> reader, Action dispose) : IDisposable
    {
        public ChannelReader<long> Reader { get; } = reader;
        public void Dispose() => dispose();
    }
}
