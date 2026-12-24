using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ResponseOption(string Asset, string OwnershipBasis, string Action, string Impact,
    string Rollback, string Owner, bool Authorized, bool RecoveryVerified);

public sealed record IncidentResponseDocument(int SchemaVersion, string Incident, IReadOnlyList<ResponseOption> Options);

/// <summary>Checks completeness of a human-authored response plan without executing actions.</summary>
public static class IncidentResponsePlan
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 8
    };

    public static string Export(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static IncidentResponseDocument Import(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 65536) throw new ArgumentException("План превышает лимит 65536 символов.");
        try
        {
            var document = JsonSerializer.Deserialize<IncidentResponseDocument>(json, JsonOptions)
                ?? throw new ArgumentException("Пустой план.");
            ValidateDocument(document);
            return document;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON плана.", nameof(json), ex); }
    }

    private static void ValidateDocument(IncidentResponseDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.SchemaVersion != 1 || document.Options is null)
            throw new ArgumentException("Неподдерживаемая версия плана.");
        _ = Summarize(document.Incident, document.Options);
    }

    public static string Summarize(string incident, IReadOnlyList<ResponseOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(incident) || incident.Trim().Length > 120 || options.Count is < 1 or > 8)
            throw new ArgumentException("Укажите название инцидента и от 1 до 8 вариантов.");
        var lines = new List<string> { "NEMESIS · " + incident.Trim() };
        foreach (var option in options)
        {
            if (option is null || new[] { option.Asset, option.OwnershipBasis, option.Action, option.Impact, option.Rollback, option.Owner }
                .Any(value => string.IsNullOrWhiteSpace(value) || value.Trim().Length > 300))
                throw new ArgumentException("Для каждого варианта заполните объект, основание, действие, влияние, откат и ответственного (до 300 символов).");
            var readiness = !option.Authorized ? "Нет подтверждения полномочий" :
                !option.RecoveryVerified ? "Восстановление не проверено" : "Готово к отдельному решению ответственного";
            lines.Add($"Объект: {option.Asset.Trim()}\nОснование: {option.OwnershipBasis.Trim()}\nВариант: {option.Action.Trim()}\nВлияние: {option.Impact.Trim()}\nОткат: {option.Rollback.Trim()}\nОтветственный: {option.Owner.Trim()}\n{readiness}");
        }
        lines.Add("Ручные сведения. Действия не выполнялись, полномочия независимо не проверены.");
        var summary = string.Join("\n\n", lines);
        if (summary.Length > 4000) throw new ArgumentException("Сводка превышает лимит 4000 символов.");
        return summary;
    }
}
