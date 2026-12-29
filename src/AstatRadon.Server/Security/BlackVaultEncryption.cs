using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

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
            if (decoded.Length != KeyBytes)
            {
                CryptographicOperations.ZeroMemory(decoded);
                return false;
            }
            key = decoded;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static EncryptedPayload Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> key, Guid materialId, string purpose = "content")
    {
        ValidateKey(key);
        if (materialId == Guid.Empty) throw new ArgumentException("A material ID is required.", nameof(materialId));
        ValidatePurpose(purpose);
        var nonce = RandomNumberGenerator.GetBytes(NonceBytes);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagBytes];
        using var aes = new AesGcm(key, TagBytes);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, AssociatedData(materialId, purpose));
        return new EncryptedPayload(FormatVersion, purpose, nonce, ciphertext, tag);
    }

    public static byte[] Decrypt(EncryptedPayload payload, ReadOnlySpan<byte> key, Guid materialId, string expectedPurpose = "content")
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(payload);
        if (materialId == Guid.Empty) throw new ArgumentException("A material ID is required.", nameof(materialId));
        ValidatePurpose(expectedPurpose);
        if (payload.Version != FormatVersion || payload.Purpose != expectedPurpose || payload.Nonce is not { Length: NonceBytes } ||
            payload.Tag is not { Length: TagBytes } || payload.Ciphertext is null)
            throw new CryptographicException("Unsupported or malformed Black Vault encrypted payload.");
        var plaintext = new byte[payload.Ciphertext.Length];
        try
        {
            using var aes = new AesGcm(key, TagBytes);
            aes.Decrypt(payload.Nonce, payload.Ciphertext, payload.Tag, plaintext, AssociatedData(materialId, expectedPurpose));
            return plaintext;
        }
        catch
        {
            CryptographicOperations.ZeroMemory(plaintext);
            throw;
        }
    }

    private static byte[] AssociatedData(Guid materialId, string purpose) => Encoding.UTF8.GetBytes($"ASTAT-BLACK-VAULT\n{FormatVersion}\n{materialId:N}\n{purpose}");

    private static void ValidatePurpose(string purpose)
    {
        if (purpose is not ("content" or "filename")) throw new ArgumentException("Unsupported Black Vault payload purpose.", nameof(purpose));
    }

    private static void ValidateKey(ReadOnlySpan<byte> key)
    {
        if (key.Length != KeyBytes) throw new CryptographicException("Black Vault requires a distinct 256-bit encryption key.");
    }

    public sealed record EncryptedPayload(int Version, string Purpose, byte[] Nonce, byte[] Ciphertext, byte[] Tag);
}

/// <summary>Loads an active encryption key and retained historical keys without exposing key material.</summary>
public sealed class BlackVaultKeyRing : IDisposable
{
    private readonly Dictionary<string, byte[]> _keys;
    private bool _disposed;
    public string ActiveKeyId { get; }
    public IReadOnlyList<string> KeyIds => _keys.Keys.Order(StringComparer.Ordinal).ToArray();
    public ReadOnlyMemory<byte> ActiveKey
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _keys[ActiveKeyId];
        }
    }

    private BlackVaultKeyRing(string activeKeyId, Dictionary<string, byte[]> keys)
    {
        ActiveKeyId = activeKeyId;
        _keys = keys;
    }

    public bool TryGetKey(string keyId, out ReadOnlyMemory<byte> key)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_keys.TryGetValue(keyId, out var value))
        {
            key = value;
            return true;
        }
        key = ReadOnlyMemory<byte>.Empty;
        return false;
    }

    public static bool TryLoad(IConfiguration configuration, out BlackVaultKeyRing? ring)
    {
        ring = null;
        var keys = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var configuredKeys = configuration.GetSection("Security:BlackVault:Keys").GetChildren().ToArray();
        if (configuredKeys.Length == 0)
        {
            if (!BlackVaultEncryption.TryLoadKey(configuration["Security:BlackVaultEncryptionKey"], out var legacyKey)) return false;
            keys.Add("legacy-v1", legacyKey);
            ring = new BlackVaultKeyRing("legacy-v1", keys);
            return true;
        }

        foreach (var item in configuredKeys)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(item.Key, @"\A[A-Za-z0-9_-]{1,32}\z", System.Text.RegularExpressions.RegexOptions.CultureInvariant) ||
                !BlackVaultEncryption.TryLoadKey(item.Value, out var key))
            {
                foreach (var loaded in keys.Values) CryptographicOperations.ZeroMemory(loaded);
                return false;
            }
            keys.Add(item.Key, key);
        }

        var activeKeyId = configuration["Security:BlackVault:ActiveKeyId"];
        if (activeKeyId is null || !keys.ContainsKey(activeKeyId))
        {
            foreach (var loaded in keys.Values) CryptographicOperations.ZeroMemory(loaded);
            return false;
        }

        ring = new BlackVaultKeyRing(activeKeyId, keys);
        return true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        foreach (var key in _keys.Values) CryptographicOperations.ZeroMemory(key);
        _keys.Clear();
        _disposed = true;
    }
}
