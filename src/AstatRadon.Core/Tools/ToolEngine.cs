using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace AstatRadon.Core.Tools;

public static partial class ToolEngine
{
	public const int MaxInput = 2000000;

	private static readonly UTF8Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	public static IReadOnlyList<ToolOperation> Operations { get; } = Array.AsReadOnly(new ToolOperation[45]
	{
		new ToolOperation("recon.dns", "Разведка", "DNS: адреса домена"),
		new ToolOperation("recon.ip", "Разведка", "Разбор IP-адреса"),
		new ToolOperation("recon.email", "Разведка", "Проверка формата email"),
		new ToolOperation("recon.phone", "Разведка", "Нормализация телефона"),
		new ToolOperation("recon.username", "Разведка", "Проверка имени пользователя"),
		new ToolOperation("network.interfaces", "Анализ", "Сетевые интерфейсы", RequiresInput: false),
		new ToolOperation("security.http-headers", "Анализ", "HTTP-заголовки безопасности"),
		new ToolOperation("security.tls-certificate", "Анализ", "TLS-сертификат"),
		new ToolOperation("uuid", "Практика", "UUID", RequiresInput: false),
		new ToolOperation("bytes", "Практика", "Случайные байты (длина во вводе)"),
		new ToolOperation("sample.json", "Практика", "Тестовый JSON", RequiresInput: false),
		new ToolOperation("sha256", "Анализ", "SHA-256"),
		new ToolOperation("sha512", "Анализ", "SHA-512"),
		new ToolOperation("sha1", "Анализ", "SHA-1 · устаревший"),
		new ToolOperation("md5", "Анализ", "MD5 · устаревший"),
		new ToolOperation("analyze", "Анализ", "Статистика текста"),
		new ToolOperation("exiftool.import", "Анализ", "Импорт ExifTool JSON", MaximumInputCharacters: 262144),
		new ToolOperation("base64.encode", "Кодинг", "Текст → Base64"),
		new ToolOperation("base64.decode", "Кодинг", "Base64 → Текст"),
		new ToolOperation("hex.encode", "Кодинг", "Текст → Hex"),
		new ToolOperation("hex.decode", "Кодинг", "Hex → Текст"),
		new ToolOperation("url.encode", "Кодинг", "URL Encode"),
		new ToolOperation("url.decode", "Кодинг", "URL Decode"),
		new ToolOperation("html.encode", "Кодинг", "HTML Escape"),
		new ToolOperation("html.decode", "Кодинг", "HTML Unescape"),
		new ToolOperation("json.escape", "Кодинг", "JSON Escape"),
		new ToolOperation("json.unescape", "Кодинг", "JSON Unescape"),
		new ToolOperation("unicode", "Кодинг", "Unicode code points"),
		new ToolOperation("utf8", "Кодинг", "Байты UTF-8"),
		new ToolOperation("binary.decimal", "Кодинг", "Binary → Decimal"),
		new ToolOperation("decimal.binary", "Кодинг", "Decimal → Binary"),
		new ToolOperation("decimal.hex", "Кодинг", "Decimal → Hex"),
		new ToolOperation("code.template", "Кодинг", "Шаблон кода (язык во вводе)"),
		new ToolOperation("csv.json", "Кодинг", "CSV → JSON"),
        new ToolOperation("json.csv", "Кодинг", "JSON → CSV"),
		new ToolOperation("json.pretty", "Кодинг", "JSON Pretty Print"),
		new ToolOperation("json.minify", "Кодинг", "JSON Minify"),
		new ToolOperation("json.validate", "Кодинг", "JSON Validation"),
		new ToolOperation("json.sort", "Кодинг", "Сортировка JSON-ключей"),
		new ToolOperation("xml.pretty", "Кодинг", "XML Pretty Print"),
		new ToolOperation("xml.validate", "Кодинг", "XML Validation"),
		new ToolOperation("trim", "Кодинг", "Удалить лишние пробелы"),
		new ToolOperation("lines", "Кодинг", "Нормализовать переводы строк"),
		new ToolOperation("upper", "Кодинг", "Верхний регистр"),
		new ToolOperation("lower", "Кодинг", "Нижний регистр")
	});

