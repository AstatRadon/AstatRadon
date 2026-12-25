namespace AstatRadon.Core.Tools;

public sealed record ShadowDifference(IReadOnlyList<string> Added, IReadOnlyList<string> Removed, bool HashEqual);
public static class ShadowSnapshotComparison
{
    public static string ExportJson(string domain, string type, string beforeHash, string afterHash,
        DateTimeOffset beforeTime, DateTimeOffset afterTime, ShadowDifference difference)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.shadow.comparison.v1",
            domain, type, before = new { observedAtUtc = beforeTime.ToUniversalTime(), contentHash = beforeHash },
            after = new { observedAtUtc = afterTime.ToUniversalTime(), contentHash = afterHash },
            difference
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    public static ShadowDifference Compare(string firstDomain, string firstType, string firstHash, IEnumerable<string> first,
        string secondDomain, string secondType, string secondHash, IEnumerable<string> second)
    {
        if (!string.Equals(firstDomain, secondDomain, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(firstType, secondType, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Снимки должны относиться к одному домену и типу.");
        var before = first.ToHashSet(StringComparer.Ordinal);
        var after = second.ToHashSet(StringComparer.Ordinal);
        return new(after.Except(before).Order(StringComparer.Ordinal).ToArray(),
            before.Except(after).Order(StringComparer.Ordinal).ToArray(),
            string.Equals(firstHash, secondHash, StringComparison.OrdinalIgnoreCase));
    }
}
