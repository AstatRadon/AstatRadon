using System.Text;

namespace AstatRadon.Desktop.Services;

public static class BoundedDiagnosticFile
{
    public const int MaximumBytes = 128_000;
    private static readonly object Gate = new();

    public static void Append(string path, string entry, int maximumBytes = MaximumBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumBytes);
        var entryBytes = Encoding.UTF8.GetByteCount(entry);
        if (entryBytes > maximumBytes)
            throw new ArgumentOutOfRangeException(nameof(entry), "Diagnostic entries must fit within the log size limit.");

        lock (Gate)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            var currentBytes = File.Exists(path) ? new FileInfo(path).Length : 0;
            if (currentBytes > maximumBytes - entryBytes)
                File.Move(path, path + ".1", overwrite: true);

            File.AppendAllText(path, entry, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