	public static ToolInputValidationResult ValidateInput(string operation, string? input, CancellationToken cancellation = default)
	{
		cancellation.ThrowIfCancellationRequested();
		ToolOperation? definition = Operations.FirstOrDefault(item => item.Id == operation);
		if (definition is null) return ToolInputValidationResult.Invalid("Инструмент отсутствует в общем каталоге.");
		if (input is null) return ToolInputValidationResult.Invalid("Введите данные для выбранного инструмента.");
		if (input.Length > Math.Min(MaxInput, definition.MaximumInputCharacters))
			return ToolInputValidationResult.Invalid($"Ввод превышает лимит {Math.Min(MaxInput, definition.MaximumInputCharacters):N0} символов.");
		if (definition.RequiresInput && string.IsNullOrWhiteSpace(input))
			return ToolInputValidationResult.Invalid("Введите данные для выбранного инструмента.");

		try
		{
			switch (operation)
			{
				case "exiftool.import":
                    try { _ = ExifToolJsonImport.Parse(Encoding.UTF8.GetBytes(input)); }
                    catch (ArgumentException ex) { return ToolInputValidationResult.Invalid(ex.Message); }
                    break;
                case "json.csv":
                    try { _ = CsvTable.FromJson(input, cancellation); }
                    catch (Exception ex) when (ex is FormatException or JsonException) { return ToolInputValidationResult.Invalid(ex.Message); }
                    break;
                case "csv.json":
                    try { _ = CsvTable.ToJson(input, cancellation); }
                    catch (FormatException ex) { return ToolInputValidationResult.Invalid(ex.Message); }
                    break;
                case "bytes":
					if (string.IsNullOrWhiteSpace(input)) break;
					int length = int.Parse(input, NumberStyles.Integer, CultureInfo.InvariantCulture);
					if (length is < 1 or > 65536) return ToolInputValidationResult.Invalid("Укажите длину от 1 до 65 536 байт.");
					break;
				case "base64.decode": _ = Convert.FromBase64String(input); break;
				case "hex.decode": _ = Convert.FromHexString(input); break;
				case "binary.decimal": _ = ParseBinary(input); break;
				case "decimal.binary":
				case "decimal.hex": _ = ParseNumber(input); break;
				case "json.pretty":
				case "json.minify":
				case "json.validate":
				case "json.sort":
					using (JsonDocument.Parse(input)) { }
					break;
				case "json.unescape":
					using (JsonDocument document = JsonDocument.Parse(input))
						if (document.RootElement.ValueKind != JsonValueKind.String)
							return ToolInputValidationResult.Invalid("Ожидается JSON-строка.");
					break;
				case "xml.pretty":
				case "xml.validate": _ = Xml(input); break;
			}
		}
		catch (Exception exception) when (exception is FormatException or OverflowException or System.Text.Json.JsonException or XmlException)
		{
			return ToolInputValidationResult.Invalid(exception switch
			{
				System.Text.Json.JsonException => "Проверьте синтаксис JSON.",
				XmlException => "Проверьте синтаксис XML.",
				_ when operation == "bytes" => "Длина должна быть целым числом от 1 до 65 536.",
				_ when operation == "binary.decimal" => "Введите только двоичные цифры 0 и 1.",
				_ when operation is "decimal.binary" or "decimal.hex" => "Введите целое десятичное число в допустимом диапазоне.",
				_ when operation == "hex.decode" => "Введите корректную Hex-строку чётной длины.",
				_ => "Введите корректную строку Base64."
			});
		}
		cancellation.ThrowIfCancellationRequested();
		return ToolInputValidationResult.Valid;
	}

