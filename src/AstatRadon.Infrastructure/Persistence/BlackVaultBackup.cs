using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Password-protected portable backup of a verified Black Vault attachment.</summary>
public static class BlackVaultBackup
{
    private const int Iterations = 600_000;
    private const int MaxPayload = 2_200_000;
    private static readonly byte[] Context = Encoding.UTF8.GetBytes("astatradon-black-vault-backup-v1");
    private sealed record Envelope(int Version, byte[] Salt, byte[] Nonce, byte[] Tag, byte[] Ciphertext);

    public static byte[] Create(Guid operation, Guid material, string fileName, byte[] content, string sha256, string password)
    {
        if (password.Length < 12 || fileName.Length is < 1 or > 1024 || content.Length is < 1 or > 1_572_864 || operation == Guid.Empty || material == Guid.Empty)
            throw new ArgumentException("Invalid backup input.");
        if (!string.Equals(Convert.ToHexString(SHA256.HashData(content)), sha256, StringComparison.OrdinalIgnoreCase))
            throw new CryptographicException("Attachment digest mismatch.");
        var payload = JsonSerializer.SerializeToUtf8Bytes(new { operation, material, fileName, content, sha256 });
        var salt = RandomNumberGenerator.GetBytes(16);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var tag = new byte[16];
        var ciphertext = new byte[payload.Length];
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Encrypt(nonce, payload, ciphertext, tag, Context);
            return JsonSerializer.SerializeToUtf8Bytes(new Envelope(1, salt, nonce, tag, ciphertext));
        }
        finally { CryptographicOperations.ZeroMemory(key); CryptographicOperations.ZeroMemory(payload); }
    }

    public static (Guid Operation, Guid Material, string FileName, byte[] Content, string Sha256) Open(byte[] archive, string password)
    {
        if (archive.Length > MaxPayload * 2) throw new InvalidDataException("Backup exceeds size limit.");
        var envelope = JsonSerializer.Deserialize<Envelope>(archive) ?? throw new InvalidDataException("Invalid backup.");
        if (envelope.Version != 1 || envelope.Salt.Length != 16 || envelope.Nonce.Length != 12 || envelope.Tag.Length != 16 || envelope.Ciphertext.Length > MaxPayload)
            throw new InvalidDataException("Unsupported backup.");
        var key = Rfc2898DeriveBytes.Pbkdf2(password, envelope.Salt, Iterations, HashAlgorithmName.SHA256, 32);
        var plaintext = new byte[envelope.Ciphertext.Length];
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(envelope.Nonce, envelope.Ciphertext, envelope.Tag, plaintext, Context);
            using var doc = JsonDocument.Parse(plaintext);
            var root = doc.RootElement;
            var content = root.GetProperty("content").GetBytesFromBase64();
            var hash = root.GetProperty("sha256").GetString() ?? "";
            if (content.Length is < 1 or > 1_572_864 || !string.Equals(Convert.ToHexString(SHA256.HashData(content)), hash, StringComparison.OrdinalIgnoreCase))
            { CryptographicOperations.ZeroMemory(content); throw new CryptographicException("Attachment digest mismatch."); }
            return (root.GetProperty("operation").GetGuid(), root.GetProperty("material").GetGuid(), root.GetProperty("fileName").GetString() ?? "evidence.bin", content, hash);
        }
        finally { CryptographicOperations.ZeroMemory(key); CryptographicOperations.ZeroMemory(plaintext); }
    }
}
