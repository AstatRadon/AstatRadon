using System.Text.RegularExpressions;

namespace AstatRadon.Server;

public static class NvdCpeName
{
    private static readonly Regex ComponentPattern = new("^[A-Za-z0-9._!~*?%-]+$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static bool TryNormalize(string? input, out string value)
    {
        value = string.Empty;
        if (input is null || input.Length > 500 || input.Any(char.IsControl)) return false;
        var candidate = input.Trim();
        var components = candidate.Split(':');
        if (components.Length != 13 || !components[0].Equals("cpe", StringComparison.OrdinalIgnoreCase) || components[1] != "2.3") return false;
        if (components[2] is not ("a" or "o" or "h")) return false;
        if (components[3] is "" or "*" or "-" || components[4] is "" or "*" or "-" || components[5] is "" or "*" or "-" || components.Skip(2).Any(x => !ComponentPattern.IsMatch(x))) return false;
        // The lookup is scoped to an exact vendor, product and version. Embedded
        // CPE wildcards and percent escapes can otherwise broaden that scope.
        if (components.Skip(3).Take(3).Any(x => x.IndexOfAny(['*', '?', '%']) >= 0)) return false;
        value = "cpe:2.3:" + string.Join(':', components.Skip(2));
        return true;
    }
}
