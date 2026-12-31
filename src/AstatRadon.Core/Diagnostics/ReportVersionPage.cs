namespace AstatRadon.Core.Diagnostics;

public static class ReportVersionPage
{
    public const int PageSize = 20;

    // Versions are allocated consecutively under the operation lock.
    public static bool IsValid(IReadOnlyList<int> versions, int? before = null)
    {
        if (versions.Count > PageSize || before is <= 0) return false;
        if (before is > 1 && versions.Count == 0) return false;
        int? expected = before.HasValue ? before.Value - 1 : null;
        foreach (var version in versions)
        {
            if (version <= 0 || (expected.HasValue && version != expected.Value)) return false;
            expected = version - 1;
        }
        return true;
    }
}
