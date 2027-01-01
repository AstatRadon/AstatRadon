using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Creates a local review record without treating model output as verified evidence.</summary>
public static class TacticalReviewReport
{
    public enum Disposition { Pending, Supported, Rejected, NeedsEvidence }

    public static string Create(string response, IEnumerable<Guid> selectedIds, DateTimeOffset reviewedAt,
        IReadOnlyList<Disposition>? decisions = null)
    {
        ArgumentNullException.ThrowIfNull(selectedIds);
        var ids = selectedIds.Take(TacticalReviewPromptBuilder.MaximumMaterials + 1).ToArray();
        var check = TacticalReviewResponseValidator.Validate(response, ids);
        var hypotheses = TacticalReviewResponseValidator.ExtractHypotheses(response, ids);
        if (decisions is not null && (decisions.Count != hypotheses.Count || decisions.Any(d => !Enum.IsDefined(d))))
            throw new ArgumentException("Укажите допустимую ручную оценку для каждой гипотезы.", nameof(decisions));
        if (decisions is not null && hypotheses.Where((h, i) => decisions[i] == Disposition.Supported &&
                (h.SelectedReferences.Length == 0 || h.UnknownReferences.Length > 0)).Any())
            throw new ArgumentException("Для подтверждения гипотезы нужны ссылки на выбранные материалы без неизвестных ID.", nameof(decisions));
        var humanReview = hypotheses.Select((h, index) => new
        {
            index,
            disposition = (decisions?[index] ?? Disposition.Pending).ToString()
        }).ToArray();
        // JSON preserves the exact response as data and escapes control characters.
        return JsonSerializer.Serialize(new
        {
            schemaVersion = 1,
            reviewedAtUtc = reviewedAt.ToUniversalTime(),
            selectedRecordIds = ids.Order().ToArray(),
            structuralCheck = check,
            hypotheses,
            hypothesisCitations = TacticalReviewResponseValidator.SummarizeHypothesisCitations(hypotheses),
            humanReview,
            response,
            limitation = "Структурная проверка не подтверждает истинность, происхождение или полноту материалов. Требуется проверка человеком."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>Checks internal consistency of an exported report. This does not authenticate its source.</summary>
    public static bool Verify(string json)
    {
        if (string.IsNullOrEmpty(json) || json.Length > 2_000_000) return false;
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 32 });
            var root = document.RootElement;
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root)) return false;
            if (root.GetProperty("schemaVersion").GetInt32() != 1) return false;
            var response = root.GetProperty("response").GetString();
            if (response is null) return false;
            var ids = root.GetProperty("selectedRecordIds").EnumerateArray().Select(e => e.GetGuid()).ToArray();
            var time = root.GetProperty("reviewedAtUtc").GetDateTimeOffset();
            var decisions = new List<Disposition>();
            foreach (var item in root.GetProperty("humanReview").EnumerateArray())
            {
                if (item.GetProperty("index").GetInt32() != decisions.Count ||
                    !Enum.TryParse<Disposition>(item.GetProperty("disposition").GetString(), out var decision) ||
                    !Enum.IsDefined(decision)) return false;
                decisions.Add(decision);
            }
            var expected = Create(response, ids, time, decisions);
            return System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(json),
                System.Text.Json.Nodes.JsonNode.Parse(expected));
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException)
        {
            return false;
        }
    }
}
