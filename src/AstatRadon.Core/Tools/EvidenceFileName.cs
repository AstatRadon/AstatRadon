namespace AstatRadon.Core.Tools;

public static class EvidenceFileName
{
    public static bool IsValid(string? name) =>
        name is { Length: >= 1 and <= 180 } && !string.IsNullOrWhiteSpace(name) &&
        !name.Any(c => char.IsControl(c) || c is '/' or '\\' or ':' or '<' or '>' or '"' or '|' or '?' or '*') &&
        name is not ("." or "..") && !name.EndsWith('.') && !name.EndsWith(' ') &&
        !IsReservedWindowsName(name);

    private static bool IsReservedWindowsName(string name)
    {
        var stem = name.Split('.')[0].TrimEnd(' ').ToUpperInvariant();
        return stem is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" ||
            (stem.Length == 4 && (stem.StartsWith("COM", StringComparison.Ordinal) ||
                stem.StartsWith("LPT", StringComparison.Ordinal)) && "123456789¹²³".Contains(stem[3]));
    }

}
