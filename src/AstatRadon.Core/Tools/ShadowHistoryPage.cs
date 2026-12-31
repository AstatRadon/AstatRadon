namespace AstatRadon.Core.Tools;

public sealed class ShadowHistoryPage
{
    private readonly HashSet<(string Type, long Id)> seen = [];

    // DNS and CT use separate database sequences, so IDs alone are not unique.
    public bool TryAccept(IEnumerable<(string Type, long Id)> entries)
    {
        var page = entries.ToArray();
        if (page.Length > 100 || page.Any(e => e.Id <= 0 ||
            e.Type is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT") || seen.Contains(e)) ||
            page.Distinct().Count() != page.Length) return false;
        foreach (var entry in page) seen.Add(entry);
        return true;
    }
}
