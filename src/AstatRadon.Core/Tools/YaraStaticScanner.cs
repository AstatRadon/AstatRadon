using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Tools;

public static class YaraStaticScanner
{
    public const string EngineVersion = "4.6.0";
    public const string EngineSha256 = "6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2";
    public const long MaximumSampleBytes = 100L * 1024 * 1024;
    public const long MaximumRuleBytes = 1024 * 1024;
    public static readonly TimeSpan MaximumRunTime = TimeSpan.FromSeconds(20);

    public sealed record ScanResult(bool Matched, string Output, string EngineVersion, long SampleBytes, string SampleSha256, string RulesSha256);

    public static async Task<ScanResult> ScanAsync(string enginePath, string rulePath, string samplePath, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(enginePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(rulePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(samplePath);
        cancellationToken.ThrowIfCancellationRequested();

        if (!File.Exists(enginePath)) throw new FileNotFoundException("Локальный компонент YARA не найден.", enginePath);
        var engine = new FileInfo(enginePath);
        if ((engine.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("Компонент YARA должен быть обычным файлом.");
        // Keep the verified executable locked against replacement until the process exits.
        await using var engineLock = new FileStream(enginePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);
        await VerifyEngineAsync(engineLock, cancellationToken);
        var rules = new FileInfo(rulePath);
        var sample = new FileInfo(samplePath);
        if (!rules.Exists) throw new FileNotFoundException("Файл правил не найден.", rulePath);
        if (!sample.Exists) throw new FileNotFoundException("Выбранный образец не найден.", samplePath);
        if (!string.Equals(rules.Extension, ".yar", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(rules.Extension, ".yara", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Поддерживаются только исходные файлы правил .yar и .yara; скомпилированные правила не принимаются.");
        if ((rules.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("Правила должны быть обычным файлом без перехода по ссылке.");
        if ((sample.Attributes & FileAttributes.Directory) != 0 || (sample.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Можно проверить только один обычный файл без перехода по ссылке.");

        await using var sampleLock = new FileStream(samplePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        await using var rulesLock = new FileStream(rulePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (rulesLock.Length is <= 0 or > MaximumRuleBytes) throw new InvalidDataException("Размер исходного файла правил должен быть от 1 байта до 1 МиБ.");
        if (sampleLock.Length > MaximumSampleBytes) throw new InvalidDataException("Для YARA поддерживаются образцы до 100 МиБ.");
        var sampleBytes = sampleLock.Length;
        var sampleHash = Convert.ToHexString(await SHA256.HashDataAsync(sampleLock, cancellationToken));
        var rulesHash = Convert.ToHexString(await SHA256.HashDataAsync(rulesLock, cancellationToken));
        sampleLock.Position = 0;
        rulesLock.Position = 0;
        string source;
        try
        {
            using var reader = new StreamReader(rulesLock, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false, bufferSize: 4096, leaveOpen: true);
            source = await reader.ReadToEndAsync(cancellationToken);
        }
        catch (DecoderFallbackException ex) { throw new InvalidDataException("Файл правил должен быть исходным текстом UTF-8.", ex); }
        if (source.Contains("include", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Директива include отключена: используйте один самостоятельный файл исходных правил.");
        cancellationToken.ThrowIfCancellationRequested();

        var start = new ProcessStartInfo
        {
            FileName = Path.GetFullPath(enginePath),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(enginePath)) ?? AppContext.BaseDirectory
        };
        start.ArgumentList.Add("--no-follow-symlinks");
        start.ArgumentList.Add("--max-rules=1000");
        start.ArgumentList.Add("--timeout=15");
        start.ArgumentList.Add(Path.GetFullPath(rulePath));
        start.ArgumentList.Add(Path.GetFullPath(samplePath));

        using var process = new Process { StartInfo = start, EnableRaisingEvents = true };
        if (!process.Start()) throw new InvalidOperationException("Не удалось запустить локальный YARA.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(MaximumRunTime);
        var stdoutTask = BoundedTextCapture.ReadAsync(process.StandardOutput, 20_000, timeout.Token);
        var stderrTask = BoundedTextCapture.ReadAsync(process.StandardError, 1_200, timeout.Token);
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            if (cancellationToken.IsCancellationRequested) throw;
            throw new TimeoutException("YARA завершён: превышен лимит 20 секунд.");
        }

        var stdout = await stdoutTask;
        var stderr = await stderrTask;
        string report = stdout.Trim();
        if (process.ExitCode != 0)
            throw new InvalidDataException("YARA не смог обработать исходные правила или образец: " + Limit(stderr.Trim(), 1200));
        bool matched = report.Length > 0;
        if (!matched) report = "Совпадений не найдено.";
        report = report.Replace(Path.GetFullPath(samplePath), sample.Name, StringComparison.OrdinalIgnoreCase);
        report = report.Replace(Path.GetFullPath(rulePath), rules.Name, StringComparison.OrdinalIgnoreCase);
        return new ScanResult(matched, Limit(report, 20_000), EngineVersion, sampleBytes, sampleHash, rulesHash);
    }

    private static string Limit(string text, int maximum) => text.Length <= maximum ? text : text[..maximum] + "\n… вывод сокращён";

    public static async Task VerifyEngineAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken));
        if (!string.Equals(hash, EngineSha256, StringComparison.Ordinal))
            throw new InvalidDataException("Контрольная сумма YARA не совпадает с проверенной версией 4.6.0. Запуск отменён.");
    }
}
