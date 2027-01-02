namespace AstatRadon.Core.Tools;

public sealed record SpectreProtocolChange(string Protocol, int Before, int After)
{
    public int Difference => After - Before;
}

public sealed record SpectreCaptureComparison(IReadOnlyList<SpectreProtocolChange> Protocols,
    int BeforePackets, int AfterPackets, bool Limited)
{
    public IReadOnlyList<string> Limitations { get; init; } = [];
    public double? BeforePacketsPerSecond { get; init; }
    public double? AfterPacketsPerSecond { get; init; }
}

/// <summary>Compares aggregate protocol counts from locally analyzed captures.</summary>
public static class SpectreCaptureComparer
{
    public static SpectreCaptureComparison Compare(PcapMetadataReport before, PcapMetadataReport after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        if (!string.Equals(before.LinkType, after.LinkType, StringComparison.Ordinal))
            throw new ArgumentException("Для сравнения нужны одинаковые типы канального уровня.");
        if (before.SummaryPacketCount < 0 || after.SummaryPacketCount < 0 ||
            before.ProtocolCounts.Values.Any(n => n < 0) || after.ProtocolCounts.Values.Any(n => n < 0))
            throw new ArgumentException("Количество пакетов не может быть отрицательным.");
        if (before.AppliedProtocolFilter != after.AppliedProtocolFilter ||
            before.AppliedAddressFilter != after.AppliedAddressFilter ||
            before.AppliedPortFilter != after.AppliedPortFilter)
            throw new ArgumentException("Для сравнения нужны одинаковые фильтры захвата.");
        var keys = before.ProtocolCounts.Keys.Concat(after.ProtocolCounts.Keys).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);
        var changes = keys.Select(key => new SpectreProtocolChange(key,
            before.ProtocolCounts.GetValueOrDefault(key), after.ProtocolCounts.GetValueOrDefault(key))).ToArray();
        var limitations = new List<string>();
        if (before.TcpReassemblyLimited || after.TcpReassemblyLimited)
            limitations.Add("Сборка TCP-префиксов ограничена или обнаружены конфликтующие сегменты");
        if (before.DistinctSummaryLimitReached || after.DistinctSummaryLimitReached)
            limitations.Add("Достигнут лимит различных записей");
        if (before.TrafficTimelineTruncated || after.TrafficTimelineTruncated)
            limitations.Add("Временная шкала усечена");
        if (before.TruncatedPacketCount > 0 || after.TruncatedPacketCount > 0)
            limitations.Add("Есть обрезанные пакеты");
        if (before.UnclassifiedPacketCount > 0 || after.UnclassifiedPacketCount > 0)
            limitations.Add("Есть неклассифицированные пакеты");
        if (before.SummaryTimestampsIncomplete || after.SummaryTimestampsIncomplete)
            limitations.Add("У части пакетов сводки отсутствуют временные метки");
        return new(changes, before.SummaryPacketCount, after.SummaryPacketCount, limitations.Count > 0)
        {
            Limitations = limitations.AsReadOnly(),
            BeforePacketsPerSecond = Rate(before),
            AfterPacketsPerSecond = Rate(after)
        };
    }

    // Observed span is not the capture duration when no packets were recorded at its edges.
    private static double? Rate(PcapMetadataReport report)
    {
        if (report.SummaryTimestampsIncomplete ||
            report.FirstSummaryPacketUtc is not { } first || report.LastSummaryPacketUtc is not { } last) return null;
        var seconds = (last - first).TotalSeconds;
        return seconds > 0 ? report.SummaryPacketCount / seconds : null;
    }
}
