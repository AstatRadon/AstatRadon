namespace AstatRadon.Core.Tools;

public sealed record ToolInputGuide(string Description, string Example, int MaximumCharacters, bool Required);

public static class ToolInputGuides
{
    public static ToolInputGuide For(ToolOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        var (description, example) = operation.Id switch
        {
            "exiftool.import" => ("JSON-массив ExifTool. Пути и координаты исключаются.", """[{"FileType":"JPEG","ImageWidth":640,"ImageHeight":480}]"""),
            "bytes" => ("Количество случайных байтов от 1 до 65 536.", "32"),
            "base64.decode" => ("Строка Base64 с кодированным текстом UTF-8.", "SGVsbG8="),
            "hex.decode" => ("Шестнадцатеричные байты UTF-8, по две цифры на байт.", "48656C6C6F"),
            "binary.decimal" => ("Двоичное целое число.", "101101"),
            "decimal.binary" or "decimal.hex" => ("Десятичное целое число.", "45"),
            "json.unescape" => ("JSON-строка в двойных кавычках.", "\"Hello\""),
            "json.csv" => ("Массив объектов с одинаковыми столбцами и строковыми значениями.", "[{\"name\":\"example\",\"value\":\"42\"}]"),
            "csv.json" => ("CSV с заголовками, разделитель — запятая.", "name,value\nexample,42"),
            "json.pretty" or "json.minify" or "json.validate" or "json.sort" => ("Документ JSON.", "{\"value\": 1}"),
            "xml.pretty" or "xml.validate" => ("Документ XML.", "<root />"),
            "recon.ip" => ("IPv4 или IPv6 адрес.", "192.0.2.1"),
            "recon.email" => ("Адрес электронной почты для проверки формата.", "analyst@example.org"),
            "recon.dns" => ("Имя домена для DNS-запроса.", "example.org"),
            "recon.phone" => ("Номер телефона с кодом страны.", "+12025550123"),
            "recon.username" => ("Имя пользователя для локальной проверки формата.", "analyst_01"),
            "security.http-headers" => ("Две строки — HTTPS URL и точное имя хоста разрешённой области.", "https://example.org/\nexample.org"),
            "security.tls-certificate" => ("Две строки — hostname цели и тот же hostname разрешённой области.", "example.org\nexample.org"),
            "sha256" or "sha512" or "sha1" or "md5" => ("Текст для вычисления хеша в UTF-8.", "example"),
            "base64.encode" or "hex.encode" or "url.encode" or "html.encode" or "json.escape" or
            "unicode" or "utf8" or "analyze" or "trim" or "lines" or "upper" or "lower" =>
                ("Текст для локальной обработки.", "Hello world"),
            "url.decode" => ("Процентно-кодированная строка.", "Hello%20world"),
            "html.decode" => ("Текст с HTML-сущностями.", "&lt;tag&gt;"),
            "code.template" => ("Название языка для шаблона кода.", "python"),
            _ when !operation.RequiresInput => ("Ввод не требуется.", ""),
            _ => ("Текст для обработки выбранным инструментом.", "")
        };
        return new(description, example, Math.Min(ToolEngine.MaxInput, operation.MaximumInputCharacters), operation.RequiresInput);
    }
}