	public static string Execute(string operation, string input, CancellationToken cancellation = default(CancellationToken))
	{
		ToolInputValidationResult validation = ValidateInput(operation, input, cancellation);
		if (!validation.IsValid)
		{
			if (operation is "json.pretty" or "json.minify" or "json.validate" or "json.sort")
				using (JsonDocument.Parse(input)) { }
			if (operation is "xml.pretty" or "xml.validate")
				_ = Xml(input);
			if (operation == "base64.decode") _ = Convert.FromBase64String(input);
			if (operation == "hex.decode") _ = Convert.FromHexString(input);
			if (operation == "binary.decimal") _ = ParseBinary(input);
			if (operation is "decimal.binary" or "decimal.hex") _ = ParseNumber(input);
			if (operation == "bytes") _ = ParseLength(input);
			throw new ArgumentException(validation.Message, nameof(input));
		}
		cancellation.ThrowIfCancellationRequested();
		byte[] bytes = Utf8.GetBytes(input);
		string? result = operation switch
		{
			"base64.encode" => Convert.ToBase64String(bytes), 
			"base64.decode" => Utf8.GetString(Convert.FromBase64String(input)), 
			"hex.encode" => Convert.ToHexString(bytes), 
			"hex.decode" => Utf8.GetString(Convert.FromHexString(input)), 
			"url.encode" => Uri.EscapeDataString(input), 
			"url.decode" => Uri.UnescapeDataString(input), 
			"html.encode" => WebUtility.HtmlEncode(input), 
			"html.decode" => WebUtility.HtmlDecode(input), 
			"json.escape" => JsonSerializer.Serialize(input), 
			"json.unescape" => JsonSerializer.Deserialize<string>(input) ?? throw new FormatException("Ожидается JSON-строка."), 
			"unicode" => string.Join(" ", from r in input.EnumerateRunes()
				select $"U+{r.Value:X4}"), 
			"utf8" => string.Join(" ", bytes), 
			"binary.decimal" => ParseBinary(input).ToString(CultureInfo.InvariantCulture), 
			"decimal.binary" => ToBinary(ParseNumber(input)), 
			"decimal.hex" => ParseNumber(input).ToString("X", CultureInfo.InvariantCulture), 
			"uuid" => Guid.NewGuid().ToString(), 
			"bytes" => Convert.ToHexString(RandomNumberGenerator.GetBytes(ParseLength(input))), 
			"sample.json" => JsonSerializer.Serialize(new
			{
				id = Guid.NewGuid(),
				name = "Пример",
				enabled = true,
				items = new int[3] { 1, 2, 3 }
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			}), 
			"exiftool.import" => JsonSerializer.Serialize(ExifToolJsonImport.Parse(bytes), new JsonSerializerOptions { WriteIndented = true }),
			"analyze" => Analyze(input, bytes.Length), 
			"network.interfaces" => NetworkInterfaces(), 
			"recon.ip" => AnalyzeIp(input), 
			"recon.email" => AnalyzeEmail(input), 
			"recon.phone" => AnalyzePhone(input), 
			"recon.username" => AnalyzeUsername(input), 
			"code.template" => CodeTemplate(input), 
			"sha256" => Convert.ToHexString(SHA256.HashData(bytes)), 
			"sha512" => Convert.ToHexString(SHA512.HashData(bytes)), 
			"sha1" => Convert.ToHexString(SHA1.HashData(bytes)), 
			"md5" => Convert.ToHexString(MD5.HashData(bytes)), 
			"csv.json" => CsvTable.ToJson(input, cancellation),
            "json.csv" => CsvTable.FromJson(input, cancellation),
			"json.pretty" => Json(input, pretty: true, sorted: false),
			"json.minify" => Json(input, pretty: false, sorted: false), 
			"json.sort" => Json(input, pretty: true, sorted: true), 
			"json.validate" => ValidateJson(input), 
			"xml.pretty" => Xml(input).ToString(), 
			"xml.validate" => ValidateXml(input), 
			"trim" => Spaces().Replace(input, " ").Trim(), 
			"lines" => input.ReplaceLineEndings("\n"), 
			"upper" => input.ToUpperInvariant(), 
			"lower" => input.ToLowerInvariant(), 
			_ => throw new ArgumentException("Неизвестная операция.", "operation"), 
		};
		cancellation.ThrowIfCancellationRequested();
		return result;
	}

