using System.Security.Cryptography;
using System.Xml.Linq;

namespace AstatRadon.Core.Tools;

public sealed record CerberusSandboxProfile(string ProfilePath, string StagedSamplePath, long SampleBytes, string SampleSha256);

/// <summary>Prepares a network-disabled Windows Sandbox profile with a read-only sample and bounded guest monitor; never launches either.</summary>
public static class CerberusSandboxProfileBuilder
{
    public const long MaximumSampleBytes = 100L * 1024 * 1024;

    // Bound actual reads, including streams whose length changes after the initial check.
    public static async Task<(long Bytes, byte[] Digest)> CopyAndHashAsync(
        Stream source, Stream? destination = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[81920];
        long count = 0;
        try
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var read = await source.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, MaximumSampleBytes - count + 1)), cancellationToken).ConfigureAwait(false);
                if (read == 0) break;
                if (count + read > MaximumSampleBytes)
                    throw new InvalidDataException("Файл превысил лимит 100 МиБ.");
                hash.AppendData(buffer, 0, read);
                if (destination is not null)
                    await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                count += read;
            }
            return (count, hash.GetHashAndReset());
        }
        finally { CryptographicOperations.ZeroMemory(buffer); }
    }

    public static async Task<CerberusSandboxProfile> PrepareAsync(
        string samplePath,
        string profilePath,
        string stagingRoot,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(samplePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(profilePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(stagingRoot);
        var sourcePath = Path.GetFullPath(samplePath);
        var outputPath = Path.GetFullPath(profilePath);
        var stagingPath = Path.GetFullPath(stagingRoot);
        if (sourcePath.StartsWith(@"\\", StringComparison.Ordinal) || stagingPath.StartsWith(@"\\", StringComparison.Ordinal))
            throw new ArgumentException("CERBERUS допускает только локальные пути, не сетевые папки.");
        if (!string.Equals(Path.GetExtension(outputPath), ".wsb", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Профиль Windows Sandbox должен иметь расширение .wsb.", nameof(profilePath));
        if (string.Equals(sourcePath, outputPath, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Путь профиля не должен совпадать с исходным образцом.", nameof(profilePath));
        var stagingPrefix = stagingPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (outputPath.StartsWith(stagingPrefix, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Профиль нельзя сохранять внутрь staging-папки образца.", nameof(profilePath));

        var sourceInfo = new FileInfo(sourcePath);
        if (!sourceInfo.Exists || (sourceInfo.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("Выберите существующий обычный файл без символической ссылки.");
        if (sourceInfo.Length > MaximumSampleBytes)
            throw new InvalidDataException("Для подготовки профиля поддерживаются образцы до 100 МиБ.");

        await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (source.Length > MaximumSampleBytes) throw new InvalidDataException("Файл превысил лимит 100 МиБ.");
        var (sampleBytes, hashBytes) = await CopyAndHashAsync(source, cancellationToken: cancellationToken).ConfigureAwait(false);
        var digest = Convert.ToHexString(hashBytes);
        if (Directory.Exists(stagingPath) && (File.GetAttributes(stagingPath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Папка CERBERUS staging не должна быть символической ссылкой.");
        Directory.CreateDirectory(stagingPath);
        var sampleDirectory = Path.Combine(stagingPath, digest);
        Directory.CreateDirectory(sampleDirectory);
        if ((File.GetAttributes(sampleDirectory) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Подпапка CERBERUS staging не должна быть символической ссылкой.");
        var stagedSample = Path.Combine(sampleDirectory, "sample.bin");
        var monitorScript = Path.Combine(sampleDirectory, CerberusSandboxMonitorScript.FileName);

        if (File.Exists(stagedSample))
        {
            var stagedInfo = new FileInfo(stagedSample);
            if ((stagedInfo.Attributes & FileAttributes.ReparsePoint) != 0 || stagedInfo.Length != sampleBytes)
                throw new InvalidDataException("CERBERUS обнаружил конфликт staging-копии; исходный образец не запускался.");
            await using var existing = new FileStream(stagedSample, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);
            var (existingBytes, existingHash) = await CopyAndHashAsync(existing, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (existingBytes != sampleBytes || !CryptographicOperations.FixedTimeEquals(hashBytes, existingHash))
                throw new InvalidDataException("SHA-256 staging-копии не совпал; существующая копия сохранена без изменений.");
        }
        else
        {
            source.Position = 0;
            var created = false;
            try
            {
                await using (var destination = new FileStream(stagedSample, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                                 FileOptions.Asynchronous | FileOptions.WriteThrough))
                {
                    created = true;
                    var (copiedBytes, copiedHash) = await CopyAndHashAsync(source, destination, cancellationToken).ConfigureAwait(false);
                    if (copiedBytes != sampleBytes || !CryptographicOperations.FixedTimeEquals(hashBytes, copiedHash))
                        throw new InvalidDataException("Исходный образец изменился во время копирования.");
                }
                await using var verification = new FileStream(stagedSample, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
                    FileOptions.Asynchronous | FileOptions.SequentialScan);
                var (verifiedBytes, stagedHash) = await CopyAndHashAsync(verification, cancellationToken: cancellationToken).ConfigureAwait(false);
                if (verifiedBytes != sampleBytes || !CryptographicOperations.FixedTimeEquals(hashBytes, stagedHash))
                    throw new InvalidDataException("SHA-256 staging-копии не совпал; профиль не создан.");
            }
            catch
            {
                if (created) File.Delete(stagedSample);
                throw;
            }
        }

        var monitorContent = CerberusSandboxMonitorScript.Content;
        var monitorEncoding = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var monitorBytes = monitorEncoding.GetPreamble().Concat(monitorEncoding.GetBytes(monitorContent)).ToArray();
        if (File.Exists(monitorScript))
        {
            var monitorInfo = new FileInfo(monitorScript);
            if ((monitorInfo.Attributes & FileAttributes.ReparsePoint) != 0 || monitorInfo.Length != monitorBytes.Length)
                throw new InvalidDataException("CERBERUS обнаружил конфликт файла мониторинга; staging не изменён.");
            var existingMonitor = await File.ReadAllTextAsync(monitorScript, cancellationToken).ConfigureAwait(false);
            if (!string.Equals(existingMonitor, monitorContent, StringComparison.Ordinal))
                throw new InvalidDataException("Файл мониторинга CERBERUS отличается от встроенной версии; staging не изменён.");
        }
        else
        {
            await using var monitorOutput = new FileStream(monitorScript, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096,
                FileOptions.Asynchronous | FileOptions.WriteThrough);
            await monitorOutput.WriteAsync(monitorBytes, cancellationToken).ConfigureAwait(false);
        }

        cancellationToken.ThrowIfCancellationRequested();
        var profile = new XDocument(new XElement("Configuration",
            new XElement("ProtectedClient", "Enable"),
            new XElement("VGpu", "Disable"),
            new XElement("Networking", "Disable"),
            new XElement("ClipboardRedirection", "Disable"),
            new XElement("PrinterRedirection", "Disable"),
            new XElement("AudioInput", "Disable"),
            new XElement("VideoInput", "Disable"),
            new XElement("LogonCommand", new XElement("Command", "C:\\Windows\\System32\\WindowsPowerShell\\v1.0\\powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File C:\\Samples\\monitor.ps1")),
            new XElement("MappedFolders",
                new XElement("MappedFolder",
                    new XElement("HostFolder", sampleDirectory),
                    new XElement("SandboxFolder", @"C:\Samples"),
                    new XElement("ReadOnly", "true")))));
        var outputDirectory = Path.GetDirectoryName(outputPath) ?? throw new ArgumentException("Укажите папку для профиля.", nameof(profilePath));
        Directory.CreateDirectory(outputDirectory);
        var temporaryProfile = outputPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporaryProfile, profile.ToString(SaveOptions.DisableFormatting), cancellationToken).ConfigureAwait(false);
            File.Move(temporaryProfile, outputPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryProfile)) File.Delete(temporaryProfile);
        }

        return new CerberusSandboxProfile(outputPath, stagedSample, sampleBytes, digest);
    }
}
