using AstatRadon.Core.Models;
using System.Text.RegularExpressions;

namespace AstatRadon.Core.Tools;

public static class TacticalHypothesisMaterial
{
    public static BlackOperationsMaterialCreateRequest Create(string reviewedText,
        TacticalReviewResponseValidator.HypothesisReview hypothesis)
    {
        ArgumentNullException.ThrowIfNull(hypothesis);
        ArgumentNullException.ThrowIfNull(reviewedText);
        var text = reviewedText.Trim();
        if (hypothesis.UnknownReferences.Length != 0 || hypothesis.SelectedReferences.Length == 0 ||
            hypothesis.SelectedReferences.Length > TacticalReviewPromptBuilder.MaximumMaterials ||
            hypothesis.SelectedReferences.Contains(Guid.Empty) ||
            hypothesis.SelectedReferences.Distinct().Count() != hypothesis.SelectedReferences.Length)
            throw new ArgumentException("Гипотеза должна ссылаться только на выбранные материалы.");
        foreach (Match match in Regex.Matches(text, @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}"))
            if (Guid.TryParse(match.Value, out var id) && !hypothesis.SelectedReferences.Contains(id))
                throw new ArgumentException("В тексте гипотезы есть ссылка на невыбранный материал.");
        var summary = text + "\n\nМатериалы для проверки:\n" +
            string.Join("\n", hypothesis.SelectedReferences.Select(id => id.ToString("D")));
        if (text.Length < 10 || summary.Length > 4000)
            throw new ArgumentException("Проверьте длину гипотезы с учётом ссылок.");
        return new("Tactical AI · гипотеза", "Локальный анализ с ручной проверкой",
            "ASTAT Tactical AI", summary, 1, "hypothesis");
    }
}