	public static ToolExecutionResult ExecuteStructured(string operation, string input, CancellationToken cancellation = default)
	{
		ArgumentNullException.ThrowIfNull(operation);
		ArgumentNullException.ThrowIfNull(input);
		var startedAt = DateTimeOffset.UtcNow;
		var result = Execute(operation, input, cancellation);
		cancellation.ThrowIfCancellationRequested();
		return ToolExecutionResult.FromResult(operation, input.Length, result, startedAt);
	}

	private static int ParseLength(string text)
	{
		if (!int.TryParse(text, out var result) || result < 1 || result > 65536)
		{
			throw new FormatException("Длина: от 1 до 65 536.");
		}
		return result;
	}

	private static BigInteger ParseNumber(string text)
	{
		if (text.Length > 4096 || !BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 0L)
		{
			throw new FormatException("Введите неотрицательное целое число, не более 4096 цифр.");
		}
		return result;
	}

	private static BigInteger ParseBinary(string text)
	{
		int length = text.Length;
		bool flag = ((length > 16384 || length == 0) ? true : false);
		if (flag || text.Any((char c2) =>
		{
			bool flag2 = ((c2 == '0' || c2 == '1') ? true : false);
			return !flag2;
		}))
		{
			throw new FormatException("Ожидаются 0 и 1, до 16 384 разрядов.");
		}
		BigInteger bigInteger = 0;
		foreach (char c in text)
		{
			bigInteger = (bigInteger << 1) + (c - 48);
		}
		return bigInteger;
	}

	private static string ToBinary(BigInteger n)
	{
		if (n == 0L)
		{
			return "0";
		}
		List<char> list = new List<char>();
		while (n > 0L)
		{
			list.Add(n.IsEven ? '0' : '1');
			n >>= 1;
		}
		list.Reverse();
		return new string(list.ToArray());
	}

