using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record VaultKeyEntry(string KeyId, bool Configured, bool Active, int FileCount);
public sealed record VaultKeyRecoveryCheck(string KeyId, int BackupFiles, bool AvailableForRecovery);
public sealed record VaultKeyCountChange(string KeyId, int? EarlierCount, int? LaterCount);

public sealed record VaultKeyUsage(string ActiveKeyId, IReadOnlyList<VaultKeyEntry> Keys)
{
    public static IReadOnlyList<VaultKeyCountChange> CompareInventories(JsonElement earlier, JsonElement later)
    {
        static VaultKeyUsage ReadExport(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("format", out var format) ||
                format.ValueKind != JsonValueKind.String || format.GetString() != "astatradon-black-vault-key-usage-v1")
                throw new InvalidDataException("Ожидается экспорт сводки ключей Black Vault.");
            return Parse(root);
        }
        var first = ReadExport(earlier).Keys.ToDictionary(k => k.KeyId, k => k.FileCount, StringComparer.Ordinal);
        var second = ReadExport(later).Keys.ToDictionary(k => k.KeyId, k => k.FileCount, StringComparer.Ordinal);
        return first.Keys.Concat(second.Keys).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)
            .Select(id => new VaultKeyCountChange(id, first.TryGetValue(id, out var a) ? a : null,
                second.TryGetValue(id, out var b) ? b : null))
            .Where(change => change.EarlierCount != change.LaterCount).ToArray();
    }

    // Compare a previously exported inventory against the current configuration.
    // The inventory describes one database snapshot, not every backup.
    public IReadOnlyList<VaultKeyRecoveryCheck> CheckRecoveryInventory(JsonElement exported)
    {
        if (exported.ValueKind != JsonValueKind.Object ||
            !exported.TryGetProperty("format", out var format) || format.ValueKind != JsonValueKind.String ||
            format.GetString() != "astatradon-black-vault-key-usage-v1")
            throw new InvalidDataException("Ожидается экспорт сводки ключей Black Vault.");
        var historical = Parse(exported);
        var available = Keys.Where(k => k.Configured).Select(k => k.KeyId).ToHashSet(StringComparer.Ordinal);
        return historical.Keys.Where(k => k.FileCount > 0).OrderBy(k => k.KeyId, StringComparer.Ordinal)
            .Select(k => new VaultKeyRecoveryCheck(k.KeyId, k.FileCount, available.Contains(k.KeyId))).ToArray();
    }

    public string Export(DateTimeOffset observedAt)
    {
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-black-vault-key-usage-v1",
            observedAtUtc = observedAt.ToUniversalTime(),
            activeKeyId = ActiveKeyId,
            keys = Keys.OrderBy(k => k.KeyId, StringComparer.Ordinal).Select(k => new
            {
                keyId = k.KeyId, configured = k.Configured, active = k.Active,
                fileCount = k.FileCount, retirementStatus = RetirementStatus(k)
            }),
            limitation = "Counts describe the current database only. Verify backups and recovery before retiring any key."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static VaultKeyUsage Parse(JsonElement root)
    {
        static bool ValidId(string? id) => id is { Length: >= 1 and <= 32 } &&
            id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-');
        if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
            !root.TryGetProperty("activeKeyId", out var activeNode) ||
            activeNode.ValueKind != JsonValueKind.String || !ValidId(activeNode.GetString()) ||
            !root.TryGetProperty("keys", out var keys) || keys.ValueKind != JsonValueKind.Array || keys.GetArrayLength() > 1024)
            throw new InvalidDataException("Некорректная сводка ключей Black Vault.");
        var activeId = activeNode.GetString()!;
        var entries = new List<VaultKeyEntry>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in keys.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("keyId", out var id) ||
                id.ValueKind != JsonValueKind.String || !ValidId(id.GetString()) || !ids.Add(id.GetString()!) ||
                !item.TryGetProperty("configured", out var configured) || configured.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                !item.TryGetProperty("active", out var active) || active.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                !item.TryGetProperty("fileCount", out var count) || count.ValueKind != JsonValueKind.Number ||
                !count.TryGetInt32(out int n) || n < 0 ||
                active.GetBoolean() != (id.GetString() == activeId) || (active.GetBoolean() && !configured.GetBoolean()))
                throw new InvalidDataException("Некорректная запись использования ключа.");
            entries.Add(new(id.GetString()!, configured.GetBoolean(), active.GetBoolean(), n));
        }
        if (!ids.Contains(activeId)) throw new InvalidDataException("Активный ключ отсутствует в сводке.");
        return new(activeId, entries);
    }

    // A zero live count cannot establish that backups no longer need this key.
    public string RetirementStatus(VaultKeyEntry key) => key.Active ? "Активный ключ" :
        key.FileCount > 0 ? "Есть файлы с этим ключом" :
        "Нет ссылок в текущей базе. Проверьте резервные копии перед выводом ключа.";
}
