namespace AstatRadon.Core.Tools;

public static class ShadowSeriesSummary
{
    // Export only receipt metadata. Source records remain on the server.
    public static string Export(string domain, string recordType, IReadOnlyList<ShadowObservationReceipt> observations)
    {
        if (string.IsNullOrWhiteSpace(domain) || domain.Length > 253 ||
            recordType is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT"))
            throw new ArgumentException("Некорректная цель SHADOW.");
        _ = Describe(observations);
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.shadow.series.v1",
            domain = domain.Trim().TrimEnd('.').ToLowerInvariant(),
            recordType,
            observations = observations.Select(o => new
            {
                observedAt = o.ObservedAt.ToUniversalTime(),
                changeKind = o.ChangeKind,
                contentHash = o.ContentHash.ToUpperInvariant()
            }),
            limitation = "Сводка не удостоверяет происхождение снимков."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
    public static bool Verify(string json, string domain, string recordType, IReadOnlyList<ShadowObservationReceipt> observations)
    {
        if (json is null || System.Text.Encoding.UTF8.GetByteCount(json) > BoundedJsonReader.MaximumExportBytes) return false;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json, new() { MaxDepth = 16 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(doc.RootElement)) return false;
            var expected = System.Text.Json.Nodes.JsonNode.Parse(Export(domain, recordType, observations));
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json), expected);
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
    public static string Describe(IReadOnlyList<ShadowObservationReceipt> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count is < 1 or > ShadowObservationSeries.MaximumObservations)
            throw new ArgumentException("Некорректное число снимков.");
        int changes = 0;
        var lines = new List<string>();
        for (int i = 0; i < observations.Count; i++)
        {
            var current = observations[i];
            if (current is null || current.ContentHash is not { Length: 64 } || !current.ContentHash.All(Uri.IsHexDigit) ||
                current.ChangeKind is not ("baseline" or "unchanged" or "changed") || current.ObservedAt == default)
                throw new ArgumentException("Некорректный снимок SHADOW.");
            if (i > 0 && current.ObservedAt <= observations[i - 1].ObservedAt)
                throw new ArgumentException("Нарушен порядок времени снимков.");
            bool changed = i > 0 && !string.Equals(current.ContentHash, observations[i - 1].ContentHash, StringComparison.OrdinalIgnoreCase);
            if (i > 0 && current.ChangeKind != (changed ? "changed" : "unchanged"))
                throw new ArgumentException("Тип изменения не соответствует хешам последовательных снимков.");
            if (changed) changes++;
            lines.Add($"{i + 1} · {current.ObservedAt.ToUniversalTime():u} · {(i == 0 ? "базовый" : changed ? "изменился" : "без изменений")} · {current.ChangeKind}\nSHA-256: {current.ContentHash}");
        }
        return $"Снимков: {observations.Count}, переходов с изменением хеша: {changes}.\n\n" + string.Join("\n\n", lines);
    }
}
