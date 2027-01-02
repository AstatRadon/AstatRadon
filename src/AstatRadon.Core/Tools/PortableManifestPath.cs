namespace AstatRadon.Core.Tools;

/// <summary>Resolves relative portable manifest entries within the selected component directory.</summary>
public static class PortableManifestPath
{
    public static string Resolve(string componentRoot, string relative)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(componentRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(relative);
        if (relative.Contains(':') || relative.StartsWith('/') || relative.StartsWith('\\') ||
            relative.Split('/', '\\').Any(segment => segment is "" or "." or ".." || segment.Any(char.IsControl)))
            throw new InvalidDataException("Недопустимый путь в манифесте.");
        var root = Path.GetFullPath(componentRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(root, relative.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar)));
        if (!path.StartsWith(root, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            throw new InvalidDataException("Путь манифеста выходит за пределы компонента.");
        return path;
    }
}
