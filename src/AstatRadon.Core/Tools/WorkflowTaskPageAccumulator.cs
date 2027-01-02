using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class WorkflowTaskFields
{
    // Reject malformed analysis inputs before treating a missing deadline as unscheduled.
    public static bool IsValid(JsonElement task)
    {
        if (task.ValueKind != JsonValueKind.Object || !Diagnostics.UniqueJsonFields.AreUnique(task) ||
            !task.TryGetProperty("status", out var status) || status.ValueKind != JsonValueKind.String ||
            status.GetString() is not ("open" or "in_progress" or "done" or "cancelled") ||
            !task.TryGetProperty("requiresIndependentReview", out var review) ||
            review.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
            !task.TryGetProperty("reviewDecision", out var decision) ||
            decision.ValueKind is not (JsonValueKind.Null or JsonValueKind.String) ||
            (decision.ValueKind == JsonValueKind.String && decision.GetString() is not ("approved" or "rejected")) ||
            !task.TryGetProperty("dependsOn", out var parents) || parents.ValueKind != JsonValueKind.Array ||
            !task.TryGetProperty("dueAt", out var due) || due.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            return false;
        if (due.ValueKind == JsonValueKind.String)
        {
            var text = due.GetString();
            if (text is null || !(text.EndsWith("Z", StringComparison.Ordinal) ||
                (text.Length >= 6 && (text[^6] == '+' || text[^6] == '-') && text[^3] == ':')) ||
                !due.TryGetDateTimeOffset(out _)) return false;
        }
        var seen = new HashSet<Guid>();
        foreach (var parent in parents.EnumerateArray())
            if (parent.ValueKind != JsonValueKind.String || !parent.TryGetGuid(out var id) ||
                id == Guid.Empty || !seen.Add(id)) return false;
        return true;
    }
}

/// <summary>Collects task pages while detecting repeated identifiers from a changing result set.</summary>
public sealed class WorkflowTaskPageAccumulator<T>(Func<T, Guid> getId, int maximum = 5000)
{
    private readonly HashSet<Guid> ids = new();
    private readonly List<T> items = new();
    public IReadOnlyList<T> Items => items;
    public bool MayHaveMore { get; private set; } = true;
    public bool HasDuplicates { get; private set; }
    public bool LimitReached { get; private set; }

    public void AddPage(IReadOnlyList<T> page, int pageSize = 200)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (maximum < 1 || pageSize < 1 || page.Count > pageSize || !MayHaveMore || items.Count >= maximum)
            throw new InvalidOperationException("Недопустимая страница задач.");
        // Validate the entire page before changing the accumulated result.
        var identified = page.Select(item => (Item: item, Id: getId(item))).ToArray();
        if (identified.Any(entry => entry.Id == Guid.Empty))
            throw new InvalidDataException("Пустой идентификатор задачи.");
        foreach (var (item, id) in identified)
        {
            if (ids.Contains(id)) { HasDuplicates = true; continue; }
            if (items.Count == maximum) { LimitReached = true; continue; }
            ids.Add(id);
            items.Add(item);
        }
        LimitReached |= items.Count == maximum && page.Count == pageSize;
        MayHaveMore = HasDuplicates || LimitReached || page.Count == pageSize;
    }
}
