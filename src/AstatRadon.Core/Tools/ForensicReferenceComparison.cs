namespace AstatRadon.Core.Tools;

public sealed record ReferenceDifference(string FileName, string Status, string? PreviousSha256, string? CurrentSha256);

public static class ForensicReferenceComparison
{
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
