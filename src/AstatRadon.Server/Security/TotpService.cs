using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Server.Security;

/// <summary>RFC 6238 TOTP plus authenticated encryption for server-side authenticator secrets.</summary>
public static class TotpService
{
    private const int SecretSize = 20;
    private const int StepSeconds = 30;
    private const int TagSize = 16;

    public static byte[] CreateSecret() => RandomNumberGenerator.GetBytes(SecretSize);

    public static string ToBase32(ReadOnlySpan<byte> input)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var output = new StringBuilder((input.Length * 8 + 4) / 5);
        var buffer = 0;
        var bits = 0;
        foreach (var value in input)
        {
            buffer = (buffer << 8) | value;
            bits += 8;
            while (bits >= 5)
            {
                output.Append(alphabet[(buffer >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }
        if (bits > 0) output.Append(alphabet[(buffer << (5 - bits)) & 31]);
        return output.ToString();
    }

    public static byte[] Protect(ReadOnlySpan<byte> secret, string? configuredKey)
    {
        if (secret.Length != SecretSize) throw new ArgumentException($"TOTP secrets must contain exactly {SecretSize} bytes.", nameof(secret));
        var key = ReadKey(configuredKey);
        var nonce = RandomNumberGenerator.GetBytes(12);
        byte[]? cipher = null;
        byte[]? tag = null;
        try
        {
            cipher = new byte[secret.Length];
            tag = new byte[TagSize];
            using (var aes = new AesGcm(key, TagSize)) aes.Encrypt(nonce, secret, cipher, tag);
            var result = new byte[nonce.Length + tag.Length + cipher.Length];
            nonce.CopyTo(result, 0);
            tag.CopyTo(result, nonce.Length);
            cipher.CopyTo(result, nonce.Length + tag.Length);
            return result;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(nonce);
            if (cipher is not null) CryptographicOperations.ZeroMemory(cipher);
            if (tag is not null) CryptographicOperations.ZeroMemory(tag);
        }
    }

    public static byte[] Unprotect(ReadOnlySpan<byte> protectedSecret, string? configuredKey)
    {
        if (protectedSecret.Length < 12 + TagSize + 1) throw new CryptographicException("Invalid protected TOTP secret.");
        var key = ReadKey(configuredKey);
        var plain = new byte[protectedSecret.Length - 12 - TagSize];
        try
        {
            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(protectedSecret[..12], protectedSecret[(12 + TagSize)..], protectedSecret[12..(12 + TagSize)], plain);
            if (plain.Length != SecretSize) throw new CryptographicException("Invalid TOTP secret size.");
            return plain;
        }
        catch
        {
            CryptographicOperations.ZeroMemory(plain);
            throw;
        }
        finally { CryptographicOperations.ZeroMemory(key); }
    }

    /// <summary>Returns the matched time-step. The caller must persist it atomically to reject replay.</summary>
    public static long? FindMatchingStep(ReadOnlySpan<byte> secret, string? suppliedCode, DateTimeOffset now)
    {
        if (suppliedCode is null || suppliedCode.Length != 6 || suppliedCode.Any(c => c is < '0' or > '9')) return null;
        var current = now.ToUnixTimeSeconds() / StepSeconds;
        var supplied = Encoding.ASCII.GetBytes(suppliedCode);
        try
        {
            for (var offset = -1; offset <= 1; offset++)
            {
                var step = current + offset;
                if (step < 0) continue;
                var expected = Encoding.ASCII.GetBytes(CodeFor(secret, step));
                var matches = CryptographicOperations.FixedTimeEquals(supplied, expected);
                CryptographicOperations.ZeroMemory(expected);
                if (matches) return step;
            }
            return null;
        }
        finally { CryptographicOperations.ZeroMemory(supplied); }
    }

    public static string CodeFor(ReadOnlySpan<byte> secret, long step)
    {
        Span<byte> counter = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, step);
        var key = secret.ToArray();
        var counterBytes = counter.ToArray();
        byte[] hash;
        try { using var hmac = new HMACSHA1(key); hash = hmac.ComputeHash(counterBytes); }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(counterBytes);
        }
        var offset = hash[^1] & 0x0f;
        var binary = ((hash[offset] & 0x7f) << 24) | (hash[offset + 1] << 16) |
                     (hash[offset + 2] << 8) | hash[offset + 3];
        CryptographicOperations.ZeroMemory(hash);
        return (binary % 1_000_000).ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
    }

    public static string CreateRecoveryCode()
    {
        var bytes = RandomNumberGenerator.GetBytes(16);
        try { return Convert.ToHexString(bytes); }
        finally { CryptographicOperations.ZeroMemory(bytes); }
    }

    private static byte[] ReadKey(string? configuredKey)
    {
        if (string.IsNullOrWhiteSpace(configuredKey)) throw new InvalidOperationException("MFA encryption key is not configured.");
        byte[] key;
        try { key = Convert.FromBase64String(configuredKey); }
        catch (FormatException ex) { throw new InvalidOperationException("MFA encryption key must be base64 encoded.", ex); }
        if (key.Length != 32)
        {
            CryptographicOperations.ZeroMemory(key);
            throw new InvalidOperationException("MFA encryption key must contain 32 bytes.");
        }
        return key;
    }
}
