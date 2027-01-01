namespace AstatRadon.Core.Tools;

public sealed record PcapTrafficMinute(DateTimeOffset MinuteUtc, int Packets)
{
    public IReadOnlyDictionary<string, int> Protocols { get; init; } = new Dictionary<string, int>();
}

/// <summary>Counts matching classified packets in UTC minute buckets, with bounded memory.</summary>
public sealed class PcapTrafficTimeline
{
    public const int MaximumBuckets = 1440;
    private readonly Dictionary<long, int> buckets = new();
    private readonly Dictionary<(long Minute, string Protocol), int> protocols = new();
    private static readonly HashSet<string> SupportedProtocols = new(StringComparer.Ordinal)
        { "TCP", "UDP", "ICMPv4", "ICMPv6", "IPv4", "IPv6", "Other" };
    public bool Truncated { get; private set; }

    public void Add(DateTimeOffset timestamp, string? protocol = null)
    {
        var minute = timestamp.ToUnixTimeSeconds() / 60;
        // Unix seconds may be negative when PCAP-NG applies an interface offset.
        if (timestamp.ToUnixTimeSeconds() < 0 && timestamp.ToUnixTimeSeconds() % 60 != 0) minute--;
        if (buckets.TryGetValue(minute, out var count)) buckets[minute] = count + 1;
        else if (buckets.Count < MaximumBuckets) buckets.Add(minute, 1);
        else { Truncated = true; return; }
        if (protocol is not null)
        {
            var key = (minute, SupportedProtocols.Contains(protocol) ? protocol : "Other");
            protocols[key] = protocols.GetValueOrDefault(key) + 1;
        }
    }

    public sealed record TrafficBurst(DateTimeOffset MinuteUtc, int Packets, double Baseline, double Ratio);

    public static string ExportBurstReview(PcapMetadataReport report, string captureSha256, int minimumPackets, double minimumRatio, DateTimeOffset reviewedAt)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (captureSha256 is not { Length: 64 } || !captureSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Нужен SHA-256 исходного захвата.", nameof(captureSha256));
        var bursts = FindBursts(report.TrafficTimeline, minimumPackets, minimumRatio);
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.spectre.bursts.v1",
            reviewedAtUtc = reviewedAt.ToUniversalTime(),
            captureSha256 = captureSha256.ToUpperInvariant(),
            minimumPackets, minimumRatio,
            report.TrafficTimelineTruncated,
            observedMinutes = report.TrafficTimeline.Count,
            bursts,
            limitation = "Порог применяется к наблюдаемым минутам с учётом фильтров захвата. Всплеск не доказывает инцидент. Происхождение захвата не проверено."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>Verifies an exported review against the selected capture and thresholds.</summary>
    public static bool VerifyBurstReview(string json, PcapMetadataReport report, string captureSha256,
        int minimumPackets, double minimumRatio)
    {
        if (json is null || System.Text.Encoding.UTF8.GetByteCount(json) > 524288) return false;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json, new System.Text.Json.JsonDocumentOptions { MaxDepth = 8 });
            var root = doc.RootElement;
            if (root.ValueKind != System.Text.Json.JsonValueKind.Object ||
                !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("reviewedAtUtc", out var time) ||
                time.ValueKind != System.Text.Json.JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            var expected = ExportBurstReview(report, captureSha256, minimumPackets, minimumRatio, stamp);
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json),
                System.Text.Json.Nodes.JsonNode.Parse(expected));
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>Flags unusually busy observed minutes against the median of observed minutes.</summary>
    public static IReadOnlyList<TrafficBurst> FindBursts(IReadOnlyList<PcapTrafficMinute> minutes, int minimumPackets = 100, double minimumRatio = 3)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        if (minutes.Count > MaximumBuckets || minimumPackets < 1 || !double.IsFinite(minimumRatio) || minimumRatio < 1 ||
            minutes.Any(m => m.Packets < 0) || minutes.Select(m => m.MinuteUtc).Distinct().Count() != minutes.Count)
            throw new ArgumentException("Некорректная сводка минут.");
        if (minutes.Count < 3) return [];
        var counts = minutes.Select(m => m.Packets).Order().ToArray();
        double median = counts.Length % 2 == 1 ? counts[counts.Length / 2] :
            ((double)counts[counts.Length / 2 - 1] + counts[counts.Length / 2]) / 2;
        var baseline = Math.Max(1, median);
        return minutes.Where(m => m.Packets >= minimumPackets && m.Packets / baseline >= minimumRatio)
            .Select(m => new TrafficBurst(m.MinuteUtc.ToUniversalTime(), m.Packets, baseline, m.Packets / baseline))
            .OrderByDescending(m => m.Ratio).ThenBy(m => m.MinuteUtc).ToArray();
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

    public static string ExportProtocolCsv(IReadOnlyList<PcapTrafficMinute> minutes)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        if (minutes.Count > MaximumBuckets) throw new ArgumentException("Слишком много минут.", nameof(minutes));
        var csv = new System.Text.StringBuilder("minute_utc,protocol,packets\n");
        foreach (var minute in minutes.OrderBy(x => x.MinuteUtc))
        {
            if (minute.Packets < 0 || minute.Protocols.Any(p => !SupportedProtocols.Contains(p.Key) || p.Value < 0) ||
                minute.Protocols.Sum(p => (long)p.Value) > minute.Packets)
                throw new ArgumentException("Некорректная сводка протоколов.", nameof(minutes));
            foreach (var protocol in minute.Protocols.OrderBy(p => p.Key, StringComparer.Ordinal))
                csv.Append(minute.MinuteUtc.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture))
                    .Append(',').Append(protocol.Key).Append(',')
                    .Append(protocol.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
        }
        return csv.ToString();
    }

    public IReadOnlyList<PcapTrafficMinute> Snapshot() => buckets.OrderBy(x => x.Key)
        .Select(x => new PcapTrafficMinute(DateTimeOffset.FromUnixTimeSeconds(x.Key * 60), x.Value)
        {
            Protocols = SupportedProtocols.Where(p => protocols.ContainsKey((x.Key, p)))
                .ToDictionary(p => p, p => protocols[(x.Key, p)], StringComparer.Ordinal)
        }).ToArray();
}
