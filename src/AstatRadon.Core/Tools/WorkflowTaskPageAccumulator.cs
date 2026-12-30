namespace AstatRadon.Core.Tools;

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