	private static string Analyze(string text, int byteCount)
	{
		string[] array = (from x in Words().Matches(text)
			select x.Value).ToArray();
		return JsonSerializer.Serialize(new
		{
			codePoints = text.EnumerateRunes().Count(),
			utf16Units = text.Length,
			words = array.Length,
			lines = ((text.Length != 0) ? (text.ReplaceLineEndings("\n").Count((char c) => c == '\n') + 1) : 0),
			utf8Bytes = byteCount,
			characters = (from r in text.EnumerateRunes()
				group r by r.ToString() into g
				orderby g.Count() descending
				select g).ToDictionary((IGrouping<string, Rune> g) => g.Key, (IGrouping<string, Rune> g) => g.Count()),
			wordFrequency = (from g in array.GroupBy((string w) => w, StringComparer.OrdinalIgnoreCase)
				orderby g.Count() descending
				select g).ToDictionary((IGrouping<string, string> g) => g.Key, (IGrouping<string, string> g) => g.Count())
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static string Json(string text, bool pretty, bool sorted)
	{
		JsonDocumentOptions documentOptions = new JsonDocumentOptions
		{
			MaxDepth = 64
		};
		JsonNode? jsonNode = JsonNode.Parse(text, null, documentOptions);
		return (sorted ? Sort(jsonNode) : jsonNode)?.ToJsonString(new JsonSerializerOptions
		{
			WriteIndented = pretty
		}) ?? "null";
	}

	private static JsonNode? Sort(JsonNode? node)
	{
		if (!(node is JsonObject source))
		{
			if (node is JsonArray source2)
			{
				return new JsonArray(source2.Select(Sort).ToArray());
			}
			return node?.DeepClone();
		}
		return new JsonObject(from p in source.OrderBy((KeyValuePair<string, JsonNode?> p) => p.Key, StringComparer.Ordinal)
			select KeyValuePair.Create(p.Key, Sort(p.Value)));
	}

	private static string ValidateJson(string text)
	{
		using (JsonDocument.Parse(text))
		{
			return "JSON корректен.";
		}
	}

	private static XDocument Xml(string text)
	{
		using XmlReader reader = XmlReader.Create(new StringReader(text), new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null,
			MaxCharactersInDocument = 2000000L
		});
		return XDocument.Load(reader);
	}

	private static string ValidateXml(string text)
	{
		Xml(text);
		return "XML корректен.";
	}

	private static string NetworkInterfaces()
	{
		return JsonSerializer.Serialize(NetworkInterface.GetAllNetworkInterfaces().OrderBy((NetworkInterface i) => i.Name, StringComparer.OrdinalIgnoreCase).Select((NetworkInterface i) =>
		{
			IPInterfaceProperties iPProperties = i.GetIPProperties();
			return new
			{
				name = i.Name,
				description = i.Description,
				type = i.NetworkInterfaceType.ToString(),
				status = i.OperationalStatus.ToString(),
				ipv4 = ReadInterfaceProperties(() => iPProperties.GetIPv4Properties() is { } p ? new { index = p.Index, mtu = p.Mtu, forwardingEnabled = (OperatingSystem.IsWindows() || OperatingSystem.IsLinux()) ? (bool?)p.IsForwardingEnabled : null } : null),
				ipv6 = ReadInterfaceProperties(() => iPProperties.GetIPv6Properties() is { } p ? new { index = p.Index, mtu = p.Mtu } : null),
				dnsEnabled = OperatingSystem.IsWindows() || OperatingSystem.IsLinux() ? (bool?)iPProperties.IsDnsEnabled : null,
				speedBitsPerSecond = ((i.Speed >= 0) ? new long?(i.Speed) : ((long?)null)),
				addresses = iPProperties.UnicastAddresses.Select((UnicastIPAddressInformation a) => new
				{
					address = a.Address.ToString(),
					family = a.Address.AddressFamily.ToString(),
					networkPrefix = ReadInterfaceProperties(() => NetworkPrefix.Calculate(a.Address, a.PrefixLength)),
					prefixLength = a.PrefixLength
				}).ToArray(),
				gateways = iPProperties.GatewayAddresses.Select((GatewayIPAddressInformation g) => g.Address.ToString()).ToArray(),
				dnsServers = iPProperties.DnsAddresses.Select((IPAddress a) => a.ToString()).ToArray()
			};
		}), new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static object? ReadInterfaceProperties<T>(Func<T?> read) where T : class
	{
		try { return read(); }
		catch (NetworkInformationException) { return null; }
		catch (NotSupportedException) { return null; }
	}
	private static string AnalyzeIp(string input)
	{
		if (!IPAddress.TryParse(input.Trim(), out IPAddress? address) || address is null)
		{
			throw new FormatException("Введите корректный IPv4 или IPv6 адрес.");
		}
        var result = NetworkAddressClassification.Classify(address);
        return JsonSerializer.Serialize(new
        {
            address = result.Address,
            family = result.Family,
            isLoopback = result.Loopback,
            isPrivateOrUniqueLocal = result.PrivateOrUniqueLocal,
            isLinkLocal = result.LinkLocal,
            isMulticast = result.Multicast,
            notice = "Локальный разбор адреса; геолокация и владелец сети не определяются."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
	private static string AnalyzeEmail(string input)
	{
		string text = input.Trim();
		bool flag = MailAddress.TryCreate(text, out MailAddress? result) && result is not null && result.Address.Equals(text, StringComparison.OrdinalIgnoreCase) && text.Length <= 254;
		string? domain = flag ? result!.Host : null;
		return JsonSerializer.Serialize(new
		{
			input = text,
			formatValid = flag,
			domain,
			notice = "Проверен только синтаксис; существование ящика или его владельца это не подтверждает."
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static string AnalyzePhone(string input)
	{
		string text = input.Trim();
		string text2 = new string(text.Where(char.IsAsciiDigit).ToArray());
		bool flag = text.Any((char c) =>
		{
			bool flag3 = !char.IsAsciiDigit(c);
			if (flag3)
			{
				bool flag4;
				switch (c)
				{
				case ' ':
				case '(':
				case ')':
				case '+':
				case '-':
				case '.':
					flag4 = true;
					break;
				default:
					flag4 = false;
					break;
				}
				flag3 = !flag4;
			}
			return flag3;
		}) || text.Count((char c) => c == '+') > 1 || (text.Contains('+') && text.IndexOf('+') != text.IndexOfAny("0123456789".ToCharArray()));
		if (!flag)
		{
			int length = text2.Length;
			bool flag2 = ((length < 7 || length > 15) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			throw new FormatException("Введите номер с 7–15 цифрами; разрешены +, пробелы, скобки, точка и дефис.");
		}
		return JsonSerializer.Serialize(new
		{
			input = text,
			e164 = "+" + text2,
			digitCount = text2.Length,
			notice = "Номер нормализован синтаксически; владелец и доступность не проверялись."
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static string AnalyzeUsername(string input)
	{
		string text = input.Trim();
		int length = text.Length;
		bool formatValid = length >= 1 && length <= 39 && text.All((char c) =>
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			return flag;
		});
		return JsonSerializer.Serialize(new
		{
			input = text,
			formatValid = formatValid,
			notice = "Проверен только распространённый формат имени; поиск совпадений в сервисах не выполняется."
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static string CodeTemplate(string input)
	{
		switch (input.Trim().ToLowerInvariant())
		{
		case "html":
			return "<!doctype html>\n<html lang=\"ru\">\n<head>\n  <meta charset=\"utf-8\">\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n  <title>Новая страница</title>\n</head>\n<body>\n  <main><h1>Привет, мир!</h1></main>\n</body>\n</html>";
		case "c#":
		case "csharp":
			return "Console.WriteLine(\"Привет, мир!\");";
		case "c++":
		case "cpp":
			return "#include <iostream>\n\nint main() {\n    std::cout << \"Hello, world!\\n\";\n    return 0;\n}";
		case "js":
		case "javascript":
			return "'use strict';\n\nconsole.log('Hello, world!');";
		case "py":
		case "python":
			return "def main():\n    print(\"Hello, world!\")\n\nif __name__ == \"__main__\":\n    main()";
		case "java":
			return "public class Main {\n    public static void main(String[] args) {\n        System.out.println(\"Hello, world!\");\n    }\n}";
		case "go":
		case "golang":
			return "package main\n\nimport \"fmt\"\n\nfunc main() {\n    fmt.Println(\"Hello, world!\")\n}";
		case "rust":
			return "fn main() {\n    println!(\"Hello, world!\");\n}";
		case "php":
			return "<?php\necho \"Hello, world!\" . PHP_EOL;";
		case "ruby":
			return "puts 'Hello, world!'";
		case "bash":
		case "shell":
			return "#!/usr/bin/env bash\nset -euo pipefail\n\nprintf '%s\\n' 'Hello, world!'";
		case "pwsh":
		case "powershell":
			return "Set-StrictMode -Version Latest\n$ErrorActionPreference = 'Stop'\n\nWrite-Output 'Hello, world!'";
		default:
			throw new FormatException("Укажите язык: HTML, C#, C++, JavaScript, Python, Java, Go, Rust, PHP, Ruby, Bash или PowerShell.");
		}
	}

	[GeneratedRegex("\\s+", RegexOptions.CultureInvariant, 1000)]
	private static partial Regex Spaces();

	[GeneratedRegex("[\\p{L}\\p{N}]+(?:['’-][\\p{L}\\p{N}]+)*", RegexOptions.CultureInvariant, 1000)]
	private static partial Regex Words();
}





