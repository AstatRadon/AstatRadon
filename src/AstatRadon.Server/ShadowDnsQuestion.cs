using System.Text.Json;

namespace AstatRadon.Server;

public static class ShadowDnsQuestion
{
    public static bool TryReadRecords(JsonElement response, int status, out string[] records)
    {
        records = Array.Empty<string>();
        if (response.ValueKind != JsonValueKind.Object || status is not (0 or 3)) return false;
        if (!response.TryGetProperty("Answer", out var answers)) return true;
        if (answers.ValueKind != JsonValueKind.Array || answers.GetArrayLength() > 50 ||
            (status == 3 && answers.GetArrayLength() != 0)) return false;
        var values = new List<string>();
        foreach (var answer in answers.EnumerateArray())
        {
            if (answer.ValueKind != JsonValueKind.Object ||
                !answer.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.String)
                return false;
            var value = data.GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(value) || value.Length > 1024 || value.Any(char.IsControl)) return false;
            values.Add(value);
        }
        records = values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return true;
    }

    public static bool TryGetObservableStatus(JsonElement response, out int status)
    {
        status = -1;
        if (response.ValueKind != JsonValueKind.Object ||
            !response.TryGetProperty("Status", out var code) || code.ValueKind != JsonValueKind.Number || !code.TryGetInt32(out var value) ||
            value is not (0 or 3)) return false;
        if (response.TryGetProperty("TC", out var truncated) && truncated.ValueKind != JsonValueKind.False)
            return false;
        status = value;
        return true;
    }

    public static bool Matches(JsonElement response, string domain, string recordType)
    {
        int expected = recordType switch
        {
            "A" => 1, "NS" => 2, "CNAME" => 5, "MX" => 15, "TXT" => 16, "AAAA" => 28, _ => -1
        };
        if (expected < 0 || response.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response) ||
            !response.TryGetProperty("Question", out var questions) || questions.ValueKind != JsonValueKind.Array ||
            questions.GetArrayLength() != 1) return false;
        var question = questions[0];
        return question.ValueKind == JsonValueKind.Object &&
            question.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String &&
            string.Equals(name.GetString()?.TrimEnd('.'), domain.TrimEnd('.'), StringComparison.OrdinalIgnoreCase) &&
            question.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.Number &&
            type.TryGetInt32(out var code) && code == expected;
    }
}
