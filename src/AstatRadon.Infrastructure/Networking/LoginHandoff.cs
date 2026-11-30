using System.Security.Cryptography;
using System.Text.Json;
using AstatRadon.Core.Models;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>Short lived, one-use DPAPI handoff from the Windows Gateway to Desktop.</summary>
public static class LoginHandoff
{
    private static readonly string PathName = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AstatRadon", "login-handoff.dat");
    private static readonly string ClaimPath = PathName + ".claim";
    private static readonly TimeSpan MaximumAge = TimeSpan.FromMinutes(2);

    public static async Task WriteAsync(SessionResponse session, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        Directory.CreateDirectory(Path.GetDirectoryName(PathName)!);
        byte[] plain = JsonSerializer.SerializeToUtf8Bytes(new Payload(DateTimeOffset.UtcNow, session));
        try
        {
            byte[] protectedData = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
            try
            {
                string temporary = PathName + ".tmp";
                await File.WriteAllBytesAsync(temporary, protectedData, cancellationToken);
                File.Move(temporary, PathName, overwrite: true);
            }
            finally { CryptographicOperations.ZeroMemory(protectedData); }
        }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }

    /// <summary>Deletes the handoff before decrypting, so a crash cannot turn it into session persistence.</summary>
    public static async Task<SessionResponse?> TakeAsync(CancellationToken cancellationToken = default)
    {
        byte[]? protectedData = null;
        bool ownsClaim = false;
        try
        {
            if (!File.Exists(PathName)) return null;
            // Rename is atomic on the same volume; only one Desktop process can claim this handoff.
            try { File.Move(PathName, ClaimPath, overwrite: false); ownsClaim = true; }
            catch (IOException) { return null; }
            protectedData = await File.ReadAllBytesAsync(ClaimPath, cancellationToken);
            try { File.Delete(ClaimPath); } catch (IOException) { }
            byte[] plain = ProtectedData.Unprotect(protectedData, null, DataProtectionScope.CurrentUser);
            try
            {
                var payload = JsonSerializer.Deserialize<Payload>(plain);
                if (payload is null || payload.Session is null || payload.CreatedAt > DateTimeOffset.UtcNow.AddSeconds(10) ||
                    DateTimeOffset.UtcNow - payload.CreatedAt > MaximumAge ||
                    payload.Session.ExpiresAt <= DateTimeOffset.UtcNow)
                    return null;
                return payload.Session;
            }
            finally { CryptographicOperations.ZeroMemory(plain); }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException or JsonException)
        {
            if (ownsClaim)
            {
                try { File.Delete(ClaimPath); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
            return null;
        }
        finally
        {
            if (protectedData is not null) CryptographicOperations.ZeroMemory(protectedData);
            if (ownsClaim)
                try { File.Delete(ClaimPath); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    public static void Clear()
    {
        foreach (string path in new[] { PathName, PathName + ".tmp", ClaimPath })
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    public static void ClearPending()
    {
        foreach (string path in new[] { PathName, PathName + ".tmp" })
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    public static void ClearForNewLauncherStart()
    {
        ClearPending();
        try
        {
            if (File.Exists(ClaimPath) && DateTime.UtcNow - File.GetLastWriteTimeUtc(ClaimPath) > MaximumAge)
                File.Delete(ClaimPath);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private sealed record Payload(DateTimeOffset CreatedAt, SessionResponse Session);
}
