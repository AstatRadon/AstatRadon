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
}
