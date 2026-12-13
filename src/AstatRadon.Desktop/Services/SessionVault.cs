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
	private const int MaximumSessionFileBytes = 1024 * 1024;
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
		byte[] protectedBytes;
		try { protectedBytes = await ReadBoundedAsync(path, MaximumSessionFileBytes); }
		catch (InvalidDataException)
		{
			File.Delete(path);
			return null;
		}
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

	private static async Task<byte[]> ReadBoundedAsync(string filePath, int maximumBytes)
	{
		await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096,
			FileOptions.Asynchronous | FileOptions.SequentialScan);
		using var buffer = new MemoryStream((int)Math.Min(stream.Length, maximumBytes));
		var chunk = new byte[4096];
		while (true)
		{
			int count = await stream.ReadAsync(chunk.AsMemory(0, Math.Min(chunk.Length, maximumBytes + 1 - (int)buffer.Length)));
			if (count == 0) break;
			if (buffer.Length + count > maximumBytes)
				throw new InvalidDataException($"Protected session exceeds the {maximumBytes}-byte limit.");
			buffer.Write(chunk, 0, count);
		}
		return buffer.ToArray();
	}
}
