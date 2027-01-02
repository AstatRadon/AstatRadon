namespace AstatRadon.Core.Tools;

public sealed record PortableManifestEntry(string Part, string Group, string RelativePath, string Sha256);

public static class PortableManifest
{
    public static IReadOnlyList<PortableManifestEntry> Parse(IEnumerable<string> lines)
    {
        var entries = new List<PortableManifestEntry>();
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in lines)
        {
            var fields = line.Split('\t');
            if (fields.Length != 4 || fields[0] is not ("desktop" or "server") ||
                string.IsNullOrWhiteSpace(fields[1]) || fields[1].Any(char.IsControl) || string.IsNullOrWhiteSpace(fields[2]) ||
                fields[3].Length != 64 || !fields[3].All(Uri.IsHexDigit))
                throw new InvalidDataException("Некорректная запись манифеста поставки.");
            PortableManifestPath.Resolve(Path.GetTempPath(), fields[2]);
            var key = fields[0] + "/" + fields[2].Replace('\\', '/');
            if (!paths.Add(key))
                throw new InvalidDataException("Повторяющийся путь в манифесте поставки.");
            entries.Add(new(fields[0], fields[1], fields[2], fields[3].ToUpperInvariant()));
        }
        if (!entries.Any(entry => entry.Part == "desktop"))
            throw new InvalidDataException("Манифест поставки неполон.");
        return entries;
    }
}