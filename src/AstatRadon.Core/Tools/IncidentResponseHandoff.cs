using AstatRadon.Core.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Tools;

/// <summary>Builds a local human-reviewable handoff without executing response actions.</summary>
public static class IncidentResponseHandoff
{
    public static string Create(IncidentResponseDocument plan, DateTimeOffset generatedAt)
    {
        var json = IncidentResponsePlan.Export(plan);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
        var text = new StringBuilder("# NEMESIS · Передача на рассмотрение\n\n");
        text.AppendLine($"Сформировано UTC · {generatedAt.ToUniversalTime():O}");
        text.AppendLine($"SHA-256 сериализованного плана · {hash}\n");
        text.AppendLine($"## Инцидент\n\n{ReportMarkdown.Inline(plan.Incident)}\n");
        for (int i = 0; i < plan.Options.Count; i++)
        {
            var option = plan.Options[i];
            text.AppendLine($"## Вариант {i + 1}\n");
            foreach (var (label, value) in new (string, string?)[] {
                ("Объект", option.Asset), ("Основание", option.OwnershipBasis), ("Действие", option.Action),
                ("Влияние", option.Impact), ("Откат", option.Rollback), ("Ответственный", option.Owner),
                ("Источник", option.EvidenceReference) })
                text.AppendLine($"- {label} · {ReportMarkdown.Inline(value)}");
            text.AppendLine($"- Полномочия отмечены вручную · {option.Authorized}");
            text.AppendLine($"- Восстановление отмечено вручную · {option.RecoveryVerified}\n");
        }
        text.AppendLine("## Решение\n");
        if (plan.Decision is { } decision)
            text.AppendLine($"Вариант {decision.OptionIndex + 1} · {ReportMarkdown.Inline(decision.Rationale)}\n\nСрок UTC · {decision.ReviewAtUtc?.ToUniversalTime().ToString("O") ?? "не назначен"}");
        else text.AppendLine("Решение не записано.");
        text.AppendLine("\n## Повторная проверка\n");
        text.AppendLine(ReportMarkdown.Inline(IncidentResponsePlan.DescribeReview(plan)));
        text.AppendLine(ReportMarkdown.Inline(IncidentResponsePlan.DescribeReviewTiming(plan)));
        text.AppendLine("\nПолномочия и результаты требуют проверки ответственным. Действия не выполнялись.");
        return text.ToString();
    }
}
