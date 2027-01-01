namespace AstatRadon.Core.Tools;

public sealed record ReferenceDifference(string FileName, string Status, string? PreviousSha256, string? CurrentSha256);

public static class ForensicReferenceComparison
{
    public static bool Verify(ReadOnlyMemory<byte> report,
        IReadOnlyDictionary<string, string> previous, IReadOnlyDictionary<string, string> current)
    {
        if (report.Length is < 1 or > 1_048_576) throw new ArgumentException("Недопустимый размер отчёта.");
        using var document = System.Text.Json.JsonDocument.Parse(report,
            new System.Text.Json.JsonDocumentOptions { MaxDepth = 6 });
        var root = document.RootElement;
        if (root.ValueKind != System.Text.Json.JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
            root.EnumerateObject().Count() != 5 ||
            !root.TryGetProperty("format", out var format) || format.ValueKind != System.Text.Json.JsonValueKind.String ||
            format.GetString() != "astatradon-reference-comparison-v1" ||
            !root.TryGetProperty("comparedAtUtc", out var timestamp) || timestamp.ValueKind != System.Text.Json.JsonValueKind.String ||
            !timestamp.TryGetDateTimeOffset(out var comparedAt) || comparedAt.Offset != TimeSpan.Zero)
            throw new ArgumentException("Некорректный отчёт сравнения.");
        // Compare the entire expected report, including each result and both fingerprints.
        using var expected = System.Text.Json.JsonDocument.Parse(Export(previous, current, comparedAt));
        return System.Text.Json.Nodes.JsonNode.DeepEquals(
            System.Text.Json.Nodes.JsonNode.Parse(root.GetRawText()),
            System.Text.Json.Nodes.JsonNode.Parse(expected.RootElement.GetRawText()));
    }

    public static string Export(IReadOnlyDictionary<string, string> previous,
        IReadOnlyDictionary<string, string> current, DateTimeOffset comparedAt)
    {
        var differences = Compare(previous, current);
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            format = "astatradon-reference-comparison-v1",
            comparedAtUtc = comparedAt.ToUniversalTime(),
            previousListSha256 = Fingerprint(previous),
            currentListSha256 = Fingerprint(current),
            differences = differences.Select(d => new
            {
                fileName = d.FileName, status = d.Status,
                previousSha256 = d.PreviousSha256, currentSha256 = d.CurrentSha256
            })
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    // Fingerprints identify normalized list content, not the original JSON bytes.
    private static string Fingerprint(IReadOnlyDictionary<string, string> references)
    {
        var normalized = references.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(p => p.Key.ToUpperInvariant(), p => p.Value.ToUpperInvariant(), StringComparer.Ordinal);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(ForensicReferenceList.Export(normalized))));
    }

    // Compare supplied labels and hashes only. No filesystem paths are resolved.
    public static IReadOnlyList<ReferenceDifference> Compare(
        IReadOnlyDictionary<string, string> previous, IReadOnlyDictionary<string, string> current)
    {
        // Reuse the reference-list validation for callers that did not import JSON.
        ForensicReferenceList.Export(previous);
        ForensicReferenceList.Export(current);
        var oldMap = previous.ToDictionary(p => p.Key, p => p.Value.ToUpperInvariant(), StringComparer.OrdinalIgnoreCase);
        var newMap = current.ToDictionary(p => p.Key, p => p.Value.ToUpperInvariant(), StringComparer.OrdinalIgnoreCase);
        return oldMap.Keys.Union(newMap.Keys, StringComparer.OrdinalIgnoreCase)
            .OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
            .Select(name =>
            {
                var hadOld = oldMap.TryGetValue(name, out var oldHash);
                var hasNew = newMap.TryGetValue(name, out var newHash);
                var status = !hadOld ? "added" : !hasNew ? "removed" : oldHash == newHash ? "unchanged" : "changed";
                return new ReferenceDifference(name, status, oldHash, newHash);
            }).ToArray();
    }
}
