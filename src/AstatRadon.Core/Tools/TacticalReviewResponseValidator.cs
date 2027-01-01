using System.Text.RegularExpressions;

namespace AstatRadon.Core.Tools;

public sealed record TacticalReviewResponseCheck(
    bool IsStructurallyComplete,
    int ResponseLength,
    string[] MissingSections,
    Guid[] CitedRecordIds,
    Guid[] UnknownRecordIds,
    Guid[] UncitedRecordIds)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string[]? RepeatedSections { get; init; }
}

/// <summary>Checks only response shape and cited record IDs. It does not assess truth or evidence quality.</summary>
public static class TacticalReviewResponseValidator
{
    public const int MaximumResponseCharacters = 64_000;
    public const int MaximumHypotheses = 100;

    private static readonly string[] RequiredSections =
    [
        "Record review",
        "Potential contradictions",
        "Evidence limitations",
        "Reviewable hypotheses",
        "Human checks"
    ];

    private static readonly Regex GuidPattern = new(
        @"(?i)(?<![0-9a-f])\b[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}\b(?![0-9a-f])",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public sealed record HypothesisReview(string Text, Guid[] SelectedReferences, Guid[] UnknownReferences);

    // Extract proposed hypotheses for human review, without treating citations as proof.
    public static IReadOnlyList<HypothesisReview> ExtractHypotheses(string response, IEnumerable<Guid> allowedRecordIds)
    {
        ArgumentNullException.ThrowIfNull(allowedRecordIds);
        var supplied = allowedRecordIds.Take(TacticalReviewPromptBuilder.MaximumMaterials + 1).ToArray();
        _ = Validate(response, supplied);
        var allowed = supplied.ToHashSet();
        var result = new List<HypothesisReview>();
        bool inSection = false;
        foreach (var line in response.Split('\n'))
        {
            var text = line.Trim();
            var heading = text.TrimStart('#').Trim().TrimEnd(':').Trim();
            if (string.Equals(heading, "Reviewable hypotheses", StringComparison.OrdinalIgnoreCase))
            { inSection = true; continue; }
            if (text.StartsWith('#') || RequiredSections.Contains(heading, StringComparer.OrdinalIgnoreCase))
            { inSection = false; continue; }
            if (!inSection || !text.Any(char.IsLetterOrDigit)) continue;
            if (result.Count >= MaximumHypotheses) throw new ArgumentException("Ответ содержит более 100 строк гипотез. Разделите его на отдельные проверки.");
            var ids = GuidPattern.Matches(text).Select(m => Guid.Parse(m.Value)).Distinct().Order().ToArray();
            result.Add(new(text, ids.Where(allowed.Contains).ToArray(), ids.Where(id => !allowed.Contains(id)).ToArray()));
        }
        return result;
    }

    public sealed record HypothesisCitationSummary(int WithSelectedReferences, int WithoutSelectedReferences, int WithUnknownReferences);

    public static HypothesisCitationSummary SummarizeHypothesisCitations(IReadOnlyList<HypothesisReview> hypotheses)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        return new(hypotheses.Count(h => h.SelectedReferences.Length > 0),
            hypotheses.Count(h => h.SelectedReferences.Length == 0),
            hypotheses.Count(h => h.UnknownReferences.Length > 0));
    }
    public static TacticalReviewResponseCheck Validate(string response, IEnumerable<Guid> allowedRecordIds)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(allowedRecordIds);
        if (response.Length is < 1 or > MaximumResponseCharacters)
            throw new ArgumentOutOfRangeException(nameof(response), $"Response must contain 1 to {MaximumResponseCharacters} characters.");

        var supplied = allowedRecordIds.Take(TacticalReviewPromptBuilder.MaximumMaterials + 1).ToArray();
        var allowed = supplied.ToHashSet();
        if (allowed.Count is < 1 or > TacticalReviewPromptBuilder.MaximumMaterials || allowed.Contains(Guid.Empty) || supplied.Length != allowed.Count)
            throw new ArgumentException("Supply 1 to 25 non-empty record IDs from the selected review set.", nameof(allowedRecordIds));

        var presentSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenHeadings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var repeatedHeadings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var recordReviewLines = new List<string>();
        string? currentSection = null;
        foreach (var line in response.Split('\n'))
        {
            var trimmed = line.Trim();
            var heading = trimmed.TrimStart('#').Trim().TrimEnd(':').Trim();
            var required = RequiredSections.FirstOrDefault(section => string.Equals(section, heading, StringComparison.OrdinalIgnoreCase));
            if (required is not null)
            {
                if (!seenHeadings.Add(required)) repeatedHeadings.Add(required);
                currentSection = required;
                continue;
            }
            if (trimmed.StartsWith('#')) { currentSection = null; continue; }
            if (currentSection is not null && trimmed.Any(char.IsLetterOrDigit))
            {
                presentSections.Add(currentSection);
                if (currentSection == "Record review") recordReviewLines.Add(trimmed);
            }
        }

        var cited = GuidPattern.Matches(response)
            .Select(match => Guid.TryParse(match.Value, out var value) ? value : Guid.Empty)
            .Where(value => value != Guid.Empty)
            .Distinct()
            .Order()
            .ToArray();
        var unknown = cited.Where(id => !allowed.Contains(id)).ToArray();
        var reviewed = GuidPattern.Matches(string.Join("\n", recordReviewLines))
            .Select(match => Guid.Parse(match.Value)).ToHashSet();
        var uncited = allowed.Where(id => !reviewed.Contains(id)).Order().ToArray();
        var missing = RequiredSections.Where(section => !presentSections.Contains(section)).ToArray();

        return new TacticalReviewResponseCheck(
            missing.Length == 0 && unknown.Length == 0 && uncited.Length == 0 && repeatedHeadings.Count == 0,
            response.Length,
            missing,
            cited,
            unknown,
            uncited) { RepeatedSections = repeatedHeadings.Count == 0 ? null : RequiredSections.Where(repeatedHeadings.Contains).ToArray() };
    }
}
