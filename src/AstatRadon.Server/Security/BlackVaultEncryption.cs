using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Server.Security;

/// <summary>Authenticated encryption primitives for server-side Black Vault payloads.</summary>
public static class BlackVaultEncryption
{
    public const int KeyBytes = 32;
    public const int NonceBytes = 12;
    public const int TagBytes = 16;
    public const int FormatVersion = 1;

    public static bool TryLoadKey(string? configuredKey, out byte[] key)
    {
        key = [];
        if (string.IsNullOrWhiteSpace(configuredKey)) return false;
        try
        {
            var decoded = Convert.FromBase64String(configuredKey);
            if (decoded.Length != KeyBytes) return false;
            key = decoded;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static EncryptedPayload Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> key, Guid materialId)
    {
        ValidateKey(key);
        if (materialId == Guid.Empty) throw new ArgumentException("A material ID is required.", nameof(materialId));
        var nonce = RandomNumberGenerator.GetBytes(NonceBytes);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagBytes];
        using var aes = new AesGcm(key, TagBytes);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, AssociatedData(materialId));
        return new EncryptedPayload(FormatVersion, nonce, ciphertext, tag);
    }

    public static byte[] Decrypt(EncryptedPayload payload, ReadOnlySpan<byte> key, Guid materialId)
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(payload);
        if (materialId == Guid.Empty) throw new ArgumentException("A material ID is required.", nameof(materialId));
        if (payload.Version != FormatVersion || payload.Nonce.Length != NonceBytes || payload.Tag.Length != TagBytes)
            throw new CryptographicException("Unsupported or malformed Black Vault encrypted payload.");
        var plaintext = new byte[payload.Ciphertext.Length];
        using var aes = new AesGcm(key, TagBytes);
        aes.Decrypt(payload.Nonce, payload.Ciphertext, payload.Tag, plaintext, AssociatedData(materialId));
        return plaintext;
    }

    private static byte[] AssociatedData(Guid materialId) => Encoding.UTF8.GetBytes($"ASTAT-BLACK-VAULT\n{FormatVersion}\n{materialId:N}");

    private static void ValidateKey(ReadOnlySpan<byte> key)
    {
        if (key.Length != KeyBytes) throw new CryptographicException("Black Vault requires a distinct 256-bit encryption key.");
    }

    public sealed record EncryptedPayload(int Version, byte[] Nonce, byte[] Ciphertext, byte[] Tag);
}
