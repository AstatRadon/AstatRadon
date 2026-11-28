using System;
using System.Buffers;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace AstatRadon.Core.Tools;

public static class StreamHasher
{
	public static async Task<string> ComputeAsync(Stream stream, string algorithm, IProgress<double>? progress = null, CancellationToken ct = default(CancellationToken))
	{
		using IncrementalHash hash = IncrementalHash.CreateHash(algorithm switch
		{
			"sha256" => HashAlgorithmName.SHA256, 
			"sha512" => HashAlgorithmName.SHA512, 
			"sha1" => HashAlgorithmName.SHA1, 
			"md5" => HashAlgorithmName.MD5, 
			_ => throw new ArgumentException("Неподдерживаемый алгоритм."), 
		});
		byte[] buffer = ArrayPool<byte>.Shared.Rent(65536);
		long readTotal = 0L;
		long total = (stream.CanSeek ? (stream.Length - stream.Position) : 0);
		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			while (true)
			{
				ct.ThrowIfCancellationRequested();
				int num = await stream.ReadAsync(buffer.AsMemory(0, 65536), ct).ConfigureAwait(continueOnCapturedContext: false);
				if (num == 0)
				{
					break;
				}
				hash.AppendData(buffer, 0, num);
				readTotal += num;
				if (watch.ElapsedMilliseconds >= 80)
				{
					if (total > 0)
					{
						progress?.Report(100.0 * (double)readTotal / (double)total);
					}
					watch.Restart();
				}
			}
			ct.ThrowIfCancellationRequested();
			progress?.Report(100.0);
			return Convert.ToHexString(hash.GetHashAndReset());
		}
		finally
		{
			CryptographicOperations.ZeroMemory(buffer);
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}
}
