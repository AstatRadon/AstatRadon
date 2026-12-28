using System.Security.Cryptography;

namespace AstatRadon.Core.Tools;

public sealed record ForensicIntegrityResult(long BytesRead, string ExpectedSha256, string ActualSha256, bool Matches);

/// <summary>Compares a local stream with an independently supplied SHA-256 reference.</summary>
public static class ForensicIntegrityComparison
{
    public const long MaximumBytes = 100L * 1024 * 1024;

    public static async Task<ForensicIntegrityResult> CompareAsync(Stream source, string expectedSha256, CancellationToken cancellation = default, IProgress<long>? progress = null, long maximumBytes = MaximumBytes)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (maximumBytes is < 0 or > MaximumBytes) throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        var expected = ValidateReference(expectedSha256);
        var expectedBytes = Convert.FromHexString(expected);
        var buffer = new byte[65536];
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long total = 0;
        long lastReported = 0;
        try
        {
            while (true)
            {
                cancellation.ThrowIfCancellationRequested();
                int read = await source.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, maximumBytes - total + 1)), cancellation);
                if (read == 0) break;
                if (total + read > maximumBytes) throw new InvalidDataException("Файл превысил доступный лимит.");
                hash.AppendData(buffer, 0, read);
                total += read;
                if (progress is not null && total - lastReported >= 1_048_576)
                {
                    progress.Report(total);
                    lastReported = total;
                }
            }
            if (total != lastReported) progress?.Report(total);
            var actual = hash.GetHashAndReset();
            return new(total, expected.ToUpperInvariant(), Convert.ToHexString(actual),
                CryptographicOperations.FixedTimeEquals(expectedBytes, actual));
        }
        finally { CryptographicOperations.ZeroMemory(buffer); }
    }

    internal static string ValidateReference(string expectedSha256)
    {
        var expected = expectedSha256?.Trim() ?? "";
        if (expected.Length != 64 || !expected.All(Uri.IsHexDigit))
            throw new ArgumentException("Укажите SHA-256 из 64 шестнадцатеричных символов.", nameof(expectedSha256));
        return expected;
    }
}