namespace AstatRadon.Core.Tools;

public static class SpectreMaterialSummary
{
    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest Create(PcapMetadataReport report, string captureHash)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (captureHash is null || captureHash.Length != 64 || !captureHash.All(Uri.IsHexDigit))
            throw new ArgumentException("Нужен SHA-256 исходного захвата.", nameof(captureHash));
        var protocols = string.Join(", ", report.ProtocolCounts.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Take(12).Select(x => $"{x.Key}: {x.Value}"));
        var bursts = PcapTrafficTimeline.FindBursts(report.TrafficTimeline);
        var signals = SpectreObservedSignals.Evaluate(report);
        var categories = string.Join(", ", signals.GroupBy(x => x.Category).OrderBy(g => g.Key)
            .Select(g => $"{g.Key}: {g.Count()}"));
        var summary = $"Локальный анализ {report.Format} · {report.LinkType}. SHA-256 захвата {captureHash.ToUpperInvariant()}. " +
            $"Пакетов {report.PacketCount}, в сводке {report.SummaryPacketCount}, обрезано {report.TruncatedPacketCount}. " +
            $"Период UTC {report.FirstPacketUtc:u} — {report.LastPacketUtc:u}. Протоколы: {protocols}. " +
            $"Фильтры: протокол {report.AppliedProtocolFilter ?? "все"}, адрес {(report.AppliedAddressFilter is null ? "все" : "задан")}, порт {report.AppliedPortFilter?.ToString() ?? "все"}. " +
            $"Минут с эвристическим всплеском: {bursts.Count}. " +
            $"Категории наблюдений: {(categories.Length == 0 ? "не найдены" : categories)}. " +
            $"Ограничения сводки: {(report.DistinctSummaryLimitReached || report.TrafficTimelineTruncated ? "достигнут лимит" : "лимит не отмечен")}. " +
            $"Неклассифицировано пакетов: {report.UnclassifiedPacketCount}. " +
            $"Временные метки: {(report.SummaryTimestampsIncomplete ? "неполные" : "неполнота не отмечена")}. " +
            "Исходные пакеты и адреса не передаются. Всплески не доказывают инцидент. Происхождение захвата требует проверки.";
        if (summary.Length > 4000) throw new ArgumentException("Сводка слишком длинная.");
        return new("SPECTRE · сводка захвата", "Локальный анализ PCAP", $"SHA-256 {captureHash.ToUpperInvariant()}", summary, 1, "lead", captureHash.ToLowerInvariant());
    }
}
