namespace AstatRadon.Core.Tools;

public static class SpectreObservedSignals
{
    public sealed record Signal(string Category, string Observation, string Limitation);

    /// <summary>Exports aggregate observations without endpoint names or packet content.</summary>
    public static string ExportAssessment(PcapMetadataReport report, string captureHash, DateTimeOffset assessedAt)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (captureHash is null || captureHash.Length != 64 || !captureHash.All(Uri.IsHexDigit))
            throw new ArgumentException("Нужен SHA-256 исходного захвата.", nameof(captureHash));
        var categories = Evaluate(report).GroupBy(x => x.Category).OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(g => new { category = g.Key, observations = g.Count(), limitation = g.First().Limitation }).ToArray();
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.spectre.assessment.v1",
            assessedAtUtc = assessedAt.ToUniversalTime(),
            captureSha256 = captureHash.ToUpperInvariant(),
            report.PacketCount,
            report.SummaryPacketCount,
            report.DistinctSummaryLimitReached,
            report.TrafficTimelineTruncated,
            categories,
            limitation = "Ограниченная выборка метаданных. Признаки не доказывают инцидент. Происхождение захвата не проверено."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
    /// <summary>Reports visible error responses in bounded metadata, without inferring intent.</summary>
    public static IReadOnlyList<Signal> Evaluate(PcapMetadataReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var signals = new List<Signal>();
        foreach (var item in report.ApplicationMetadata.Take(100))
        {
            if (item.Kind == "DNS response" &&
                (item.Value.Contains(" · NXDOMAIN", StringComparison.Ordinal) ||
                 item.Value.Contains(" · SERVFAIL", StringComparison.Ordinal) ||
                 item.Value.Contains(" · REFUSED", StringComparison.Ordinal)))
                signals.Add(new("Ошибка DNS", item.Value, "Ошибка разрешения может быть обычным сбоем."));
            if (item.Kind == "HTTP response" && item.Value.Length >= 3 &&
                int.TryParse(item.Value.AsSpan(0, 3), out var status) && status is >= 500 and <= 599)
                signals.Add(new("Ошибка HTTP", item.Value, "Код 5xx не устанавливает причину сбоя."));
        }
        foreach (var burst in PcapTrafficTimeline.FindBursts(report.TrafficTimeline).Take(20))
            signals.Add(new("Всплеск трафика", $"{burst.MinuteUtc:u} · {burst.Packets} пакетов · {burst.Ratio:F1}× медианы",
                "Объём зависит от фильтров и полноты захвата."));
        return signals;
    }
}
