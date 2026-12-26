using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class CsvTable
{
    // First row contains unique column names. Values remain strings.
    public static string ToJson(string input, CancellationToken cancellation = default)
    {
        if (input.Length > ToolEngine.MaxInput) throw new FormatException("CSV превышает допустимый размер.");
        var rows = new List<string[]>();
        var fields = new List<string>();
        var field = new StringBuilder();
        bool quoted = false, closed = false, started = false;
        int i = input.StartsWith('\uFEFF') ? 1 : 0;
        void EndField()
        {
            if (fields.Count >= 256) throw new FormatException("В CSV допускается до 256 столбцов.");
            fields.Add(field.ToString()); field.Clear(); closed = false; started = false;
        }
        void EndRow()
        {
            EndField();
            if (rows.Count >= 10000) throw new FormatException("В CSV допускается до 10 000 строк.");
            rows.Add(fields.ToArray()); fields.Clear();
        }
        for (; i < input.Length; i++)
        {
            if ((i & 4095) == 0) cancellation.ThrowIfCancellationRequested();
            char c = input[i];
            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < input.Length && input[i + 1] == '"') { field.Append('"'); i++; }
                    else { quoted = false; closed = true; }
                }
                else field.Append(c);
                continue;
            }
            if (c == ',') { EndField(); continue; }
            if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < input.Length && input[i + 1] == '\n') i++;
                EndRow(); continue;
            }
            if (closed) throw new FormatException("После закрывающей кавычки ожидается разделитель или конец строки.");
            if (c == '"')
            {
                if (started) throw new FormatException("Кавычка внутри неэкранированного поля.");
                quoted = true; started = true;
            }
            else { field.Append(c); started = true; }
        }
        if (quoted) throw new FormatException("В CSV не закрыта кавычка.");
        if (started || closed || fields.Count > 0) EndRow();
        if (rows.Count < 2) throw new FormatException("Нужны заголовки и хотя бы одна строка данных.");
        var headers = rows[0];
        if (headers.Any(string.IsNullOrWhiteSpace) || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length)
            throw new FormatException("Заголовки CSV должны быть непустыми и уникальными.");
        var result = new List<Dictionary<string, string>>();
        foreach (var row in rows.Skip(1))
        {
            cancellation.ThrowIfCancellationRequested();
            if (row.Length != headers.Length) throw new FormatException("Число полей строки не совпадает с заголовком.");
            var record = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int j = 0; j < headers.Length; j++) record.Add(headers[j], row[j]);
            result.Add(record);
        }
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
    // Exports a rectangular array of string-valued objects. Prefix spreadsheet formulas.
    public static string FromJson(string input, CancellationToken cancellation = default)
    {
        if (input.Length > ToolEngine.MaxInput) throw new FormatException("JSON превышает допустимый размер.");
        using var document = JsonDocument.Parse(input, new JsonDocumentOptions { MaxDepth = 8 });
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() is < 1 or > 9999)
            throw new FormatException("Нужен массив из 1–9999 объектов.");
        string[]? headers = null;
        var output = new StringBuilder();
        void Row(IEnumerable<string> cells)
        {
            bool first = true;
            foreach (var original in cells)
            {
                if (!first) output.Append(',');
                first = false;
                string value = original;
                var trimmed = value.TrimStart();
                if ((trimmed.Length > 0 && "=+-@".Contains(trimmed[0])) ||
                    (value.Length > 0 && "\t\r\n".Contains(value[0]))) value = "'" + value;
                output.Append((char)34).Append(value.Replace(((char)34).ToString(), new string((char)34, 2))).Append((char)34);
                if (output.Length > ToolEngine.MaxInput) throw new FormatException("CSV превышает допустимый размер.");
            }
            output.Append("\r\n");
        }
        foreach (var item in root.EnumerateArray())
        {
            cancellation.ThrowIfCancellationRequested();
            if (item.ValueKind != JsonValueKind.Object) throw new FormatException("Каждая строка должна быть объектом.");
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in item.EnumerateObject())
            {
                if (fields.Count >= 256 || string.IsNullOrWhiteSpace(property.Name) ||
                    property.Value.ValueKind != JsonValueKind.String || !fields.TryAdd(property.Name, property.Value.GetString() ?? ""))
                    throw new FormatException("Нужны уникальные непустые имена и строковые значения, до 256 столбцов.");
            }
            if (headers is null)
            {
                headers = fields.Keys.ToArray();
                if (headers.Length == 0) throw new FormatException("Строка не содержит столбцов.");
                Row(headers);
            }
            if (fields.Count != headers.Length || headers.Any(h => !fields.ContainsKey(h)))
                throw new FormatException("Столбцы объектов должны совпадать.");
            Row(headers.Select(h => fields[h]));
        }
        return output.ToString();
    }
}
