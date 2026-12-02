using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AstatRadon.Desktop.Services;

public sealed class LinuxToolRunner(ToolPackageStore packages)
{
	private sealed record ProcessResult(int ExitCode, string Output);

	private static readonly TimeSpan RuntimeCheckTimeout = TimeSpan.FromSeconds(8L);

	private static readonly TimeSpan ToolTimeout = TimeSpan.FromSeconds(100L);

	private const int MaxOutputCharacters = 1000000;

	public async Task<LinuxRuntimeInfo> DetectAsync(CancellationToken ct = default(CancellationToken))
	{
		try
		{
			ProcessResult processResult = await CaptureAsync(CreateWslStartInfo(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "--list", "--quiet" })), RuntimeCheckTimeout, ct);
			string[] array = processResult.Output.Replace("\0", "").Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Where((string line) =>
			{
				int length = line.Length;
				return length > 0 && length <= 128 && !line.Contains("Windows Subsystem", StringComparison.OrdinalIgnoreCase);
			})
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToArray();
			if (processResult.ExitCode == 0 && array.Length != 0)
			{
				return new LinuxRuntimeInfo(array, $"WSL готов · дистрибутивов: {array.Length}");
			}
			return new LinuxRuntimeInfo(Array.Empty<string>(), "Дистрибутив Linux не найден. Установите WSL и Ubuntu командой wsl --install -d Ubuntu, затем перезапустите Windows.");
		}
		catch (Win32Exception)
		{
			return new LinuxRuntimeInfo(Array.Empty<string>(), "WSL не найден. Установите WSL и дистрибутив Linux в Windows.");
		}
		catch (OperationCanceledException) when (!ct.IsCancellationRequested)
		{
			return new LinuxRuntimeInfo(Array.Empty<string>(), "Проверка WSL превысила 8 секунд.");
		}
		catch (TimeoutException)
		{
			return new LinuxRuntimeInfo(Array.Empty<string>(), "Проверка WSL превысила 8 секунд.");
		}
		catch (Exception ex4) when ((ex4 is InvalidOperationException || ex4 is IOException) ? true : false)
		{
			return new LinuxRuntimeInfo(Array.Empty<string>(), "Не удалось проверить WSL: " + ex4.Message);
		}
	}

	public async Task<LinuxToolRunResult> RunAsync(ImportedToolPackage package, string distribution, string entryFile, string runtime, CancellationToken ct = default(CancellationToken))
	{
		if ((!(runtime == "python3") && !(runtime == "bash")) || 1 == 0)
		{
			throw new ArgumentException("Разрешены только Python 3 и Bash.");
		}
		string extension = Path.GetExtension(entryFile);
		if ((runtime == "python3" && !extension.Equals(".py", StringComparison.OrdinalIgnoreCase)) || (runtime == "bash" && !extension.Equals(".sh", StringComparison.OrdinalIgnoreCase)))
		{
			throw new ArgumentException("Выбранный файл не соответствует среде запуска.");
		}
		if (!(await DetectAsync(ct)).Distributions.Contains(distribution, StringComparer.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Выбранный дистрибутив WSL недоступен. Обновите список дистрибутивов.");
		}
		if (!(await packages.ListLinuxEntryFilesAsync(package, ct)).Contains(entryFile, StringComparer.Ordinal))
		{
			throw new InvalidOperationException("Файл запуска отсутствует в ZIP или не входит в список разрешённых точек запуска.");
		}
		string? extraction = null;
		try
		{
			extraction = await packages.ExtractTemporaryAsync(package, ct);
			string fullPath = Path.GetFullPath(Path.Combine(extraction, entryFile.Replace('/', Path.DirectorySeparatorChar)));
			string value = Path.GetFullPath(extraction) + Path.DirectorySeparatorChar;
			if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException("Файл запуска выходит за пределы пакета.");
			}
			ProcessResult processResult = await CaptureAsync(CreateWslStartInfo(new _003C_003Ez__ReadOnlyArray<string>(new string[6] { "--distribution", distribution, "--exec", "wslpath", "-a", fullPath })), RuntimeCheckTimeout, ct);
			if (processResult.ExitCode != 0)
			{
				throw new InvalidOperationException("WSL не смог преобразовать путь к файлу. Проверьте, что включено монтирование дисков Windows.");
			}
			string text = processResult.Output.Replace("\0", "").Trim();
			if (!text.StartsWith('/') || text.Contains('\n'))
			{
				throw new InvalidDataException("WSL вернул некорректный путь к файлу.");
			}
			ProcessResult processResult2 = await CaptureAsync(CreateWslStartInfo(new List<string> { "--distribution", distribution, "--exec", "timeout", "--signal=TERM", "--kill-after=3s", "90s", runtime, text }), ToolTimeout, ct);
			string text2 = processResult2.Output;
			if (processResult2.ExitCode == 124 || processResult2.ExitCode == 137)
			{
				text2 += "\n\nПроцесс остановлен по лимиту времени 90 секунд.";
			}
			return new LinuxToolRunResult(processResult2.ExitCode, text2);
		}
		finally
		{
			if (extraction != null)
			{
				ToolPackageStore.TryDeleteDirectory(extraction);
			}
		}
	}

	private static ProcessStartInfo CreateWslStartInfo(IEnumerable<string> arguments)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = "wsl.exe",
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8
		};
		foreach (string argument in arguments)
		{
			processStartInfo.ArgumentList.Add(argument);
		}
		return processStartInfo;
	}

	private static async Task<ProcessResult> CaptureAsync(ProcessStartInfo start, TimeSpan timeout, CancellationToken ct)
	{
		using Process process = new Process
		{
			StartInfo = start
		};
		if (!process.Start())
		{
			throw new InvalidOperationException("Не удалось запустить WSL.");
		}
		using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(ct);
		linked.CancelAfter(timeout);
		Task<string> stdout = ReadLimitedAsync(process.StandardOutput, linked.Token);
		Task<string> stderr = ReadLimitedAsync(process.StandardError, linked.Token);
		try
		{
			await process.WaitForExitAsync(linked.Token);
			string text = await stdout + "\n" + await stderr;
			return new ProcessResult(process.ExitCode, text.Trim());
		}
		catch (OperationCanceledException)
		{
			try
			{
				process.Kill(entireProcessTree: true);
			}
			catch (InvalidOperationException)
			{
			}
			if (ct.IsCancellationRequested)
			{
				throw;
			}
			throw new TimeoutException("WSL-команда превысила допустимое время выполнения.");
		}
	}

	private static async Task<string> ReadLimitedAsync(StreamReader reader, CancellationToken ct)
	{
		char[] buffer = new char[4096];
		StringBuilder output = new StringBuilder();
		bool truncated = false;
		while (true)
		{
			int num = await reader.ReadAsync(buffer.AsMemory(), ct);
			if (num == 0)
			{
				break;
			}
			int num2 = Math.Min(num, Math.Max(0, 1000000 - output.Length));
			if (num2 > 0)
			{
				output.Append(buffer, 0, num2);
			}
			if (num2 < num)
			{
				truncated = true;
			}
		}
		if (truncated)
		{
			output.Append("\n…вывод обрезан после 1 МБ.");
		}
		return output.ToString();
	}
}
