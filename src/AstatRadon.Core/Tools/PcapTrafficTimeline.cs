namespace AstatRadon.Core.Tools;

public sealed record PcapTrafficMinute(DateTimeOffset MinuteUtc, int Packets);

/// <summary>Counts matching classified packets in UTC minute buckets, with bounded memory.</summary>
public sealed class PcapTrafficTimeline
{
    public const int MaximumBuckets = 1440;
    private readonly Dictionary<long, int> buckets = new();
    public bool Truncated { get; private set; }

    public void Add(DateTimeOffset timestamp)
    {
        var minute = timestamp.ToUnixTimeSeconds() / 60;
        // Unix seconds may be negative when PCAP-NG applies an interface offset.
        if (timestamp.ToUnixTimeSeconds() < 0 && timestamp.ToUnixTimeSeconds() % 60 != 0) minute--;
        if (buckets.TryGetValue(minute, out var count)) buckets[minute] = count + 1;
        else if (buckets.Count < MaximumBuckets) buckets.Add(minute, 1);
        else Truncated = true;
    }

    public IReadOnlyList<PcapTrafficMinute> Snapshot() => buckets.OrderBy(x => x.Key)
        .Select(x => new PcapTrafficMinute(DateTimeOffset.FromUnixTimeSeconds(x.Key * 60), x.Value)).ToArray();
}