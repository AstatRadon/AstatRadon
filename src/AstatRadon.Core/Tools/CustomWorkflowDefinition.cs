namespace AstatRadon.Core.Tools;

public sealed record CustomWorkflowStep(string? Title, string? Description, int Priority,
    int[]? DependsOn, bool RequiresIndependentReview);

public static class CustomWorkflowDefinition
{
    public const int MaximumJsonBytes = 100_000;

    public static CustomWorkflowStep[] Import(ReadOnlySpan<byte> json) => Read(json, false);

    public static CustomWorkflowStep[] ImportDraft(ReadOnlySpan<byte> json) => Read(json, true);

    private static CustomWorkflowStep[] Read(ReadOnlySpan<byte> json, bool draft)
    {
        if (json.Length is < 1 or > MaximumJsonBytes)
            throw new InvalidDataException("Размер JSON процесса должен быть от 1 до 100 000 байт.");
        using var document = System.Text.Json.JsonDocument.Parse(json.ToArray(),
            new System.Text.Json.JsonDocumentOptions { MaxDepth = 8 });
        if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(document.RootElement))
            throw new InvalidDataException("JSON процесса содержит повторяющиеся поля.");
        var steps = System.Text.Json.JsonSerializer.Deserialize<CustomWorkflowStep[]>(json,
            new System.Text.Json.JsonSerializerOptions
            {
                MaxDepth = 8,
                UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
            });
        if (draft)
        {
            ValidateDraft(steps);
            return steps!;
        }
        var errors = Validate(steps);
        if (errors.Count != 0) throw new InvalidDataException(string.Join("\n", errors));
        return steps!;
    }

    public static byte[] Export(IReadOnlyList<CustomWorkflowStep> steps)
    {
        var errors = Validate(steps);
        if (errors.Count != 0) throw new InvalidDataException(string.Join("\n", errors));
        var json = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(steps,
            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        if (json.Length > MaximumJsonBytes) throw new InvalidDataException("JSON процесса превышает допустимый размер.");
        return json;
    }
    private static void ValidateDraft(IReadOnlyList<CustomWorkflowStep>? steps)
    {
        if (steps is null || steps.Count is < 2 or > 20)
            throw new InvalidDataException("Нужно от 2 до 20 шагов.");
        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            if (step is null || step.Title?.Length > 160 || step.Description?.Length > 2000 ||
                step.Title is { } title && (title.Any(char.IsControl) || AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(title)) ||
                step.Description is { } description && AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(description) ||
                step.Priority is < 1 or > 3 || step.DependsOn is not { } parents ||
                parents.Any(parent => parent < 0 || parent >= i) || parents.Distinct().Count() != parents.Length)
                throw new InvalidDataException($"Некорректный черновик шага {i + 1}.");
        }
    }

    public static byte[] ExportDraft(IReadOnlyList<CustomWorkflowStep> steps)
    {
        ValidateDraft(steps);
        var json = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(steps,
            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        if (json.Length > MaximumJsonBytes) throw new InvalidDataException("JSON процесса превышает допустимый размер.");
        return json;
    }

    public static bool TryDuplicate(IReadOnlyList<CustomWorkflowStep> steps, int index,
        out CustomWorkflowStep[] result)
    {
        result = steps.ToArray();
        if (steps.Count >= 20 || index < 0 || index >= steps.Count) return false;
        try { ValidateDraft(steps); }
        catch (InvalidDataException) { return false; }
        int inserted = index + 1;
        var copy = new List<CustomWorkflowStep>(steps.Count + 1);
        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            copy.Add(step with { DependsOn = step.DependsOn!.Select(p => p >= inserted ? p + 1 : p).ToArray() });
            if (i == index)
                copy.Add(step with { DependsOn = step.DependsOn!.ToArray() });
        }
        result = copy.ToArray();
        return true;
    }

    public static bool TryMove(IReadOnlyList<CustomWorkflowStep> steps, int from, int to,
        out CustomWorkflowStep[] result)
    {
        result = steps.ToArray();
        if (from < 0 || from >= steps.Count || to < 0 || to >= steps.Count ||
            steps.Count is < 2 or > 20) return false;
        for (int i = 0; i < steps.Count; i++)
            if (steps[i]?.DependsOn is not { } parents ||
                parents.Any(parent => parent < 0 || parent >= i) ||
                parents.Distinct().Count() != parents.Length) return false;
        var order = Enumerable.Range(0, steps.Count).ToList();
        order.RemoveAt(from);
        order.Insert(to, from);
        var positions = new int[steps.Count];
        for (int i = 0; i < order.Count; i++) positions[order[i]] = i;
        var moved = order.Select(old => steps[old] with
        {
            DependsOn = steps[old].DependsOn!.Select(parent => positions[parent]).Order().ToArray()
        }).ToArray();
        if (moved.Where((step, index) => step.DependsOn!.Any(parent => parent >= index)).Any())
            return false;
        result = moved;
        return true;
    }

    public static bool IsValid(IReadOnlyList<CustomWorkflowStep>? steps) => Validate(steps).Count == 0;

    // Dependencies refer to earlier steps, making cycles impossible by construction.
    public static IReadOnlyList<string> Validate(IReadOnlyList<CustomWorkflowStep>? steps)
    {
        var errors = new List<string>();
        if (steps is null || steps.Count is < 2 or > 20)
        {
            errors.Add("Нужно от 2 до 20 шагов.");
            return errors;
        }
        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            string prefix = $"Шаг {i + 1} · ";
            if (step is null) { errors.Add(prefix + "пустой шаг."); continue; }
            if (string.IsNullOrWhiteSpace(step.Title) || step.Title.Trim().Length is < 3 or > 160)
                errors.Add(prefix + "название должно содержать 3–160 символов.");
            else if (step.Title.Any(char.IsControl) || step.Title.Contains('\u2028') || step.Title.Contains('\u2029') || AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(step.Title))
                errors.Add(prefix + "название не должно содержать управляющие символы.");
            if (string.IsNullOrWhiteSpace(step.Description) || step.Description.Trim().Length is < 8 or > 2000)
                errors.Add(prefix + "описание должно содержать 8–2000 символов.");
            else if (AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(step.Description))
                errors.Add(prefix + "описание содержит недопустимые управляющие символы.");
            if (step.Priority is < 1 or > 3) errors.Add(prefix + "выберите приоритет.");
            if (step.DependsOn is null || step.DependsOn.Any(parent => parent < 0 || parent >= i) ||
                step.DependsOn.Distinct().Count() != step.DependsOn.Length)
                errors.Add(prefix + "зависимости должны ссылаться на разные предыдущие шаги.");
        }
        return errors;
    }
}
