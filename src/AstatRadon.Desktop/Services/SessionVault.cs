using System.IO;
using System.Security.Cryptography;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Threading.Tasks;
using AstatRadon.Core.Models;

namespace AstatRadon.Desktop.Services;

[SupportedOSPlatform("windows")]
public sealed class SessionVault
{
	private readonly string path;
	private readonly string temporaryPath;

	public SessionVault() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon"))
	{
	}

	public SessionVault(string dataDirectory)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
		path = Path.Combine(Path.GetFullPath(dataDirectory), "session.dat");
		temporaryPath = path + ".tmp";
	}

	public async Task SaveAsync(SessionResponse? session)
	{
		if (session is null)
		{
			File.Delete(path);
			File.Delete(temporaryPath);
			return;
		}
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(session);
		byte[]? protectedBytes = null;
		try
		{
			protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
			await File.WriteAllBytesAsync(temporaryPath, protectedBytes);
			File.Move(temporaryPath, path, overwrite: true);
		}
		catch
		{
			try { File.Delete(temporaryPath); } catch (IOException) { } catch (UnauthorizedAccessException) { }
			throw;
		}
		finally
		{
			CryptographicOperations.ZeroMemory(bytes);
			if (protectedBytes is not null) CryptographicOperations.ZeroMemory(protectedBytes);
		}
	}

	public async Task<SessionResponse?> LoadAsync()
	{
		if (!File.Exists(path))
		{
			return null;
		}
		byte[] protectedBytes = await File.ReadAllBytesAsync(path);
		byte[] array;
		try { array = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser); }
		finally { CryptographicOperations.ZeroMemory(protectedBytes); }
		try
		{
			return JsonSerializer.Deserialize<SessionResponse>(array);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
	}
}
