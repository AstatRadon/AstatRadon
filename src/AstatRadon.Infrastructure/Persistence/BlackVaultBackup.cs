using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Password-protected portable backup of a verified Black Vault attachment.</summary>
public static class BlackVaultBackup
{
    private const int Iterations = 600_000;
    private const int MaxPayload = 2_200_000;
    public const int MaximumArchiveBytes = MaxPayload * 2;
    private static readonly byte[] Context = Encoding.UTF8.GetBytes("astatradon-black-vault-backup-v1");
    private sealed record Envelope(int Version, byte[] Salt, byte[] Nonce, byte[] Tag, byte[] Ciphertext);
    public static byte[] Create(Guid operation, Guid material, string fileName, byte[] content, string sha256, string password)
    {
        if (password.Length < 12 || !AstatRadon.Core.Tools.EvidenceFileName.IsValid(fileName) || content.Length is < 1 or > 1_572_864 || operation == Guid.Empty || material == Guid.Empty)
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

    public static async Task<(Guid Operation, Guid Material, string FileName, byte[] Content, string Sha256)> OpenAsync(
        Stream stream, string password, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(password);
        if (password.Length < 12) throw new ArgumentException("Backup password must contain at least 12 characters.", nameof(password));
        cancellation.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        while ((read = await stream.ReadAsync(chunk.AsMemory(), cancellation)) > 0)
        {
            if (buffer.Length + read > MaximumArchiveBytes) throw new InvalidDataException("Backup exceeds size limit.");
            buffer.Write(chunk, 0, read);
        }
        cancellation.ThrowIfCancellationRequested();
        var result = Open(buffer.ToArray(), password);
        if (cancellation.IsCancellationRequested)
        {
            CryptographicOperations.ZeroMemory(result.Content);
            cancellation.ThrowIfCancellationRequested();
        }
        return result;
    }

    public static (Guid Operation, Guid Material, string FileName, byte[] Content, string Sha256) Open(byte[] archive, string password)
    {
        ArgumentNullException.ThrowIfNull(archive);
        ArgumentNullException.ThrowIfNull(password);
        if (password.Length < 12) throw new ArgumentException("Backup password must contain at least 12 characters.", nameof(password));
        if (archive.Length > MaximumArchiveBytes) throw new InvalidDataException("Backup exceeds size limit.");
        using var envelopeDocument = JsonDocument.Parse(archive, new JsonDocumentOptions { MaxDepth = 8 });
        if (envelopeDocument.RootElement.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(envelopeDocument.RootElement))
            throw new InvalidDataException("Duplicate or invalid backup fields.");
        var envelopeFields = envelopeDocument.RootElement.EnumerateObject().Select(field => field.Name).ToHashSet(StringComparer.Ordinal);
        if (!envelopeFields.SetEquals(["Version", "Salt", "Nonce", "Tag", "Ciphertext"]))
            throw new InvalidDataException("Unexpected or missing backup envelope fields.");
        var envelope = envelopeDocument.RootElement.Deserialize<Envelope>() ?? throw new InvalidDataException("Invalid backup.");
        if (envelope.Version != 1 || envelope.Salt is not { Length: 16 } || envelope.Nonce is not { Length: 12 } ||
            envelope.Tag is not { Length: 16 } || envelope.Ciphertext is not { Length: > 0 and <= MaxPayload })
            throw new InvalidDataException("Unsupported backup.");
        var key = Rfc2898DeriveBytes.Pbkdf2(password, envelope.Salt, Iterations, HashAlgorithmName.SHA256, 32);
        var plaintext = new byte[envelope.Ciphertext.Length];
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(envelope.Nonce, envelope.Ciphertext, envelope.Tag, plaintext, Context);
            using var doc = JsonDocument.Parse(plaintext);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root))
                throw new InvalidDataException("Duplicate or invalid backup payload fields.");
            var payloadFields = root.EnumerateObject().Select(field => field.Name).ToHashSet(StringComparer.Ordinal);
            if (!payloadFields.SetEquals(["operation", "material", "fileName", "content", "sha256"]))
                throw new InvalidDataException("Unexpected or missing backup payload fields.");
            foreach (var field in payloadFields)
                if (root.GetProperty(field).ValueKind != JsonValueKind.String)
                    throw new InvalidDataException("Invalid backup payload field type.");
            var hash = root.GetProperty("sha256").GetString() ?? "";
            var operation = root.GetProperty("operation").GetGuid();
            var material = root.GetProperty("material").GetGuid();
            var fileName = root.GetProperty("fileName").GetString();
            if (operation == Guid.Empty || material == Guid.Empty || !AstatRadon.Core.Tools.EvidenceFileName.IsValid(fileName))
                throw new InvalidDataException("Invalid backup identity or filename.");
            var content = root.GetProperty("content").GetBytesFromBase64();
            if (content.Length is < 1 or > 1_572_864 || !string.Equals(Convert.ToHexString(SHA256.HashData(content)), hash, StringComparison.OrdinalIgnoreCase))
            { CryptographicOperations.ZeroMemory(content); throw new CryptographicException("Attachment digest mismatch."); }
            return (operation, material, fileName!, content, hash);
        }
        finally { CryptographicOperations.ZeroMemory(key); CryptographicOperations.ZeroMemory(plaintext); }
    }
}
