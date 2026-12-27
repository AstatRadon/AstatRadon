using System.Text;

namespace AstatRadon.Core.Tools;

/// <summary>Drains a process stream while retaining only a bounded prefix.</summary>
public static class BoundedTextCapture
{
    public static async Task<string> ReadAsync(TextReader reader, int maximumCharacters, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(reader);
        cancellation.ThrowIfCancellationRequested();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumCharacters);
        var result = new StringBuilder(Math.Min(maximumCharacters, 4096));
        var buffer = new char[4096];
        bool truncated = false;
        int read;
        while ((read = await reader.ReadAsync(buffer.AsMemory(), cancellation)) != 0)
        {
            cancellation.ThrowIfCancellationRequested();
            int remaining = maximumCharacters - result.Length;
            int keep = Math.Min(remaining, read);
            if (keep > 0) result.Append(buffer, 0, keep);
            if (keep < read) truncated = true;
        }
        if (truncated) result.Append("\n… вывод сокращён");
        return result.ToString();
    }
}
