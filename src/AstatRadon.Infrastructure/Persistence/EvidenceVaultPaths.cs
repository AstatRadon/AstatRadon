namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Validates existing evidence paths before opening them.</summary>
public static class EvidenceVaultPaths
{
    public static string ValidateExistingFile(string vaultDirectory, string filePath)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(vaultDirectory));
        var file = Path.GetFullPath(filePath);
        var relative = Path.GetRelativePath(root, file);
        if (relative == "." || Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("Путь выходит за пределы Evidence Vault.");
        // Check the vault and every ancestor, including directories above the vault.
        for (string? current = file; current is not null; current = Path.GetDirectoryName(current))
        {
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Ссылки и точки перенаправления в пути Evidence Vault запрещены.");
        }
        if (!File.Exists(file)) throw new FileNotFoundException("Копия доказательства не найдена.", file);
        return file;
    }
}