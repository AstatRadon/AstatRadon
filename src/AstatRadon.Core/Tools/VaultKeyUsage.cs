using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record VaultKeyEntry(string KeyId, bool Configured, bool Active, int FileCount);
public sealed record VaultKeyRecoveryCheck(string KeyId, int BackupFiles, bool AvailableForRecovery);
public sealed record VaultKeyCountChange(string KeyId, int? EarlierCount, int? LaterCount);
public sealed record VaultKeyRetirementAssessment(string KeyId, string Status);
public sealed record VaultBackupKeyCoverage(string KeyId, int InventoriesReferencingKey, long FileReferences, bool Configured);

public sealed record VaultKeyUsage(string ActiveKeyId, IReadOnlyList<VaultKeyEntry> Keys)
{
    private static DateTimeOffset ReadExportTime(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
            !root.TryGetProperty("format", out var format) || format.ValueKind != JsonValueKind.String ||
            format.GetString() != "astatradon-black-vault-key-usage-v1" ||
            !root.TryGetProperty("observedAtUtc", out var time) || time.ValueKind != JsonValueKind.String ||
            !time.TryGetDateTimeOffset(out var observed) || observed == default || observed.Offset != TimeSpan.Zero)
            throw new InvalidDataException("Сводка должна содержать формат Black Vault и время UTC.");
        return observed;
    }
    // Inventories may overlap. Counts are references across snapshots, not unique files.
    public IReadOnlyList<VaultBackupKeyCoverage> AssessBackupSet(IEnumerable<JsonElement> inventories)
    {
        ArgumentNullException.ThrowIfNull(inventories);
        var selected = inventories.Take(33).ToArray();
        if (selected.Length is < 1 or > 32) throw new ArgumentException("Выберите от 1 до 32 сводок.");
        var fingerprints = new HashSet<string>(StringComparer.Ordinal);
        var parsed = selected.Select(root =>
        {
            var observed = ReadExportTime(root);
            var inventory = Parse(root);
            // Compare inventory content independently of JSON property and key order.
            var normalized = JsonSerializer.Serialize(new
            {
                observedAtUtc = observed.ToUniversalTime(),
                inventory.ActiveKeyId,
                keys = inventory.Keys.OrderBy(k => k.KeyId, StringComparer.Ordinal)
            });
            var fingerprint = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(normalized)));
            if (!fingerprints.Add(fingerprint))
                throw new InvalidDataException("Одна и та же сводка резервной копии выбрана повторно.");
            return Parse(root);
        }).ToArray();
        var configured = Keys.Where(k => k.Configured).Select(k => k.KeyId).ToHashSet(StringComparer.Ordinal);
        return parsed.SelectMany(p => p.Keys.Where(k => k.FileCount > 0)).GroupBy(k => k.KeyId, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new VaultBackupKeyCoverage(g.Key, g.Count(), g.Sum(k => (long)k.FileCount), configured.Contains(g.Key))).ToArray();
    }

    // Inventories alone cannot authorize key removal. A missing backup inventory is unknown.
    public VaultKeyRetirementAssessment AssessRetirement(string keyId, JsonElement? backupInventory)
    {
        var key = Keys.SingleOrDefault(k => k.KeyId == keyId)
            ?? throw new ArgumentException("Ключ отсутствует в текущей сводке.");
        if (key.Active) return new(keyId, "active");
        if (key.FileCount > 0) return new(keyId, "live_files");
        if (backupInventory is null) return new(keyId, "backup_inventory_required");
        var historical = backupInventory.Value;
        ReadExportTime(historical);
        if (historical.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(historical) ||
            !historical.TryGetProperty("format", out var format) ||
            format.ValueKind != JsonValueKind.String || format.GetString() != "astatradon-black-vault-key-usage-v1")
            throw new InvalidDataException("Ожидается экспорт сводки ключей Black Vault.");
        var backup = Parse(historical);
        if (backup.Keys.Any(k => k.KeyId == keyId && k.FileCount > 0))
            return new(keyId, "backup_references");
        return new(keyId, "independent_recovery_check_required");
    }
    public static IReadOnlyList<VaultKeyCountChange> CompareInventories(JsonElement earlier, JsonElement later)
    {
        if (ReadExportTime(earlier) > ReadExportTime(later))
            throw new InvalidDataException("Ранняя сводка содержит более позднее время UTC.");
        static VaultKeyUsage ReadExport(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) || !root.TryGetProperty("format", out var format) ||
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
        ReadExportTime(exported);
        if (exported.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(exported) ||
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
