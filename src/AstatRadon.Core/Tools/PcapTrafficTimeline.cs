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

    public static string ExportCsv(IReadOnlyList<PcapTrafficMinute> minutes)
    {
        if (minutes.Count > MaximumBuckets) throw new ArgumentException("Слишком много минут.", nameof(minutes));
        var csv = new System.Text.StringBuilder("minute_utc,packets\n");
        foreach (var item in minutes.OrderBy(x => x.MinuteUtc))
        {
            if (item.Packets < 0) throw new ArgumentException("Недопустимое число пакетов.", nameof(minutes));
            csv.Append(item.MinuteUtc.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture));
            csv.Append(',').Append(item.Packets.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
        }
        return csv.ToString();
    }

    public IReadOnlyList<PcapTrafficMinute> Snapshot() => buckets.OrderBy(x => x.Key)
        .Select(x => new PcapTrafficMinute(DateTimeOffset.FromUnixTimeSeconds(x.Key * 60), x.Value)).ToArray();
}