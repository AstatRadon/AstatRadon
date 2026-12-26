namespace AstatRadon.Core.Tools;

public static class SpectreObservedSignals
{
    public sealed record Signal(string Category, string Observation, string Limitation);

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
