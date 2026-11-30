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
    private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");
    private static readonly string CredentialPath = Path.Combine(Root, "device-trust.dat");
    private static readonly string InstallIdPath = Path.Combine(Root, "install-id.txt");

    public async Task<string> GetInstallIdAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Root);
        if (File.Exists(InstallIdPath) && Guid.TryParseExact(await File.ReadAllTextAsync(InstallIdPath, cancellationToken), "N", out var existing))
            return existing.ToString("N");
        var installId = Guid.NewGuid().ToString("N");
        var temporary = InstallIdPath + ".tmp";
        await File.WriteAllTextAsync(temporary, installId, cancellationToken);
        File.Move(temporary, InstallIdPath, overwrite: true);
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

    public ECDsa CreateKeyPair() => ECDsa.Create(ECCurve.NamedCurves.nistP256);

    public async Task SaveAsync(Guid deviceId, string trustToken, ECDsa privateKey, string? sidPseudonym, bool strictIp, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(trustToken);
        byte[] privateKeyBytes = privateKey.ExportPkcs8PrivateKey();
        byte[] plain = JsonSerializer.SerializeToUtf8Bytes(new DeviceCredential(deviceId, trustToken, Convert.ToBase64String(privateKeyBytes), sidPseudonym, strictIp));
        try
        {
            Directory.CreateDirectory(Root);
            byte[] protectedBytes = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
            try
            {
                var temporary = CredentialPath + ".tmp";
                await File.WriteAllBytesAsync(temporary, protectedBytes, cancellationToken);
                File.Move(temporary, CredentialPath, overwrite: true);
            }
            finally { CryptographicOperations.ZeroMemory(protectedBytes); }
        }
        finally { CryptographicOperations.ZeroMemory(privateKeyBytes); CryptographicOperations.ZeroMemory(plain); }
    }

    public async Task<DeviceCredential?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(CredentialPath)) return null;
        byte[] protectedBytes = await File.ReadAllBytesAsync(CredentialPath, cancellationToken);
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
        try { if (File.Exists(CredentialPath)) File.Delete(CredentialPath); } catch (IOException) { }
        try { if (File.Exists(CredentialPath + ".tmp")) File.Delete(CredentialPath + ".tmp"); } catch (IOException) { }
    }

    public static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    public sealed record DeviceCredential(Guid DeviceId, string TrustToken, string PrivateKeyPkcs8, string? SidPseudonym, bool StrictIp);
}
