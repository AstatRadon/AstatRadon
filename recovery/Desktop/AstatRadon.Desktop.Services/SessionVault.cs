using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using AstatRadon.Core.Models;

namespace AstatRadon.Desktop.Services;

public sealed class SessionVault
{
	private readonly string path = Path.Combine(App.DataDirectory, "session.dat");

	public async Task SaveAsync(SessionResponse? session)
	{
		if ((object)session == null)
		{
			File.Delete(path);
			return;
		}
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(session);
		try
		{
			byte[] bytes2 = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
			await File.WriteAllBytesAsync(path + ".tmp", bytes2);
			File.Move(path + ".tmp", path, overwrite: true);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(bytes);
		}
	}

	public async Task<SessionResponse?> LoadAsync()
	{
		if (!File.Exists(path))
		{
			return null;
		}
		byte[] array = ProtectedData.Unprotect(await File.ReadAllBytesAsync(path), null, DataProtectionScope.CurrentUser);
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
