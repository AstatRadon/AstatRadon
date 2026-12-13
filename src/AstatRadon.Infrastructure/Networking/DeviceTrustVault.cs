using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>Current-user DPAPI storage for the non-exported-to-server device credential.</summary>
[SupportedOSPlatform("windows")]
public sealed class DeviceTrustVault
{
    private readonly string root;
    private readonly string credentialPath;
    private readonly string installIdPath;
    private const string TpmKeyPrefix = "AstatRadon-Tpm-";
    private const int MaximumCredentialFileBytes = 1024 * 1024;
    private const int MaximumInstallIdFileBytes = 64;

    public DeviceTrustVault(string? storageDirectory = null)
    {
        root = Path.GetFullPath(storageDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon"));
        credentialPath = Path.Combine(root, "device-trust.dat");
        installIdPath = Path.Combine(root, "install-id.txt");
    }

    public async Task<string> GetInstallIdAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(root);
        if (File.Exists(installIdPath))
        {
            try
            {
                byte[] contents = await BoundedFileReader.ReadAllBytesAsync(installIdPath, MaximumInstallIdFileBytes, cancellationToken);
                try
                {
                    if (Guid.TryParseExact(Encoding.UTF8.GetString(contents), "N", out var existing))
                        return existing.ToString("N");
                }
                finally { CryptographicOperations.ZeroMemory(contents); }
            }
            catch (InvalidDataException) { }
        }
        var installId = Guid.NewGuid().ToString("N");
        var temporary = installIdPath + ".tmp";
        await File.WriteAllTextAsync(temporary, installId, cancellationToken);
        File.Move(temporary, installIdPath, overwrite: true);
        return installId;
    }

    public async Task<string?> CreateSidPseudonymAsync(CancellationToken cancellationToken = default)
    {
        var sid = WindowsIdentity.GetCurrent().User?.Value;
        if (string.IsNullOrWhiteSpace(sid)) return null;
        var installId = await GetInstallIdAsync(cancellationToken);
        byte[] key = Convert.FromHexString(installId);
        byte[] data = Encoding.UTF8.GetBytes(sid);
        try { return Base64Url(HMACSHA256.HashData(key, data)); }
        finally { CryptographicOperations.ZeroMemory(key); CryptographicOperations.ZeroMemory(data); }
    }

    public ECDsa CreateKeyPair()
    {
        var keyName = TpmKeyPrefix + Guid.NewGuid().ToString("N");
        CngKey? generatedKey = null;
        try
        {
            var parameters = new CngKeyCreationParameters
            {
                Provider = CngProvider.MicrosoftPlatformCryptoProvider,
                KeyUsage = CngKeyUsages.Signing,
                ExportPolicy = CngExportPolicies.None
            };
            generatedKey = CngKey.Create(CngAlgorithm.ECDsaP256, keyName, parameters);
            var keyPair = new ECDsaCng(generatedKey);
            generatedKey = null;
            return keyPair;
        }
        catch (Exception ex) when (ex is CryptographicException or PlatformNotSupportedException or NotSupportedException or ArgumentException)
        {
            if (generatedKey is not null)
            {
                try { generatedKey.Delete(); } catch (CryptographicException) { }
                generatedKey.Dispose();
            }
            // Some Windows devices have no usable TPM or Platform Crypto Provider.
            // The caller persists this fallback only after CurrentUser DPAPI protection.
            return ECDsa.Create(ECCurve.NamedCurves.nistP256);
        }
    }

    public ECDsa OpenKey(DeviceCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        if (credential.TpmProtected)
        {
            if (string.IsNullOrWhiteSpace(credential.TpmKeyName) || !credential.TpmKeyName.StartsWith(TpmKeyPrefix, StringComparison.Ordinal))
                throw new CryptographicException("Имя TPM-ключа устройства недействительно.");
            return new ECDsaCng(CngKey.Open(credential.TpmKeyName, CngProvider.MicrosoftPlatformCryptoProvider));
        }

        if (string.IsNullOrWhiteSpace(credential.PrivateKeyPkcs8))
            throw new CryptographicException("Закрытый ключ устройства отсутствует.");
        byte[] privateKey = Convert.FromBase64String(credential.PrivateKeyPkcs8);
        try
        {
            var key = ECDsa.Create();
            try
            {
                key.ImportPkcs8PrivateKey(privateKey, out _);
                return key;
            }
            catch
            {
                key.Dispose();
                throw;
            }
        }
        finally { CryptographicOperations.ZeroMemory(privateKey); }
    }

