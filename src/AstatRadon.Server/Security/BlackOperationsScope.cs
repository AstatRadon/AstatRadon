namespace AstatRadon.Server.Security;

/// <summary>Exact entries only. Scope prose, suffixes and wildcards do not grant access.</summary>
public static class BlackOperationsScope
{
    public static bool Contains(string? scope, string? target, bool caseSensitive = false)
    {
        if (string.IsNullOrWhiteSpace(scope) || string.IsNullOrWhiteSpace(target)) return false;
        return scope.Split([',', ';', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains(target, caseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
    }
}