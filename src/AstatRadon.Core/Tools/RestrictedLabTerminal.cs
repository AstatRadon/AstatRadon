using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Tools;

/// <summary>Read-only, non-shell commands scoped to one explicitly selected local lab folder.</summary>
public sealed class RestrictedLabTerminal
{
    private const int MaxCommandLength = 1024;
    private const int MaxTextBytes = 64 * 1024;
    private const int MaxHashBytes = 100 * 1024 * 1024;
    private const int MaxOutputLength = 8192;
    private const int MaxEntries = 100;
    private const int MaxHistory = 100;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private readonly string _root;
    private readonly object _gate = new();
    private readonly List<RestrictedLabTerminalEntry> _history = [];

    public RestrictedLabTerminal(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);
        _root = Path.GetFullPath(rootDirectory);
        if (!Directory.Exists(_root)) throw new DirectoryNotFoundException("Выбранная лабораторная папка не найдена.");
        if ((File.GetAttributes(_root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Лабораторная папка не может быть ссылкой или точкой повторной обработки.");
    }

    public string RootDirectory => _root;

    public IReadOnlyList<RestrictedLabTerminalEntry> History
    {
        get { lock (_gate) return _history.ToArray(); }
    }

    public string Execute(string command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var journalCommand = command.Length <= MaxCommandLength ? command : command[..MaxCommandLength];
        string output;
        var outcome = "rejected";
        try
        {
            EnsureRootIsStillScoped();
            if (command.Length is 0 or > MaxCommandLength || command.Any(char.IsControl))
                throw new ArgumentException("Команда пуста, слишком длинная или содержит управляющие символы.");
            var separator = command.IndexOf(' ');
            var verb = (separator < 0 ? command : command[..separator]).ToLowerInvariant();
            var argument = separator < 0 ? string.Empty : command[(separator + 1)..].Trim();
            output = verb switch
            {
                "help" when argument.Length == 0 => "Доступны только: help, pwd, ls [путь], cat <файл UTF-8>, sha256 <файл>. Shell, запись файлов, запуск процессов и сеть отключены.",
                "pwd" when argument.Length == 0 => _root,
                "ls" => ListDirectory(argument),
                "cat" => ReadTextFile(argument),
                "sha256" => HashFile(argument),
                _ => throw new ArgumentException("Команда не входит в ограниченный локальный набор. Введите help.")
            };
            if (output.Length > MaxOutputLength) output = output[..MaxOutputLength] + "\n…вывод ограничен.";
            outcome = "ok";
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            outcome = "rejected";
            output = ex.Message;
        }

        lock (_gate)
        {
            _history.Add(new RestrictedLabTerminalEntry(DateTimeOffset.UtcNow, journalCommand, outcome, output.Length));
            if (_history.Count > MaxHistory) _history.RemoveRange(0, _history.Count - MaxHistory);
        }
        return output;
    }

    private string ListDirectory(string relativePath)
    {
        var directory = Resolve(relativePath.Length == 0 ? "." : relativePath);
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException("Папка в выбранной области не найдена.");
        // Keep only the first page in sorted order, even for very large directories.
        var comparer = Comparer<string>.Create((left, right) =>
        {
            var order = StringComparer.OrdinalIgnoreCase.Compare(Path.GetFileName(left), Path.GetFileName(right));
            return order != 0 ? order : StringComparer.Ordinal.Compare(left, right);
        });
        var page = new SortedSet<string>(comparer);
        foreach (var path in Directory.EnumerateFileSystemEntries(directory))
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) continue;
            page.Add(path);
            if (page.Count > MaxEntries + 1) page.Remove(page.Max!);
        }
        var entries = page.ToArray();
        var lines = entries.Take(MaxEntries).Select(path =>
            $"{(Directory.Exists(path) ? "DIR " : "FILE")}  {Path.GetFileName(path)}");
        var result = string.Join(Environment.NewLine, lines);
        return entries.Length > MaxEntries ? result + $"{Environment.NewLine}…список ограничен {MaxEntries} элементами." : result;
    }

    private string ReadTextFile(string relativePath)
    {
        var path = ResolveRequiredFile(relativePath);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 8192, FileOptions.SequentialScan);
        var bytes = ReadBounded(stream, MaxTextBytes, "Текстовый файл превышает лимит 64 КиБ.");
        if (bytes.Contains((byte)0)) throw new InvalidDataException("Двоичные файлы нельзя выводить как текст.");
        return StrictUtf8.GetString(bytes);
    }

    private string HashFile(string relativePath)
    {
        var path = ResolveRequiredFile(relativePath);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, FileOptions.SequentialScan);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[64 * 1024];
        long length = 0;
        while (true)
        {
            var allowed = (int)Math.Min(buffer.Length, MaxHashBytes - length + 1);
            var read = stream.Read(buffer, 0, allowed);
            if (read == 0) break;
            if (read > MaxHashBytes - length) throw new InvalidDataException("Файл превышает лимит хеширования 100 МиБ.");
            hash.AppendData(buffer, 0, read);
            length += read;
        }
        return $"SHA-256  {Convert.ToHexString(hash.GetHashAndReset())}  {Path.GetRelativePath(_root, path)}  {length:N0} байт";
    }

    private static byte[] ReadBounded(Stream stream, int maximumBytes, string error)
    {
        using var result = new MemoryStream(Math.Min(maximumBytes, 8192));
        var buffer = new byte[8192];
        while (true)
        {
            var remainingWithProbeByte = maximumBytes - (int)result.Length + 1;
            var read = stream.Read(buffer, 0, Math.Min(buffer.Length, remainingWithProbeByte));
            if (read == 0) return result.ToArray();
            if (read > maximumBytes - result.Length) throw new InvalidDataException(error);
            result.Write(buffer, 0, read);
        }
    }

    private string ResolveRequiredFile(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) throw new ArgumentException("Укажите относительный путь к файлу.");
        var path = Resolve(relativePath);
        if (!File.Exists(path)) throw new FileNotFoundException("Файл в выбранной области не найден.");
        return path;
    }

    private string Resolve(string relativePath)
    {
        EnsureRootIsStillScoped();
        if (Path.IsPathRooted(relativePath) || relativePath.Contains(':')) throw new ArgumentException("Допускаются только относительные пути внутри выбранной папки.");
        var segments = relativePath.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Any(segment => segment is "." or ".."))
        {
            if (relativePath == ".") return _root;
            throw new ArgumentException("Переходы по `.` и `..` запрещены.");
        }

        var current = _root;
        foreach (var segment in segments)
        {
            current = Path.GetFullPath(Path.Combine(current, segment));
            if (!current.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && !string.Equals(current, _root, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Путь выходит за пределы выбранной лабораторной папки.");
            if (File.Exists(current) || Directory.Exists(current))
                if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("Переход через ссылку или точку повторной обработки запрещён.");
        }
        return current;
    }

    private void EnsureRootIsStillScoped()
    {
        if (!Directory.Exists(_root))
            throw new DirectoryNotFoundException("Выбранная лабораторная папка больше не существует.");
        if ((File.GetAttributes(_root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Корень лабораторной папки стал ссылкой или точкой повторной обработки; выберите папку заново.");
    }
}

public sealed record RestrictedLabTerminalEntry(DateTimeOffset At, string Command, string Outcome, int OutputCharacters);
