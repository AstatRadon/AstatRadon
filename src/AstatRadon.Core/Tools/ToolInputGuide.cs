namespace AstatRadon.Core.Tools;

public sealed record ToolInputGuide(string Description, string Example, int MaximumCharacters, bool Required);

public static class ToolInputGuides
{
    public static ToolInputGuide For(ToolOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        var (description, example) = operation.Id switch
        {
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
            _ when !operation.RequiresInput => ("Ввод не требуется.", ""),
            _ => ("Текст для обработки выбранным инструментом.", "")
        };
        return new(description, example, Math.Min(ToolEngine.MaxInput, operation.MaximumInputCharacters), operation.RequiresInput);
    }
}