    public void DeleteTemporaryKey(ECDsa key)
    {
        if (key is ECDsaCng cng && IsTpmProvider(cng.Key) && cng.Key.KeyName is { } keyName)
            TryDeleteTpmKey(keyName);
    }

    public bool IsHardwareKey(ECDsa key) => key is ECDsaCng cng && IsTpmProvider(cng.Key);

    public async Task SaveAsync(Guid deviceId, string trustToken, ECDsa privateKey, string? sidPseudonym, bool strictIp, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(trustToken);
        ArgumentNullException.ThrowIfNull(privateKey);
        bool tpmProtected = IsHardwareKey(privateKey);
        byte[] privateKeyBytes = tpmProtected ? [] : privateKey.ExportPkcs8PrivateKey();
        string? tpmKeyName = tpmProtected ? ((ECDsaCng)privateKey).Key.KeyName : null;
        byte[]? plain = null;
        try
        {
            plain = JsonSerializer.SerializeToUtf8Bytes(new DeviceCredential(deviceId, trustToken, Convert.ToBase64String(privateKeyBytes), sidPseudonym, strictIp, tpmKeyName, tpmProtected));
            Directory.CreateDirectory(root);
            var temporary = credentialPath + ".tmp";
            try
            {
                byte[] protectedBytes = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
                try
                {
                    await File.WriteAllBytesAsync(temporary, protectedBytes, cancellationToken);
                    File.Move(temporary, credentialPath, overwrite: true);
                }
                finally { CryptographicOperations.ZeroMemory(protectedBytes); }
            }
            catch
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); } catch (IOException) { }
                throw;
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(privateKeyBytes);
            if (plain is not null) CryptographicOperations.ZeroMemory(plain);
        }
    }

    public async Task<DeviceCredential?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(credentialPath)) return null;
        byte[] protectedBytes;
        try { protectedBytes = await BoundedFileReader.ReadAllBytesAsync(credentialPath, MaximumCredentialFileBytes, cancellationToken); }
        catch (InvalidDataException) { Delete(); return null; }
        byte[] plain;
        try { plain = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser); }
        catch (CryptographicException) { Delete(); return null; }
        finally { CryptographicOperations.ZeroMemory(protectedBytes); }
        try { return JsonSerializer.Deserialize<DeviceCredential>(plain); }
        catch (JsonException) { Delete(); return null; }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }

    public void Delete()
    {
        DeleteStoredTpmKey();
        try { if (File.Exists(credentialPath)) File.Delete(credentialPath); } catch (IOException) { }
        try { if (File.Exists(credentialPath + ".tmp")) File.Delete(credentialPath + ".tmp"); } catch (IOException) { }
    }

    private void DeleteStoredTpmKey()
    {
        if (!File.Exists(credentialPath)) return;
        byte[]? protectedBytes = null;
        byte[]? plain = null;
        try
        {
            protectedBytes = BoundedFileReader.ReadAllBytes(credentialPath, MaximumCredentialFileBytes);
            plain = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser);
            var credential = JsonSerializer.Deserialize<DeviceCredential>(plain);
            if (credential is { TpmProtected: true, TpmKeyName: { } keyName } && keyName.StartsWith(TpmKeyPrefix, StringComparison.Ordinal))
                TryDeleteTpmKey(keyName);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or CryptographicException or JsonException or UnauthorizedAccessException) { }
        finally
        {
            if (protectedBytes is not null) CryptographicOperations.ZeroMemory(protectedBytes);
            if (plain is not null) CryptographicOperations.ZeroMemory(plain);
        }
    }

    private static bool IsTpmProvider(CngKey key) =>
        StringComparer.OrdinalIgnoreCase.Equals(key.Provider?.Provider, CngProvider.MicrosoftPlatformCryptoProvider.Provider) &&
        key.KeyName?.StartsWith(TpmKeyPrefix, StringComparison.Ordinal) == true;

    private static void TryDeleteTpmKey(string keyName)
    {
        try
        {
            if (!keyName.StartsWith(TpmKeyPrefix, StringComparison.Ordinal)) return;
            using var key = CngKey.Open(keyName, CngProvider.MicrosoftPlatformCryptoProvider);
            key.Delete();
        }
        catch (Exception ex) when (ex is CryptographicException or PlatformNotSupportedException or NotSupportedException or UnauthorizedAccessException) { }
    }

    public static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    public sealed record DeviceCredential(Guid DeviceId, string TrustToken, string PrivateKeyPkcs8, string? SidPseudonym, bool StrictIp, string? TpmKeyName = null, bool TpmProtected = false);
}
