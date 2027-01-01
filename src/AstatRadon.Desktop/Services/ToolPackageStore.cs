using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace AstatRadon.Desktop.Services;

public sealed class ToolPackageStore
{
	private sealed record ArchiveDescription(string Name, int FileCount);

	private const long MaxArchiveBytes = 104857600L;

	private const long MaxExpandedBytes = 524288000L;

	private const int MaxEntries = 10000;

	private const string IndexFile = "packages.json";

	private readonly string folder;

	private readonly string indexPath;

	private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);

	public ToolPackageStore(string dataDirectory)
	{
		folder = Path.Combine(dataDirectory, "ImportedTools");
		indexPath = Path.Combine(folder, "packages.json");
	}

	public async Task<IReadOnlyList<ImportedToolPackage>> LoadAsync(CancellationToken ct = default(CancellationToken))
	{
		await gate.WaitAsync(ct);
		try
		{
			return await ReadIndexAsync(ct);
		}
		finally
		{
			gate.Release();
		}
	}

	public async Task<ImportedToolPackage> ImportFileAsync(string sourcePath, CancellationToken ct = default(CancellationToken))
	{
		if (!string.Equals(Path.GetExtension(sourcePath), ".zip", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Выберите ZIP-архив.");
		}
		string source = Path.GetFullPath(sourcePath);
		ImportedToolPackage result;
		await using (FileStream input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
		{
			string temp = Path.Combine(Path.GetTempPath(), $"astatradon-{Guid.NewGuid():N}.zip");
			try
			{
				await CopyLimitedAsync(input, temp, ct);
				ArchiveDescription description = InspectArchive(temp);
				result = await SaveArchiveAsync(temp, description, Path.GetFileName(source), ct);
			}
			finally
			{
				TryDelete(temp);
			}
		}
		return result;
	}

	public async Task<ImportedToolPackage> ImportUrlAsync(string address, CancellationToken ct = default(CancellationToken))
	{
		if (!Uri.TryCreate(address.Trim(), UriKind.Absolute, out Uri? uri) || uri is null || !IsSafeToolArchiveUri(uri, requireZipPath: true))
		{
			throw new ArgumentException("Укажите прямую HTTPS-ссылку на ZIP-архив.");
		}
		string temp = Path.Combine(Path.GetTempPath(), $"astatradon-{Guid.NewGuid():N}.zip");
		try
		{
			await DownloadAsync(uri, temp, ct);
			ArchiveDescription description = InspectArchive(temp);
			string host = uri.Host;
			return await SaveArchiveAsync(temp, description, host, ct);
		}
		finally
		{
			TryDelete(temp);
		}
	}

	internal static bool IsSafeToolArchiveUri(Uri uri, bool requireZipPath)
	{
		ArgumentNullException.ThrowIfNull(uri);
		return uri.IsAbsoluteUri && uri.Scheme == Uri.UriSchemeHttps && uri.Port == 443 &&
			string.IsNullOrEmpty(uri.UserInfo) &&
			(!requireZipPath || uri.AbsolutePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
	}

	public async Task RemoveAsync(ImportedToolPackage package, CancellationToken ct = default(CancellationToken))
	{
		await gate.WaitAsync(ct);
		try
		{
			List<ImportedToolPackage> source = await ReadIndexAsync(ct);
			ImportedToolPackage? match = source.FirstOrDefault((ImportedToolPackage item) => item.Id == package.Id);
			if (match is not null)
			{
				TryDelete(GetArchivePath(match.Id));
				ImportedToolPackage[] items = source.Where((ImportedToolPackage item) => item.Id != match.Id).ToArray();
				await WriteIndexAsync(items, ct);
			}
		}
		finally
		{
			gate.Release();
		}
	}

	public Task<IReadOnlyList<string>> ListLinuxEntryFilesAsync(ImportedToolPackage package, CancellationToken ct = default(CancellationToken))
	{
		ct.ThrowIfCancellationRequested();
		string archivePath = GetArchivePath(package.Id);
		using var archiveGuard = File.Open(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		VerifyArchiveHash(archiveGuard, package.ArchiveSha256);
		InspectArchive(archivePath);
		using ZipArchive zipArchive = ZipFile.OpenRead(archivePath);
		return Task.FromResult((IReadOnlyList<string>)(from entry in zipArchive.Entries
			select SafeEntryName(entry) into name
			where !name.EndsWith('/') && (Path.GetExtension(name).Equals(".py", StringComparison.OrdinalIgnoreCase) || Path.GetExtension(name).Equals(".sh", StringComparison.OrdinalIgnoreCase))
			select name).Take(250).ToArray());
	}

	public async Task<string> ExtractTemporaryAsync(ImportedToolPackage package, CancellationToken ct = default(CancellationToken))
	{
		string archivePath = GetArchivePath(package.Id);
		using var archiveGuard = File.Open(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		VerifyArchiveHash(archiveGuard, package.ArchiveSha256);
		InspectArchive(archivePath);
		string target = Path.Combine(Path.GetTempPath(), "AstatRadon-Linux", Guid.NewGuid().ToString("N"));
		string targetRoot = Path.GetFullPath(target) + Path.DirectorySeparatorChar;
		Directory.CreateDirectory(targetRoot);
		try
		{
			using ZipArchive archive = ZipFile.OpenRead(archivePath);
			HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			long total = 0L;
			foreach (ZipArchiveEntry entry in archive.Entries)
			{
				ct.ThrowIfCancellationRequested();
				string text = SafeEntryName(entry);
				if (!names.Add(text))
				{
					throw new InvalidDataException("ZIP содержит повторяющиеся пути.");
				}
				string fullPath = Path.GetFullPath(Path.Combine(targetRoot, text.Replace('/', Path.DirectorySeparatorChar)));
				if (!fullPath.StartsWith(targetRoot, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("Путь файла выходит за пределы каталога пакета.");
				}
				if (text.EndsWith('/'))
				{
					Directory.CreateDirectory(fullPath);
					continue;
				}
				string parentPath = Path.GetDirectoryName(fullPath) ?? throw new InvalidDataException("Не удалось определить каталог файла пакета.");
				Directory.CreateDirectory(parentPath);
				await using Stream input = entry.Open();
				await using FileStream output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
				byte[] buffer = new byte[81920];
				long written = 0L;
				while (true)
				{
					int num = await input.ReadAsync(buffer, ct);
					if (num == 0)
					{
						break;
					}
					written += num;
					total += num;
					if (written > entry.Length || total > 524288000)
					{
						throw new InvalidDataException("Содержимое ZIP превышает заявленный или допустимый размер.");
					}
					await output.WriteAsync(buffer.AsMemory(0, num), ct);
				}
				if (written != entry.Length)
				{
					throw new InvalidDataException("Файл внутри ZIP повреждён.");
				}
			}
			return Path.GetFullPath(target);
		}
		catch
		{
			TryDeleteDirectory(target);
			throw;
		}
	}

	private async Task<ImportedToolPackage> SaveArchiveAsync(string temp, ArchiveDescription description, string source, CancellationToken ct)
	{
		await gate.WaitAsync(ct);
		try
		{
			Directory.CreateDirectory(folder);
			List<ImportedToolPackage> source2 = await ReadIndexAsync(ct);
			string text = Guid.NewGuid().ToString("N");
			string fileName = text + ".zip";
			File.Copy(temp, GetArchivePath(text), overwrite: false);
			ImportedToolPackage item = new ImportedToolPackage(text, description.Name, source, fileName, description.FileCount, DateTimeOffset.UtcNow)
			{
				ArchiveSha256 = HashArchive(GetArchivePath(text))
			};
			await WriteIndexAsync((from p in source2.Append(item)
				orderby p.AddedAt descending
				select p).ToArray(), ct);
			return item;
		}
		finally
		{
			gate.Release();
		}
	}

	private static string HashArchive(string path)
	{
		using var stream = File.OpenRead(path);
		if (stream.Length > MaxArchiveBytes) throw new InvalidDataException("ZIP превышает лимит размера.");
		return Convert.ToHexString(SHA256.HashData(stream));
	}

	private static void VerifyArchiveHash(Stream stream, string? expected)
	{
		if (expected is null || expected.Length != 64 || !expected.All(Uri.IsHexDigit))
			throw new InvalidDataException("У пакета нет сохранённого SHA-256. Импортируйте исходный ZIP заново.");
		if (stream.Length > MaxArchiveBytes ||
			!string.Equals(Convert.ToHexString(SHA256.HashData(stream)), expected, StringComparison.OrdinalIgnoreCase))
			throw new InvalidDataException("ZIP изменился после импорта. Использование остановлено.");
	}

	private string GetArchivePath(string id)
	{
		if (id.Length != 32 || id.Any((char c) => !Uri.IsHexDigit(c)))
		{
			throw new InvalidDataException("Некорректный идентификатор пакета.");
		}
		return Path.Combine(folder, id + ".zip");
	}

	private async Task<List<ImportedToolPackage>> ReadIndexAsync(CancellationToken ct)
	{
		if (!File.Exists(indexPath))
		{
			return new List<ImportedToolPackage>();
		}
		List<ImportedToolPackage> result;
		await using (FileStream stream = new FileStream(indexPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
		{
			List<ImportedToolPackage> source = (await JsonSerializer.DeserializeAsync<List<ImportedToolPackage>>((Stream)stream, (JsonSerializerOptions?)null, ct)) ?? new List<ImportedToolPackage>();
			result = source.Where((ImportedToolPackage item) => item.Id.Length == 32 && item.Id.All(Uri.IsHexDigit) && File.Exists(GetArchivePath(item.Id))).Take(500).ToList();
		}
		return result;
	}

	private async Task WriteIndexAsync(IReadOnlyList<ImportedToolPackage> items, CancellationToken ct)
	{
		Directory.CreateDirectory(folder);
		string temp = indexPath + ".tmp";
		await using (FileStream stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 81920, FileOptions.WriteThrough | FileOptions.Asynchronous))
		{
			await JsonSerializer.SerializeAsync((Stream)stream, items, (JsonSerializerOptions?)null, ct);
		}
		File.Move(temp, indexPath, overwrite: true);
	}

	private static async Task DownloadAsync(Uri uri, string destination, CancellationToken ct)
	{
		using SocketsHttpHandler handler = new SocketsHttpHandler
		{
			AllowAutoRedirect = false,
			UseCookies = false,
			UseProxy = false,
			ConnectCallback = ConnectPublicHostAsync
		};
		using HttpClient client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30L) };
		for (int redirects = 0; redirects <= 3; redirects++)
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
			using HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
			int statusCode = (int)response.StatusCode;
			if (statusCode >= 300 && statusCode < 400)
			{
				if (redirects == 3 || response.Headers.Location is not { } location)
				{
					throw new InvalidDataException("Слишком много перенаправлений при загрузке архива.");
				}
				Uri uri2 = location.IsAbsoluteUri ? location : new Uri(uri, location);
				if (!IsSafeToolArchiveUri(uri2, requireZipPath: false))
				{
					throw new InvalidDataException("Перенаправление должно вести на HTTPS-порт 443 без учётных данных.");
				}
				uri = uri2;
				continue;
			}
			response.EnsureSuccessStatusCode();
			long? contentLength = response.Content.Headers.ContentLength;
			if (contentLength.HasValue && contentLength.GetValueOrDefault() > 104857600)
			{
				throw new InvalidDataException("ZIP-архив превышает лимит 100 МБ.");
			}
			await using Stream stream = await response.Content.ReadAsStreamAsync(ct);
			await CopyLimitedAsync(stream, destination, ct);
			return;
		}
		throw new InvalidDataException("Не удалось загрузить ZIP-архив.");
	}

	private static async ValueTask<Stream> ConnectPublicHostAsync(SocketsHttpConnectionContext context, CancellationToken ct)
	{
		string host = context.DnsEndPoint.Host;
		if (string.IsNullOrWhiteSpace(host))
		{
			throw new InvalidDataException("Не удалось определить хост загрузки.");
		}
		IPAddress[] array;
		try
		{
			array = await Dns.GetHostAddressesAsync(host, ct);
		}
		catch (SocketException)
		{
			throw new InvalidDataException("Не удалось разрешить имя хоста URL.");
		}
		if (array.Length == 0 || array.Any((IPAddress ip) => !IsPublicAddress(ip)))
		{
			throw new InvalidDataException("URL должен вести на публичный интернет-хост.");
		}
		Exception? lastError = null;
		foreach (IPAddress address in array)
		{
			var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			try
			{
				await socket.ConnectAsync(new IPEndPoint(address, context.DnsEndPoint.Port), ct);
				return new NetworkStream(socket, ownsSocket: true);
			}
			catch (Exception ex) when (ex is SocketException or OperationCanceledException)
			{
				socket.Dispose();
				if (ex is OperationCanceledException)
					throw;
				lastError = ex;
			}
			catch
			{
				socket.Dispose();
				throw;
			}
		}
		throw new HttpRequestException("Не удалось подключиться к публичному хосту загрузки.", lastError);
	}

	internal static bool IsPublicAddress(IPAddress address)
	{
		if (address.IsIPv4MappedToIPv6)
		{
			address = address.MapToIPv4();
		}
		byte[] addressBytes = address.GetAddressBytes();
		if (address.AddressFamily == AddressFamily.InterNetworkV6)
		{
			return IsInPrefix(addressBytes, [0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], 3) &&
				!IsInPrefix(addressBytes, [0x20, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], 23) &&
				!IsInPrefix(addressBytes, [0x20, 0x01, 0x0D, 0xB8, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], 32) &&
				!IsInPrefix(addressBytes, [0x20, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], 16) &&
				!IsInPrefix(addressBytes, [0x3F, 0xFF, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], 20);
		}
		if (address.AddressFamily != AddressFamily.InterNetwork)
			return false;
		ReadOnlySpan<byte> nonPublic = [
			0, 0, 0, 0, 8, 10, 0, 0, 0, 8, 100, 64, 0, 0, 10, 127, 0, 0, 0, 8,
			169, 254, 0, 0, 16, 172, 16, 0, 0, 12, 192, 0, 0, 0, 24, 192, 0, 2, 0, 24,
			192, 88, 99, 0, 24, 192, 168, 0, 0, 16, 198, 18, 0, 0, 15, 198, 51, 100, 0, 24,
			203, 0, 113, 0, 24, 224, 0, 0, 0, 4, 240, 0, 0, 0, 4
		];
		for (int i = 0; i < nonPublic.Length; i += 5)
		{
			if (IsInPrefix(addressBytes, nonPublic.Slice(i, 4), nonPublic[i + 4]))
				return false;
		}
		return true;
	}

	private static bool IsInPrefix(ReadOnlySpan<byte> address, ReadOnlySpan<byte> network, int prefixLength)
	{
		int fullBytes = prefixLength / 8;
		if (!address[..fullBytes].SequenceEqual(network[..fullBytes]))
			return false;
		int remainingBits = prefixLength % 8;
		if (remainingBits == 0)
			return true;
		int mask = 0xFF << (8 - remainingBits);
		return (address[fullBytes] & mask) == (network[fullBytes] & mask);
	}

	private static async Task CopyLimitedAsync(Stream input, string destination, CancellationToken ct)
	{
		await using FileStream output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
		byte[] buffer = new byte[81920];
		long total = 0L;
		while (true)
		{
			int num = await input.ReadAsync(buffer, ct);
			if (num != 0)
			{
				total += num;
				if (total > 104857600)
				{
					throw new InvalidDataException("ZIP-архив превышает лимит 100 МБ.");
				}
				await output.WriteAsync(buffer.AsMemory(0, num), ct);
				continue;
			}
			break;
		}
	}

	private static ArchiveDescription InspectArchive(string path)
	{
		try
		{
			using ZipArchive zipArchive = ZipFile.OpenRead(path);
			if (zipArchive.Entries.Count == 0 || zipArchive.Entries.Count > 10000)
			{
				throw new InvalidDataException("В архиве пустой каталог или слишком много файлов.");
			}
			long num = 0L;
			string? text = null;
			int num2 = 0;
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string text2 = SafeEntryName(entry);
				string? text3 = text2.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
				if (text == null && text3 != null)
				{
					text = text3;
				}
				if (!text2.EndsWith('/'))
				{
					num2++;
				}
				num = checked(num + entry.Length);
				if (num > 524288000)
				{
					throw new InvalidDataException("Распакованный размер архива превышает лимит 500 МБ.");
				}
				if ((entry.Length > 1000000 && entry.CompressedLength == 0L) || (entry.CompressedLength > 0 && entry.Length / Math.Max(1L, entry.CompressedLength) > 200))
				{
					throw new InvalidDataException("Архив имеет подозрительно высокий коэффициент сжатия.");
				}
			}
			if (num2 == 0 || text == null)
			{
				throw new InvalidDataException("В архиве не найдены файлы.");
			}
			string text4 = Path.GetFileNameWithoutExtension(text).Trim();
			string[] array = new string[3] { "-master", "-main", "-develop" };
			foreach (string text5 in array)
			{
				if (text4.EndsWith(text5, StringComparison.OrdinalIgnoreCase))
				{
					string text6 = text4;
					int length = text5.Length;
					text4 = text6.Substring(0, text6.Length - length);
				}
			}
			int i = text4.Length;
			return new ArchiveDescription((i > 0 && i <= 80) ? text4 : "OSINT-инструмент", num2);
		}
		catch (InvalidDataException)
		{
			throw;
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is ArgumentException || ex2 is NotSupportedException) ? true : false)
		{
			throw new InvalidDataException("Не удалось прочитать ZIP-архив. Проверьте файл и его целостность.", ex2);
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (IOException)
		{
		}
	}

	internal static void TryDeleteDirectory(string path)
	{
		try
		{
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static string SafeEntryName(ZipArchiveEntry entry)
	{
		string text = entry.FullName.Replace('\\', '/');
		if (text.StartsWith('/') || text.Contains(':') || text.Split('/').Any((string part) => (part == ".." || part == ".") ? true : false))
		{
			throw new InvalidDataException("Архив содержит небезопасный путь.");
		}
		if (((entry.ExternalAttributes >> 16) & 0xF000) == 40960)
		{
			throw new InvalidDataException("Символические ссылки внутри архива не поддерживаются.");
		}
		return text;
	}
}
