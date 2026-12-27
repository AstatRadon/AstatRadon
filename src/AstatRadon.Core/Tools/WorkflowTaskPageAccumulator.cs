namespace AstatRadon.Core.Tools;

/// <summary>Collects task pages while detecting repeated identifiers from a changing result set.</summary>
public sealed class WorkflowTaskPageAccumulator<T>(Func<T, Guid> getId, int maximum = 5000)
{
    private readonly HashSet<Guid> ids = new();
    private readonly List<T> items = new();
    public IReadOnlyList<T> Items => items;
    public bool MayHaveMore { get; private set; } = true;
    public bool HasDuplicates { get; private set; }

    public void AddPage(IReadOnlyList<T> page, int pageSize = 200)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (maximum < 1 || pageSize < 1 || page.Count > pageSize || !MayHaveMore || items.Count >= maximum)
            throw new InvalidOperationException("Недопустимая страница задач.");
        foreach (var item in page)
        {
            if (!ids.Add(getId(item))) { HasDuplicates = true; continue; }
            if (items.Count < maximum) items.Add(item);
        }
        MayHaveMore = HasDuplicates || page.Count == pageSize || ids.Count > maximum;
    }
}
