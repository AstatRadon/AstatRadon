using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed class MatrixPageAccumulator
{
    public const int PageSize = 200;
    public const int MaximumPages = 50;
    private readonly Dictionary<Guid, JsonElement> entities = new();
    private readonly Dictionary<Guid, JsonElement> links = new();
    public IReadOnlyCollection<JsonElement> Entities => entities.Values;
    public IReadOnlyCollection<JsonElement> Links => links.Values;
    public int Pages { get; private set; }
    public bool HasMore { get; private set; } = true;
    public bool IsTruncated => HasMore && Pages >= MaximumPages;

    public void Add(JsonElement page)
    {
        if (!HasMore || Pages >= MaximumPages || page.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(page))
            throw new InvalidDataException("Некорректная страница матрицы.");
        static JsonElement[] Read(JsonElement root, string name, Dictionary<Guid, JsonElement> existing)
        {
            if (!root.TryGetProperty(name, out var array) || array.ValueKind != JsonValueKind.Array || array.GetArrayLength() > PageSize)
                throw new InvalidDataException("Некорректный список матрицы.");
            var result = array.EnumerateArray().Select(e => e.Clone()).ToArray();
            var ids = new HashSet<Guid>();
            foreach (var item in result)
                if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("id", out var id) ||
                    !id.TryGetGuid(out var key) || key == Guid.Empty || !ids.Add(key) || existing.ContainsKey(key))
                    throw new InvalidDataException("Матрица изменилась во время загрузки. Обновите данные.");
            return result;
        }
        var newEntities = Read(page, "entities", entities);
        var newLinks = Read(page, "links", links);
        foreach (var item in newEntities) entities.Add(item.GetProperty("id").GetGuid(), item);
        foreach (var item in newLinks) links.Add(item.GetProperty("id").GetGuid(), item);
        Pages++;
        HasMore = newEntities.Length == PageSize || newLinks.Length == PageSize;
    }
}
