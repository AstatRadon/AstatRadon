namespace AstatRadon.Core.Tools;

public sealed record ResponsePlanChange(string Field, string Before, string After);

/// <summary>Compares validated local plans by option position. No actions are executed.</summary>
public static class IncidentResponseComparison
{
    public static bool VerifyExport(string text, IncidentResponseDocument before, IncidentResponseDocument after)
    {
        if (text is null || text.Length > 1_000_000) return false;
        try { return string.Equals(text, Export(before, after), StringComparison.Ordinal); }
        catch (ArgumentException) { return false; }
    }

    // Bound the file read before decoding an externally supplied comparison.
    public static async Task<bool> VerifyExportAsync(Stream stream, IncidentResponseDocument before,
        IncidentResponseDocument after, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        const int maximumBytes = 1_000_000;
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        cancellation.ThrowIfCancellationRequested();
        while ((read = await stream.ReadAsync(chunk.AsMemory(), cancellation)) > 0)
        {
            if (buffer.Length + read > maximumBytes) return false;
            buffer.Write(chunk, 0, read);
        }
        cancellation.ThrowIfCancellationRequested();
        try
        {
            var text = new System.Text.UTF8Encoding(false, true).GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
            return VerifyExport(text, before, after);
        }
        catch (System.Text.DecoderFallbackException) { return false; }
    }
    /// <summary>Exports a local comparison without changing either source plan.</summary>
    public static string Export(IncidentResponseDocument before, IncidentResponseDocument after)
    {
        var changes = Compare(before, after);
        static string Hash(IncidentResponseDocument plan) => Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(IncidentResponsePlan.Export(plan))));
        var text = new System.Text.StringBuilder("# NEMESIS · Сравнение планов\n\n");
        text.Append("SHA-256 первого плана · ").Append(Hash(before)).Append('\n');
        text.Append("SHA-256 второго плана · ").Append(Hash(after)).Append("\n\n");
        text.Append("Варианты сравниваются по позиции в списке.\n\n");
        if (changes.Count == 0) text.Append("Изменений нет.\n");
        foreach (var change in changes)
            text.Append("- ").Append(AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(change.Field))
                .Append(" · ").Append(AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(change.Before))
                .Append(" → ").Append(AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(change.After)).Append('\n');
        return text.ToString();
    }

    public static IReadOnlyList<ResponsePlanChange> Compare(IncidentResponseDocument before, IncidentResponseDocument after)
    {
        _ = IncidentResponsePlan.Export(before);
        _ = IncidentResponsePlan.Export(after);
        var changes = new List<ResponsePlanChange>();
        void Add(string field, string? oldValue, string? newValue)
        {
            if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
                changes.Add(new(field, oldValue ?? "—", newValue ?? "—"));
        }
        Add("Инцидент", before.Incident, after.Incident);
        for (int i = 0; i < Math.Max(before.Options.Count, after.Options.Count); i++)
        {
            var a = i < before.Options.Count ? before.Options[i] : null;
            var b = i < after.Options.Count ? after.Options[i] : null;
            string prefix = $"Вариант №{i + 1} · ";
            Add(prefix + "Объект", a?.Asset, b?.Asset);
            Add(prefix + "Основание", a?.OwnershipBasis, b?.OwnershipBasis);
            Add(prefix + "Действие", a?.Action, b?.Action);
            Add(prefix + "Влияние", a?.Impact, b?.Impact);
            Add(prefix + "Откат", a?.Rollback, b?.Rollback);
            Add(prefix + "Ответственный", a?.Owner, b?.Owner);
            Add(prefix + "Источник", a?.EvidenceReference, b?.EvidenceReference);
            Add(prefix + "Полномочия", a?.Authorized.ToString(), b?.Authorized.ToString());
            Add(prefix + "Восстановление", a?.RecoveryVerified.ToString(), b?.RecoveryVerified.ToString());
            Add(prefix + "Срочность", a?.Urgency.ToString(), b?.Urgency.ToString());
            Add(prefix + "Нарушение работы", a?.Disruption.ToString(), b?.Disruption.ToString());
        }
        Add("Выбранный вариант", before.Decision?.OptionIndex.ToString(), after.Decision?.OptionIndex.ToString());
        Add("Основание решения", before.Decision?.Rationale, after.Decision?.Rationale);
        Add("Срок проверки", before.Decision?.ReviewAtUtc?.ToUniversalTime().ToString("O"), after.Decision?.ReviewAtUtc?.ToUniversalTime().ToString("O"));
        Add("Время повторной проверки", before.Review?.ReviewedAtUtc.ToUniversalTime().ToString("O"),
            after.Review?.ReviewedAtUtc.ToUniversalTime().ToString("O"));
        Add("Результат повторной проверки", before.Review?.Outcome, after.Review?.Outcome);
        Add("Пояснение повторной проверки", before.Review?.Notes, after.Review?.Notes);
        Add("Срок повторной проверки", IncidentResponsePlan.DescribeReviewTiming(before), IncidentResponsePlan.DescribeReviewTiming(after));
        return changes.AsReadOnly();
    }
}
