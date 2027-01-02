namespace AstatRadon.Core.Tools;

public static class SpectreObservedSignals
{
    public sealed record Signal(string Category, string Observation, string Limitation)
    {
        public int? PacketOccurrences { get; init; }
    }

    /// <summary>Exports aggregate observations without endpoint names or packet content.</summary>
    public static string ExportAssessment(PcapMetadataReport report, string captureHash, DateTimeOffset assessedAt)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (captureHash is null || captureHash.Length != 64 || !captureHash.All(Uri.IsHexDigit))
            throw new ArgumentException("Нужен SHA-256 исходного захвата.", nameof(captureHash));
        var categories = Evaluate(report).GroupBy(x => x.Category).OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(g => new { category = g.Key, observations = g.Count(),
                packetOccurrences = g.All(s => s.PacketOccurrences.HasValue)
                    ? (long?)g.Sum(s => (long)s.PacketOccurrences!.Value) : null,
                limitation = g.First().Limitation }).ToArray();
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.spectre.assessment.v3",
            assessedAtUtc = assessedAt.ToUniversalTime(),
            captureSha256 = captureHash.ToUpperInvariant(),
            report.PacketCount,
            report.SummaryPacketCount,
            report.TruncatedPacketCount,
            report.UnclassifiedPacketCount,
            report.SummaryTimestampsIncomplete,
            report.DistinctSummaryLimitReached,
            report.TrafficTimelineTruncated,
            report.TcpReassemblyLimited,
            categories,
            limitation = "Ограниченная выборка метаданных. Признаки не доказывают инцидент. Происхождение захвата не проверено."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
    public static bool VerifyAssessment(string json, PcapMetadataReport report, string captureHash)
    {
        if (json is null || System.Text.Encoding.UTF8.GetByteCount(json) > 262144) return false;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json, new() { MaxDepth = 16 });
            var root = doc.RootElement;
            if (root.ValueKind != System.Text.Json.JsonValueKind.Object ||
                !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("assessedAtUtc", out var time) ||
                time.ValueKind != System.Text.Json.JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            var expected = System.Text.Json.Nodes.JsonNode.Parse(ExportAssessment(report, captureHash, stamp));
            // Older v2 assessments did not record TCP limitations.
            if (root.TryGetProperty("schema", out var schema) && schema.ValueKind == System.Text.Json.JsonValueKind.String &&
                schema.GetString() == "astatradon.spectre.assessment.v2" && !report.TcpReassemblyLimited)
            {
                var old = expected!.AsObject();
                old["schema"] = "astatradon.spectre.assessment.v2";
                old.Remove("TcpReassemblyLimited");
            }
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json), expected);
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
    /// <summary>Reports visible error responses in bounded metadata, without inferring intent.</summary>
    public static IReadOnlyList<Signal> Evaluate(PcapMetadataReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var signals = new List<Signal>();
        foreach (var item in report.ApplicationMetadata.Take(100))
        {
            if (item.PacketOccurrences < 1) continue;
            // The analyzer appends the packet count to the response metadata.
            var value = item.Value.Split(" · ", StringSplitOptions.None);
            var response = value.Length > 1 && value[^1].EndsWith(" пак.", StringComparison.Ordinal)
                ? value[^2] : value[^1];
            if (item.Kind == "DNS response" && response is "NXDOMAIN" or "SERVFAIL" or "REFUSED")
                signals.Add(new("Ошибка DNS", item.Value, "Ошибка разрешения может быть обычным сбоем.")
                    { PacketOccurrences = item.PacketOccurrences });
            if (item.Kind == "HTTP response" && response.Length == 3 &&
                response[0] == '5' && response[1] is >= '0' and <= '9' && response[2] is >= '0' and <= '9')
                signals.Add(new("Ошибка HTTP", item.Value, "Код 5xx не устанавливает причину сбоя.")
                    { PacketOccurrences = item.PacketOccurrences });
        }
        foreach (var burst in PcapTrafficTimeline.FindBursts(report.TrafficTimeline).Take(20))
            signals.Add(new("Всплеск трафика", $"{burst.MinuteUtc:u} · {burst.Packets} пакетов · {burst.Ratio:F1}× медианы",
                "Объём зависит от фильтров и полноты захвата."));
        return signals;
    }
}
