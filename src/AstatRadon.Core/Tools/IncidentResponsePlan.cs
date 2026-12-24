namespace AstatRadon.Core.Tools;

public sealed record ResponseOption(string Asset, string OwnershipBasis, string Action, string Impact,
    string Rollback, string Owner, bool Authorized, bool RecoveryVerified);

/// <summary>Checks completeness of a human-authored response plan without executing actions.</summary>
public static class IncidentResponsePlan
{
    public static string Summarize(string incident, IReadOnlyList<ResponseOption> options)
    {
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
