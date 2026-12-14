namespace AstatRadon.Server;

public static class ReleaseDownloadUrlPolicy
{
    public static bool IsSafe(string? value)
    {
        if (string.IsNullOrEmpty(value) || !string.Equals(value, value.Trim(), StringComparison.Ordinal) || value.Any(char.IsControl))
            return false;

        if (!value.StartsWith("/", StringComparison.Ordinal))
            return Uri.TryCreate(value, UriKind.Absolute, out var absolute) &&
                absolute.Scheme == Uri.UriSchemeHttps && !string.IsNullOrEmpty(absolute.Host) && string.IsNullOrEmpty(absolute.UserInfo);

        if (!value.StartsWith("/download/", StringComparison.Ordinal) || value.Contains('\\')) return false;

        var pathEnd = value.IndexOfAny(['?', '#']);
        var path = pathEnd < 0 ? value : value[..pathEnd];
        if (path.Contains('%'))
            return false;

        var segments = path.Split('/');
        return segments.Length >= 3 && segments[0].Length == 0 && segments[1] == "download" &&
            segments.Skip(2).All(segment => segment.Length > 0 && segment is not "." and not ".." && segment.All(IsSafePathCharacter));
    }

    private static bool IsSafePathCharacter(char value) =>
        value is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '-' or '_' or '.';
}
