using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using AstatRadon.Core.Models;

namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Packages investigation data and DPAPI-encrypted evidence for same-Windows-user restore.</summary>
public static partial class InvestigationArchiveStore
{
    public sealed record ArchivePreview(int Notes, int Cases, int Evidence, bool HasDatabaseHash);
    private const int MaxDatabaseBytes = 256_000_000;
    private const int MaxEvidenceCount = 5000;
    private const long MaxArchiveBytes = 1_000_000_000;
    private const string DatabaseEntry = "database.sqlite";
    private const string ManifestEntry = "manifest.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private sealed record ArchiveManifest(int Version, List<EvidenceEntry> Evidence, string? DatabaseSha256 = null);
    private sealed record EvidenceEntry(string NoteId, string Sha256, string Entry);

    [GeneratedRegex("(?m)^Локальная копия: (.+)$")]
    private static partial Regex LocalCopyLine();
    [GeneratedRegex("(?m)^SHA-256: ([0-9A-Fa-f]{64})$")]
    private static partial Regex ShaLine();

    public static async Task ExportAsync(LocalStore store, string archivePath, string vaultDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(store);
        var target = Path.GetFullPath(archivePath);
        var vaultRoot = Path.GetFullPath(vaultDirectory) + Path.DirectorySeparatorChar;
        if (target.StartsWith(vaultRoot, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Файл резервной копии нельзя сохранить внутри Evidence Vault.");
        var vaultInfo = new DirectoryInfo(vaultRoot.TrimEnd(Path.DirectorySeparatorChar));
        if (vaultInfo.Exists && (vaultInfo.Attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("Evidence Vault не должен быть ссылкой на другой каталог.");
        var working = Path.Combine(Path.GetTempPath(), "AstatRadon-archive-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(working);
        var databasePath = Path.Combine(working, DatabaseEntry);
        var temporaryArchive = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await store.BackupAsync(databasePath);
            // Derive the manifest from the exact database snapshot included in the archive.
            var snapshotStore = new LocalStore(databasePath, readOnly: true);
            await snapshotStore.CheckIntegrityAsync(cancellationToken);
            var evidenceNotes = (await snapshotStore.SearchNotesAsync()).Where(note => note.Kind == "Evidence").ToArray();
            if (evidenceNotes.Length > MaxEvidenceCount) throw new InvalidDataException("В архиве слишком много файлов Evidence Vault.");
            var evidence = new List<(EvidenceEntry Metadata, string Path)>();
            long totalBytes = new FileInfo(databasePath).Length;
            if (totalBytes > MaxDatabaseBytes) throw new InvalidDataException("База превышает допустимый размер архива.");
            foreach (var note in evidenceNotes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var pathMatch = LocalCopyLine().Match(note.Content);
                var hashMatch = ShaLine().Match(note.Content);
                if (!pathMatch.Success || !hashMatch.Success) throw new InvalidDataException($"У записи Evidence «{note.Title}» отсутствует путь или SHA-256.");
                var source = Path.GetFullPath(pathMatch.Groups[1].Value.Trim());
                if (!source.StartsWith(vaultRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(source) || !EvidenceVaultStore.IsEncryptedCopy(source))
                    throw new InvalidDataException($"Зашифрованный файл Evidence для «{note.Title}» не найден в локальном хранилище.");
                source = EvidenceVaultPaths.ValidateExistingFile(vaultDirectory, source);
                // Verify the exact encrypted bytes that will be written into the archive.
                var staged = Path.Combine(working, Guid.NewGuid().ToString("N") + ".arve");
                var remaining = Math.Min(MaxArchiveBytes - totalBytes, EvidenceVaultStore.MaxEvidenceBytes + 1_000_000);
                if (remaining <= 0) throw new InvalidDataException("Суммарный размер локальных данных превышает лимит архива 1 ГБ.");
                await using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true))
                await using (var output = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, useAsync: true))
                    await CopyBoundedAsync(input, output, remaining, cancellationToken);
                var verified = await EvidenceVaultStore.VerifyEncryptedCopyAsync(staged, hashMatch.Groups[1].Value, cancellationToken);
                if (!verified.Match) throw new InvalidDataException($"SHA-256 Evidence «{note.Title}» не совпадает; архив не создан.");
                totalBytes += new FileInfo(staged).Length;
                var entryName = "evidence/" + Guid.NewGuid().ToString("N") + ".arve";
                evidence.Add((new EvidenceEntry(note.Id, hashMatch.Groups[1].Value.ToUpperInvariant(), entryName), staged));
            }

            await using (var file = new FileStream(temporaryArchive, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 64 * 1024, useAsync: true))
            using (var zip = new ZipArchive(file, ZipArchiveMode.Create, leaveOpen: true))
            {
                await CopyEntryAsync(zip, DatabaseEntry, databasePath, cancellationToken);
                await using var databaseHashStream = new FileStream(databasePath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true);
                var databaseHash = Convert.ToHexString(await SHA256.HashDataAsync(databaseHashStream, cancellationToken));
                var manifest = new ArchiveManifest(2, evidence.Select(item => item.Metadata).ToList(), databaseHash);
                var manifestBytes = JsonSerializer.SerializeToUtf8Bytes(manifest, JsonOptions);
                if (manifestBytes.Length > 2_000_000 || totalBytes + manifestBytes.Length > MaxArchiveBytes)
                    throw new InvalidDataException("Манифест или архив превышает допустимый размер.");
                var manifestFile = zip.CreateEntry(ManifestEntry, CompressionLevel.Optimal);
                await using (var stream = manifestFile.Open()) await stream.WriteAsync(manifestBytes, cancellationToken);
                foreach (var item in evidence) await CopyEntryAsync(zip, item.Metadata.Entry, item.Path, cancellationToken);
            }
            // Check the completed archive with the same size limits used on import.
            using (var completed = new FileStream(temporaryArchive, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (completed.Length > MaxArchiveBytes + 10_000_000) throw new InvalidDataException("ZIP превышает допустимый размер.");
                using var check = new ZipArchive(completed, ZipArchiveMode.Read);
                if (check.Entries.Sum(entry => entry.Length) > MaxArchiveBytes ||
                    check.GetEntry(DatabaseEntry)!.Length > MaxDatabaseBytes ||
                    check.GetEntry(ManifestEntry)!.Length > 2_000_000 ||
                    check.Entries.Any(entry => entry.FullName.StartsWith("evidence/", StringComparison.Ordinal) &&
                        entry.Length > EvidenceVaultStore.MaxEvidenceBytes + 1_000_000))
                    throw new InvalidDataException("Содержимое ZIP превышает допустимый размер.");
            }
            File.Move(temporaryArchive, target, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryArchive)) File.Delete(temporaryArchive);
            if (Directory.Exists(working)) Directory.Delete(working, recursive: true);
        }
    }

    public static Task<int> ImportAsync(LocalStore targetStore, string archivePath, string vaultDirectory, CancellationToken cancellationToken = default) =>
        RestoreAsync(targetStore ?? throw new ArgumentNullException(nameof(targetStore)), archivePath, vaultDirectory, false, cancellationToken);

    /// <summary>Validates the archive and protected evidence without changing the target database or vault.</summary>
    public static Task<int> ValidateAsync(string archivePath, CancellationToken cancellationToken = default) =>
        RestoreAsync(null, archivePath, "", true, cancellationToken);

    public static async Task<ArchivePreview> PreviewAsync(string archivePath, CancellationToken cancellationToken = default)
    {
        ArchivePreview? preview = null;
        await RestoreAsync(null, archivePath, "", true, cancellationToken, value => preview = value);
        return preview ?? throw new InvalidDataException("Сводка архива недоступна.");
    }

    private static async Task<int> RestoreAsync(LocalStore? targetStore, string archivePath, string vaultDirectory, bool validateOnly, CancellationToken cancellationToken, Action<ArchivePreview>? reportPreview = null)
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Восстановление Evidence Vault требует Windows DPAPI.");
        if (new FileInfo(archivePath).Length > MaxArchiveBytes + 10_000_000) throw new InvalidDataException("Размер ZIP-архива превышает допустимый предел.");
        var working = Path.Combine(Path.GetTempPath(), "AstatRadon-restore-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(working);
        var databasePath = Path.Combine(working, DatabaseEntry);
        var vaultRoot = validateOnly ? string.Empty : Path.GetFullPath(vaultDirectory);
        var createdEvidence = new List<string>();
        try
        {
            using var file = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var zip = new ZipArchive(file, ZipArchiveMode.Read);
            if (zip.Entries.Count is < 2 or > MaxEvidenceCount + 2) throw new InvalidDataException("Структура архива не распознана или содержит слишком много файлов.");
            if (zip.Entries.Sum(entry => entry.Length) > MaxArchiveBytes) throw new InvalidDataException("Архив превышает допустимый размер 1 ГБ.");
            var entries = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);
            foreach (var entry in zip.Entries)
            {
                if (!entries.TryAdd(entry.FullName, entry)) throw new InvalidDataException("В архиве есть повторяющиеся имена файлов.");
                if (entry.FullName.Contains("..", StringComparison.Ordinal) || entry.FullName.StartsWith('/') || entry.FullName.Contains('\\')) throw new InvalidDataException("Архив содержит недопустимый путь.");
            }
            if (!entries.TryGetValue(DatabaseEntry, out var databaseEntry) || databaseEntry.Length is <= 0 or > MaxDatabaseBytes || !entries.TryGetValue(ManifestEntry, out var manifestEntry) || manifestEntry.Length > 2_000_000)
                throw new InvalidDataException("В архиве отсутствует база или манифест.");

            await using (var source = databaseEntry.Open())
            await using (var destination = new FileStream(databasePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, useAsync: true))
                await CopyBoundedAsync(source, destination, MaxDatabaseBytes, cancellationToken);

            ArchiveManifest? manifest;
            using (var manifestBuffer = new MemoryStream())
            {
                await using var stream = manifestEntry.Open();
                await CopyBoundedAsync(stream, manifestBuffer, 2_000_000, cancellationToken);
                manifestBuffer.Position = 0;
                manifest = await JsonSerializer.DeserializeAsync<ArchiveManifest>(manifestBuffer, JsonOptions, cancellationToken);
            }
            if (manifest is null || manifest.Version is not (1 or 2) || manifest.Evidence is null || manifest.Evidence.Count > MaxEvidenceCount) throw new InvalidDataException("Версия или содержимое манифеста не поддерживается.");
            if (manifest.Version == 2)
            {
                if (manifest.DatabaseSha256 is not { Length: 64 } expected || !expected.All(Uri.IsHexDigit))
                    throw new InvalidDataException("В манифесте отсутствует корректный SHA-256 базы.");
                await using var databaseHashStream = new FileStream(databasePath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true);
                var actual = await SHA256.HashDataAsync(databaseHashStream, cancellationToken);
                if (!CryptographicOperations.FixedTimeEquals(actual, Convert.FromHexString(expected)))
                    throw new InvalidDataException("SHA-256 базы не совпадает с манифестом.");
            }
            var sourceStore = new LocalStore(databasePath, readOnly: true);
            await sourceStore.CheckIntegrityAsync(cancellationToken);
            var sourceNotes = await sourceStore.SearchNotesAsync();
            var notesById = sourceNotes.ToDictionary(note => note.Id, StringComparer.Ordinal);
            if (manifest.Evidence.Any(item => item is null || string.IsNullOrWhiteSpace(item.NoteId) ||
                    string.IsNullOrWhiteSpace(item.Sha256) || string.IsNullOrWhiteSpace(item.Entry)))
                throw new InvalidDataException("В манифесте отсутствуют обязательные поля Evidence.");
            if (manifest.Evidence.Select(item => item.Entry).Distinct(StringComparer.Ordinal).Count() != manifest.Evidence.Count)
                throw new InvalidDataException("Несколько записей Evidence ссылаются на один файл архива.");
            if (manifest.Evidence.Select(item => item.NoteId).Distinct(StringComparer.Ordinal).Count() != manifest.Evidence.Count) throw new InvalidDataException("Манифест содержит повторяющиеся записи Evidence.");
            if (notesById.Values.Count(note => note.Kind == "Evidence") != manifest.Evidence.Count) throw new InvalidDataException("Манифест не описывает все записи Evidence Vault в базе.");

            var prepared = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var item in manifest.Evidence)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (item.NoteId.Length is < 1 or > 200 || !Regex.IsMatch(item.Sha256, "^[0-9A-Fa-f]{64}$") || !Regex.IsMatch(item.Entry, "^evidence/[0-9a-f]{32}\\.arve$")) throw new InvalidDataException("В манифесте обнаружены недопустимые метаданные Evidence.");
                if (!notesById.TryGetValue(item.NoteId, out var note) || note.Kind != "Evidence" || !entries.TryGetValue(item.Entry, out var evidenceEntry) || evidenceEntry.Length is < 41 or > EvidenceVaultStore.MaxEvidenceBytes + 1_000_000)
                    throw new InvalidDataException("Файл Evidence не соответствует записи манифеста.");
                var noteHash = ShaLine().Match(note.Content);
                if (!noteHash.Success || !CryptographicOperations.FixedTimeEquals(Convert.FromHexString(noteHash.Groups[1].Value), Convert.FromHexString(item.Sha256))) throw new InvalidDataException("SHA-256 в манифесте не совпадает с записью расследования.");
                var staged = Path.Combine(working, Guid.NewGuid().ToString("N") + ".arve");
                await using (var source = evidenceEntry.Open())
                await using (var destination = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, useAsync: true))
                    await CopyBoundedAsync(source, destination, EvidenceVaultStore.MaxEvidenceBytes + 1_000_000, cancellationToken);
                var verified = await EvidenceVaultStore.VerifyEncryptedCopyAsync(staged, item.Sha256, cancellationToken);
                if (!verified.Match) throw new InvalidDataException("Зашифрованное Evidence повреждено или не соответствует SHA-256.");
                prepared.Add(item.NoteId, staged);
            }
            if (entries.Keys.Any(name => name.StartsWith("evidence/", StringComparison.Ordinal) && manifest.Evidence.All(item => item.Entry != name))) throw new InvalidDataException("В архиве есть Evidence-файл без записи манифеста.");
            if (entries.Keys.Any(name => name != DatabaseEntry && name != ManifestEntry && !name.StartsWith("evidence/", StringComparison.Ordinal))) throw new InvalidDataException("Архив содержит неизвестные файлы.");

