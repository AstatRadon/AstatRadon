using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Creates a local review record without treating model output as verified evidence.</summary>
public static class TacticalReviewReport
{
    public static string Create(string response, IEnumerable<Guid> selectedIds, DateTimeOffset reviewedAt)
    {
        ArgumentNullException.ThrowIfNull(selectedIds);
        var ids = selectedIds.Take(TacticalReviewPromptBuilder.MaximumMaterials + 1).ToArray();
        var check = TacticalReviewResponseValidator.Validate(response, ids);
        var hypotheses = TacticalReviewResponseValidator.ExtractHypotheses(response, ids);
        // JSON preserves the exact response as data and escapes control characters.
        return JsonSerializer.Serialize(new
        {
            schemaVersion = 1,
            reviewedAtUtc = reviewedAt.ToUniversalTime(),
            selectedRecordIds = ids.Order().ToArray(),
            structuralCheck = check,
            hypotheses,
            response,
            limitation = "Структурная проверка не подтверждает истинность, происхождение или полноту материалов. Требуется проверка человеком."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
