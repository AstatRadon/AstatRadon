using System.Text.Json;
using System.Text.RegularExpressions;

namespace AstatRadon.Core.Tools;

/// <summary>A bounded, local-only defensive tabletop scenario; it contains discussion prompts, not executable actions.</summary>
public sealed record HydraScenarioLink(string From, string To);

public sealed record HydraScenarioDefinition(string Name, IReadOnlyList<RedTeamTabletopStep> Steps, IReadOnlyList<HydraScenarioLink>? Links = null)
{
    private static readonly Regex TechniqueIdPattern = new(@"\AT[0-9]{4}(?:\.[0-9]{3})?\z", RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, MaxDepth = 8, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow };

    public static HydraScenarioDefinition ParseJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 16_384 || AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(json) || System.Text.Encoding.UTF8.GetByteCount(json) > 16_384)
            throw new ArgumentException("HYDRA scenario JSON exceeds 16 KiB.", nameof(json));

        HydraScenarioDefinition? definition;
        try
        {
            using var parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            RejectDuplicates(parsed.RootElement);
            definition = parsed.RootElement.Deserialize<HydraScenarioDefinition>(JsonOptions);
        }
        catch (JsonException ex) { throw new ArgumentException("HYDRA scenario JSON is invalid.", nameof(json), ex); }
        return Validate(definition ?? throw new ArgumentException("HYDRA scenario JSON is empty.", nameof(json)));
    }

    private static void RejectDuplicates(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new ArgumentException("Повторяющееся поле сценария HYDRA.");
                RejectDuplicates(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) RejectDuplicates(item);
    }

    public static HydraScenarioDefinition Validate(HydraScenarioDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var name = definition.Name?.Trim() ?? string.Empty;
        if (name.Length is < 1 or > 100 || definition.Name?.Any(char.IsControl) == true || AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(name))
            throw new ArgumentException("HYDRA scenario name must contain 1 to 100 characters.", nameof(definition));
        if (definition.Steps is null || definition.Steps.Count is < 2 or > 12)
            throw new ArgumentException("HYDRA scenarios must contain 2 to 12 discussion steps.", nameof(definition));

        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var steps = new List<RedTeamTabletopStep>(definition.Steps.Count);
        foreach (var step in definition.Steps)
        {
            if (step is null)
                throw new ArgumentException("HYDRA scenario steps cannot be null.", nameof(definition));
            var techniqueId = step.TechniqueId?.Trim() ?? string.Empty;
            if (!TechniqueIdPattern.IsMatch(techniqueId) || !ids.Add(techniqueId))
                throw new ArgumentException("Each HYDRA step requires a unique MITRE technique ID such as T1566.", nameof(definition));
            if (string.IsNullOrWhiteSpace(step.TechniqueName) || step.TechniqueName.Trim().Length > 120 ||
                string.IsNullOrWhiteSpace(step.SyntheticEvent) || step.SyntheticEvent.Trim().Length > 400 ||
                string.IsNullOrWhiteSpace(step.ReviewPrompt) || step.ReviewPrompt.Trim().Length > 400 ||
                step.TechniqueName.Any(char.IsControl) || step.SyntheticEvent.Any(char.IsControl) || step.ReviewPrompt.Any(char.IsControl) ||
                AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(step.TechniqueName) ||
                AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(step.SyntheticEvent) ||
                AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(step.ReviewPrompt))
                throw new ArgumentException("Название шага должно содержать 1–120 символов, событие и вопрос — 1–400.", nameof(definition));

            steps.Add(new(techniqueId.ToUpperInvariant(), step.TechniqueName.Trim(), step.SyntheticEvent.Trim(), step.ReviewPrompt.Trim()));
        }

        IReadOnlyList<HydraScenarioLink>? links = null;
        if (definition.Links is not null)
        {
            if (definition.Links.Count > 66) throw new ArgumentException("Слишком много связей HYDRA.", nameof(definition));
            var normalized = new List<HydraScenarioLink>();
            var seen = new HashSet<(string, string)>();
            foreach (var link in definition.Links)
            {
                var from = link?.From?.Trim().ToUpperInvariant() ?? "";
                var to = link?.To?.Trim().ToUpperInvariant() ?? "";
                if (!ids.Contains(from) || !ids.Contains(to) || from == to || !seen.Add((from, to)))
                    throw new ArgumentException("Связи HYDRA должны соединять разные известные шаги без повторов.", nameof(definition));
                normalized.Add(new(from, to));
            }
            var visiting = new HashSet<string>();
            var visited = new HashSet<string>();
            bool Visit(string id)
            {
                if (visited.Contains(id)) return true;
                if (!visiting.Add(id)) return false;
                foreach (var link in normalized.Where(x => x.From == id))
                    if (!Visit(link.To)) return false;
                visiting.Remove(id);
                visited.Add(id);
                return true;
            }
            if (ids.Any(id => !Visit(id))) throw new ArgumentException("Связи HYDRA не должны образовывать цикл.", nameof(definition));
            links = Array.AsReadOnly(normalized.ToArray());
        }
        return new(name, Array.AsReadOnly(steps.ToArray()), links);
    }
}