            cancellationToken.ThrowIfCancellationRequested();
            if (validateOnly)
            {
                reportPreview?.Invoke(new ArchivePreview(
                    sourceNotes.Count(note => note.Kind == "Note"),
                    sourceNotes.Count(note => note.Kind == "Case"),
                    manifest.Evidence.Count,
                    manifest.Version == 2));
                return manifest.Evidence.Count;
            }
            var existing = (await targetStore!.SearchNotesAsync()).Select(note => note.Id).ToHashSet(StringComparer.Ordinal);
            var pathMap = new Dictionary<string, string>(StringComparer.Ordinal);
            Directory.CreateDirectory(vaultRoot);
            if ((File.GetAttributes(vaultRoot) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("Evidence Vault не должен быть ссылкой на другой каталог.");
            foreach (var item in manifest.Evidence)
            {
                if (existing.Contains(item.NoteId)) continue;
                var destination = Path.Combine(vaultRoot, Guid.NewGuid().ToString("N") + ".arve");
                File.Copy(prepared[item.NoteId], destination, overwrite: false);
                createdEvidence.Add(destination);
                pathMap.Add(item.NoteId, destination);
            }
            int imported = await targetStore!.ImportBackupAsync(databasePath, note =>
            {
                if (!pathMap.TryGetValue(note.Id, out var newPath)) return note;
                var content = LocalCopyLine().Replace(note.Content, "Локальная копия: " + newPath, 1);
                return note with { Content = content };
            });
            return imported;
        }
        catch
        {
            foreach (var evidence in createdEvidence) if (File.Exists(evidence)) File.Delete(evidence);
            throw;
        }
        finally
        {
            if (Directory.Exists(working)) Directory.Delete(working, recursive: true);
        }
    }

    private static async Task CopyEntryAsync(ZipArchive zip, string name, string sourcePath, CancellationToken cancellationToken)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true);
        await using var destination = entry.Open();
        await source.CopyToAsync(destination, 64 * 1024, cancellationToken);
    }

    private static async Task CopyBoundedAsync(Stream source, Stream destination, long limit, CancellationToken cancellationToken)
    {
        var buffer = new byte[64 * 1024];
        long total = 0;
        while (true)
        {
            var read = await source.ReadAsync(buffer.AsMemory(), cancellationToken);
            if (read == 0) break;
            total += read;
            if (total > limit) throw new InvalidDataException("Файл в архиве превышает допустимый размер.");
            await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }
    }
}
