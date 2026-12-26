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
}
