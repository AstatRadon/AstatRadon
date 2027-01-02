using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ResponseOption(string Asset, string OwnershipBasis, string Action, string Impact,
    string Rollback, string Owner, bool Authorized, bool RecoveryVerified,
    int Urgency = 0, int Disruption = 0, string? EvidenceReference = null);

public sealed record ResponsePriority(int OptionIndex, int Urgency, int Disruption, bool Ready);

public sealed record ResponseReadiness(int OptionIndex, IReadOnlyList<string> MissingChecks);

public sealed record ResponseDecision(int OptionIndex, string Rationale, DateTimeOffset? ReviewAtUtc = null);
public sealed record ResponseReview(DateTimeOffset ReviewedAtUtc, string Outcome, string Notes);
public sealed record IncidentResponseDocument(int SchemaVersion, string Incident, IReadOnlyList<ResponseOption> Options,
    ResponseDecision? Decision = null, ResponseReview? Review = null);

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

    /// <summary>Creates a server-compatible hypothesis from a manually reviewed response plan.</summary>
    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest CreateMaterial(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        var summary = Summarize(document.Incident, document.Options, document.Decision);
        if (document.Review is not null) summary += "\n" + DescribeReview(document);
        if (summary.Length > 4000)
            throw new ArgumentException("Сводка с результатом проверки превышает серверный предел 4000 символов. Сократите план.");
        return new("NEMESIS · " + document.Incident.Trim(), "Ручной план реагирования", "ASTAT NEMESIS · локальный план",
            summary, 1, "hypothesis", null);
    }

    public static string DescribeReview(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        if (document.Review is not { } review) return "Результат повторной проверки не записан.";
        string outcome = review.Outcome switch
        {
            "confirmed" => "Подтверждено",
            "reconsider" => "Пересмотреть",
            _ => "Передано на рассмотрение"
        };
        return $"Проверка UTC: {review.ReviewedAtUtc.ToUniversalTime():O} · {outcome} · {review.Notes.Trim()}";
    }

    /// <summary>Imported plans require new human authorization and a new decision.</summary>
    public static IncidentResponseDocument ResetImportedConfirmations(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        return document with
        {
            Options = document.Options.Select(option => option with { Authorized = false, RecoveryVerified = false }).ToArray(),
            Decision = null,
            Review = null
        };
    }

    public static string Export(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        return JsonSerializer.Serialize(document, JsonOptions).Replace("\r\n", "\n");
    }

    /// <summary>Parses an explicitly zoned ISO 8601 review time. Empty input means no review is scheduled.</summary>
    public static DateTimeOffset? ParseReviewTime(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        string[] formats = ["yyyy-MM-dd'T'HH:mm:ss'Z'", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'",
            "yyyy-MM-dd'T'HH:mm:sszzz", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz"];
        if (!DateTimeOffset.TryParseExact(input.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal, out var value) || value == default)
            throw new ArgumentException("Укажите дату ISO 8601 с часовым поясом.", nameof(input));
        return value.ToUniversalTime();
    }
    /// <summary>Describes the timing of a recorded review relative to its scheduled deadline.</summary>
    public static string DescribeReviewTiming(IncidentResponseDocument document)
    {
        ValidateDocument(document);
        if (document.Review is not { } review) return "Результат не записан";
        if (document.Decision?.ReviewAtUtc is not { } deadline) return "Проверка без назначенного срока";
        var delta = review.ReviewedAtUtc.ToUniversalTime() - deadline.ToUniversalTime();
        return delta == TimeSpan.Zero ? "В назначенный срок" :
            delta < TimeSpan.Zero ? "До назначенного срока" : "После назначенного срока";
    }

    /// <summary>Evaluates a recorded review deadline against an explicit clock.</summary>
    public static string ReviewStatus(ResponseDecision? decision, DateTimeOffset now)
    {
        if (decision?.ReviewAtUtc is not { } review) return "Не назначена";
        if (review == default) throw new ArgumentException("Укажите корректный срок проверки.", nameof(decision));
        var remaining = review.ToUniversalTime() - now.ToUniversalTime();
        return remaining <= TimeSpan.Zero ? "Срок наступил" : "Ожидается";
    }
    /// <summary>Shows whether a human review remains pending or has a recorded outcome.</summary>
    public static string DescribeReviewState(IncidentResponseDocument document, DateTimeOffset now)
    {
        ValidateDocument(document);
        if (document.Review is not { } review) return ReviewStatus(document.Decision, now);
        if (review.ReviewedAtUtc > now)
            throw new ArgumentException("Дата записанной проверки находится в будущем.", nameof(document));
        return review.Outcome switch
        {
            "confirmed" => "Проверка завершена · подтверждено",
            "reconsider" => "Проверка завершена · пересмотреть",
            _ => "Проверка завершена · передано на рассмотрение"
        };
    }

    /// <summary>Returns the signed time until a manually scheduled review, using the supplied clock.</summary>
    public static TimeSpan? TimeUntilReview(ResponseDecision? decision, DateTimeOffset now)
    {
        if (decision?.ReviewAtUtc is not { } review) return null;
        if (review == default) throw new ArgumentException("Укажите корректный срок проверки.", nameof(decision));
        return review.ToUniversalTime() - now.ToUniversalTime();
    }

    public const int MaximumImportBytes = 262_144;

    public static async Task<IncidentResponseDocument> ImportAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        cancellation.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int read;
        while ((read = await stream.ReadAsync(chunk.AsMemory(), cancellation)) != 0)
        {
            cancellation.ThrowIfCancellationRequested();
            if (buffer.Length + read > MaximumImportBytes)
                throw new ArgumentException("Файл плана превышает 256 КиБ.", nameof(stream));
            buffer.Write(chunk, 0, read);
        }
        cancellation.ThrowIfCancellationRequested();
        var utf8 = new System.Text.UTF8Encoding(false, true);
        string json;
        try { json = utf8.GetString(buffer.GetBuffer(), 0, checked((int)buffer.Length)); }
        catch (System.Text.DecoderFallbackException ex) { throw new ArgumentException("План должен быть в UTF-8.", nameof(stream), ex); }
        return Import(json.TrimStart('\uFEFF'));
    }

    public static IncidentResponseDocument Import(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 65536) throw new ArgumentException("План превышает лимит 65536 символов.");
        try
        {
            using var parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            RejectDuplicateProperties(parsed.RootElement);
            // JSON timestamps must carry an offset. Otherwise deserialization depends
            // on the local machine's time zone.
            if (parsed.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var section in parsed.RootElement.EnumerateObject())
                {
                    bool decision = section.Name.Equals("decision", StringComparison.OrdinalIgnoreCase);
                    bool review = section.Name.Equals("review", StringComparison.OrdinalIgnoreCase);
                    if ((!decision && !review) || section.Value.ValueKind != JsonValueKind.Object) continue;
                    foreach (var field in section.Value.EnumerateObject())
                    {
                        bool timestamp = decision && field.Name.Equals("reviewAtUtc", StringComparison.OrdinalIgnoreCase)
                            || review && field.Name.Equals("reviewedAtUtc", StringComparison.OrdinalIgnoreCase);
                        if (!timestamp || field.Value.ValueKind == JsonValueKind.Null && decision) continue;
                        if (field.Value.ValueKind != JsonValueKind.String)
                            throw new ArgumentException("Дата проверки должна содержать часовой пояс.");
                        _ = ParseReviewTime(field.Value.GetString() ?? "");
                        if (string.IsNullOrWhiteSpace(field.Value.GetString()))
                            throw new ArgumentException("Дата проверки должна содержать часовой пояс.");
                    }
                }
            }
            var document = JsonSerializer.Deserialize<IncidentResponseDocument>(json, JsonOptions)
                ?? throw new ArgumentException("Пустой план.");
            ValidateDocument(document);
            return document;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON плана.", nameof(json), ex); }
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new ArgumentException("Повторяющееся поле в JSON плана.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) RejectDuplicateProperties(item);
    }
    private static void ValidateDocument(IncidentResponseDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.SchemaVersion != 1 || document.Options is null)
            throw new ArgumentException("Неподдерживаемая версия плана.");
        _ = Summarize(document.Incident, document.Options, document.Decision);
        if (document.Review is { } review)
        {
            if (document.Decision is null || review.ReviewedAtUtc == default ||
                review.Outcome is not ("confirmed" or "reconsider" or "escalate") ||
                string.IsNullOrWhiteSpace(review.Notes) || review.Notes.Trim().Length > 300 || HasControlCharacters(review.Notes))
                throw new ArgumentException("Для записи проверки нужны решение, дата, результат и пояснение до 300 символов.");
        }
    }

    /// <summary>Preserves a decision when an unrelated option is removed. Editing the chosen option requires a new decision.</summary>
    public static ResponseDecision? AfterOptionRemoved(ResponseDecision? decision, int removedIndex)
    {
        if (removedIndex < 0) throw new ArgumentOutOfRangeException(nameof(removedIndex));
        if (decision is null || decision.OptionIndex == removedIndex) return null;
        return decision.OptionIndex > removedIndex ? decision with { OptionIndex = decision.OptionIndex - 1 } : decision;
    }

    /// <summary>Lists missing manual prerequisites for each proposed response.</summary>
    public static IReadOnlyList<ResponseReadiness> Readiness(IReadOnlyList<ResponseOption> options)
    {
        _ = Prioritize(options);
        return options.Select((option, index) =>
        {
            var missing = new List<string>();
            if (!option.Authorized) missing.Add("Полномочия");
            if (!option.RecoveryVerified) missing.Add("Восстановление");
            if (string.IsNullOrWhiteSpace(option.EvidenceReference)) missing.Add("Ссылка на доказательство");
            return new ResponseReadiness(index, missing);
        }).ToArray();
    }

    public static IReadOnlyList<ResponsePriority> Prioritize(IReadOnlyList<ResponseOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.Count is < 1 or > 8) throw new ArgumentException("Укажите 1–8 вариантов.", nameof(options));
        foreach (var option in options)
            if (option is null || option.Urgency is < 0 or > 3 || option.Disruption is < 0 or > 3)
                throw new ArgumentException("Срочность и влияние должны быть от 0 до 3.", nameof(options));
        return options.Select((option, index) => new ResponsePriority(index, option.Urgency, option.Disruption,
                option.Authorized && option.RecoveryVerified && !string.IsNullOrWhiteSpace(option.EvidenceReference)))
            .OrderByDescending(item => item.Ready)
            .ThenByDescending(item => item.Urgency)
            .ThenBy(item => item.Disruption)
            .ThenBy(item => item.OptionIndex).ToArray();
    }

    // Keep manually entered fields on a single line when exported to a report.
    private static bool HasControlCharacters(string value) => value.Any(char.IsControl) ||
        AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(value) ||
        value.Contains('\u0085') || value.Contains('\u2028') || value.Contains('\u2029');
    public static string Summarize(string incident, IReadOnlyList<ResponseOption> options, ResponseDecision? decision = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(incident) || incident.Trim().Length > 120 || HasControlCharacters(incident) || options.Count is < 1 or > 8)
            throw new ArgumentException("Укажите название инцидента и от 1 до 8 вариантов.");
        var priorities = Prioritize(options);
        var lines = new List<string> { "NEMESIS · " + incident.Trim() };
        foreach (var option in options)
        {
            if (option is null || new[] { option.Asset, option.OwnershipBasis, option.Action, option.Impact, option.Rollback, option.Owner }
                .Any(value => string.IsNullOrWhiteSpace(value) || value.Trim().Length > 300 || HasControlCharacters(value)))
                throw new ArgumentException("Для каждого варианта заполните объект, основание, действие, влияние, откат и ответственного (до 300 символов).");
            if (option.EvidenceReference is { } evidence && (string.IsNullOrWhiteSpace(evidence) || evidence.Trim().Length > 300 || HasControlCharacters(evidence)))
                throw new ArgumentException("Ссылка на доказательство должна содержать до 300 символов.");
            var readiness = !option.Authorized ? "Нет подтверждения полномочий" :
                !option.RecoveryVerified ? "Восстановление не проверено" :
                string.IsNullOrWhiteSpace(option.EvidenceReference) ? "Нет ссылки на доказательство" : "Готово к отдельному решению ответственного";
            lines.Add($"Объект: {option.Asset.Trim()}\nОснование: {option.OwnershipBasis.Trim()}\nВариант: {option.Action.Trim()}\nВлияние: {option.Impact.Trim()}\nОткат: {option.Rollback.Trim()}\nОтветственный: {option.Owner.Trim()}\nИсточник: {option.EvidenceReference?.Trim() ?? "не указан"}\n{readiness}");
        }
        lines.Add("Порядок рассмотрения по ручным оценкам (готовность, срочность по убыванию, влияние по возрастанию): " +
            string.Join(", ", priorities.Select(item => $"№{item.OptionIndex + 1} ({item.Urgency}/{item.Disruption})")) +
            ". 0 — не оценено, 3 — максимум.");
        if (decision is not null)
        {
            if (decision.OptionIndex < 0 || decision.OptionIndex >= options.Count ||
                !options[decision.OptionIndex].Authorized || !options[decision.OptionIndex].RecoveryVerified ||
                string.IsNullOrWhiteSpace(options[decision.OptionIndex].EvidenceReference) ||
                string.IsNullOrWhiteSpace(decision.Rationale) || decision.Rationale.Trim().Length > 300 || HasControlCharacters(decision.Rationale))
                throw new ArgumentException("Для решения выберите вариант с подтверждёнными полномочиями, восстановлением и ссылкой на доказательство. Укажите основание до 300 символов.", nameof(decision));
            if (decision.ReviewAtUtc is { } review && review == default) throw new ArgumentException("Укажите корректный срок проверки.", nameof(decision));
            lines.Add($"Ручной выбор: №{decision.OptionIndex + 1}. Основание: {decision.Rationale.Trim()}. Повторная проверка UTC: {decision.ReviewAtUtc?.ToUniversalTime().ToString("O") ?? "не назначена"}");
        }
        lines.Add("Ручные сведения. Действия не выполнялись, полномочия независимо не проверены.");
        var summary = string.Join("\n\n", lines);
        if (summary.Length > 4000) throw new ArgumentException("Сводка превышает лимит 4000 символов.");
        return summary;
    }
}
