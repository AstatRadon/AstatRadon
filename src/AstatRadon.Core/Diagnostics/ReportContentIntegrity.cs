using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Diagnostics;

public static class ReportContentIntegrity
{
    public static async Task<bool> VerifyExportAsync(Stream stream, string? expectedSha256, CancellationToken cancellationToken = default, int maximumBytes = 1_000_000)
    {
        if (stream is null || !stream.CanRead || maximumBytes < 0 || expectedSha256 is null || expectedSha256.Length != 64) return false;
        byte[] expected;
        try { expected = Convert.FromHexString(expectedSha256); }
        catch (FormatException) { return false; }
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[8192];
        long total = 0;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int read = await stream.ReadAsync(buffer.AsMemory(), cancellationToken);
            if (read == 0) break;
            total += read;
            if (total > maximumBytes) return false;
            hash.AppendData(buffer, 0, read);
        }
        return CryptographicOperations.FixedTimeEquals(hash.GetHashAndReset(), expected);
    }

    public static bool Verify(string content, string? expectedSha256)
    {
        // Report comparisons accept at most this many characters. Reject oversized
        // inputs before allocating a UTF-8 copy for hashing.
        if (content is null || content.Length > 250000 || expectedSha256 is null || expectedSha256.Length != 64) return false;
        byte[] expected;
        try { expected = Convert.FromHexString(expectedSha256); }
        catch (FormatException) { return false; }
        byte[] bytes;
        try { bytes = new UTF8Encoding(false, true).GetBytes(content); }
        catch (EncoderFallbackException) { return false; }
        var actual = SHA256.HashData(bytes);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
