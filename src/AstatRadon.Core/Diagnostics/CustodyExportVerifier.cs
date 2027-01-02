using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

/// <summary>Verifies the exported Black Vault custody chain without trusting the server's verification flag.</summary>
public static class CustodyExportVerifier
{
    public const int MaximumExportBytes = 8_000_000;

    // Both exports must be internally consistent. Prefix agreement does not authenticate either export.
    public static bool CompareHistory(JsonElement earlier, JsonElement later, Guid material, out string message)
    {
        if (!VerifyForMaterial(earlier, material, null, out message) ||
            !VerifyForMaterial(later, material, null, out message)) return false;
        // The operation identifier is export metadata, not part of the event hash.
        // Reject inconsistent metadata even when both event chains are valid.
        if (!TryOperation(earlier, out var firstOperation) || !TryOperation(later, out var secondOperation) ||
            firstOperation != secondOperation)
        { message = "Идентификаторы операций в экспортах отсутствуют, некорректны или различаются."; return false; }
        var first = earlier.GetProperty("events");
        var second = later.GetProperty("events");
        if (first.GetArrayLength() > second.GetArrayLength())
        { message = "Поздняя цепочка короче исходной."; return false; }
        for (int i = 0; i < first.GetArrayLength(); i++)
        {
            if (!string.Equals(first[i].GetProperty("eventHash").GetString(),
                second[i].GetProperty("eventHash").GetString(), StringComparison.Ordinal))
            { message = $"Цепочки расходятся на событии {i + 1}."; return false; }
        }
        message = $"Общий префикс: {first.GetArrayLength()} событий. Добавлено: {second.GetArrayLength() - first.GetArrayLength()}. Источник экспортов не подтверждён.";
        return true;
    }

    // Bind both exports to the operation currently displayed in Desktop.
    public static bool CompareForOperation(JsonElement earlier, JsonElement later, Guid material, Guid operation, out string message)
    {
        message = "Экспорты не привязаны к выбранной операции.";
        if (operation == Guid.Empty || earlier.ValueKind != JsonValueKind.Object || later.ValueKind != JsonValueKind.Object ||
            !TryOperation(earlier, out var first) || !TryOperation(later, out var second) ||
            first != operation || second != operation) return false;
        return CompareHistory(earlier, later, material, out message);
    }
    private static bool TryOperation(JsonElement export, out Guid? operation)
    {
        operation = null;
        if (!export.TryGetProperty("operationId", out var value)) return true;
        if (value.ValueKind != JsonValueKind.String || !value.TryGetGuid(out var id) || id == Guid.Empty) return false;
        operation = id;
        return true;
    }

    public static bool Verify(JsonElement export, out string message) => Verify(export, null, out message);

    public static bool VerifyForMaterial(JsonElement export, Guid expectedMaterial, string? expectedFinalHash, out string message)
    {
        message = "Экспорт относится к другому материалу или идентификатор не указан.";
        try
        {
            if (expectedMaterial == Guid.Empty || export.GetProperty("materialId").GetGuid() != expectedMaterial) return false;
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException)
        { return false; }
        return Verify(export, expectedFinalHash, out message);
    }

    // An independently recorded terminal hash can detect truncation or a rewritten chain.
    public static bool Verify(JsonElement export, string? expectedFinalHash, out string message)
    {
        message = "Некорректный формат экспорта.";
        try
        {
            if (!UniqueJsonFields.AreUnique(export)) return false;
            if (export.GetProperty("format").GetString() != "astatradon-black-vault-custody-v1") return false;
            var material = export.GetProperty("materialId").GetGuid();
            var events = export.GetProperty("events");
            if (material == Guid.Empty || events.ValueKind != JsonValueKind.Array || events.GetArrayLength() is < 1 or > 10000) return false;
            var previous = new string('0', 64);
            int sequence = 0;
            foreach (var item in events.EnumerateArray())
            {
                sequence++;
                if (item.GetProperty("sequence").GetInt32() != sequence ||
                    item.GetProperty("previousHash").GetString() != previous)
                { message = $"Нарушена последовательность события {sequence}."; return false; }
                var occurredAt = item.GetProperty("occurredAt").GetDateTimeOffset();
                var actor = item.GetProperty("actorId").GetGuid();
                var action = item.GetProperty("action").GetString();
                var detail = item.GetProperty("detail").GetString();
                if (occurredAt == default || actor == Guid.Empty || string.IsNullOrWhiteSpace(action) || detail is null)
                { message = $"Неполные поля события {sequence}."; return false; }
                var timestamp = occurredAt.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
                var canonical = string.Join('\n', previous, material.ToString("N"), sequence.ToString(CultureInfo.InvariantCulture),
                    action, actor.ToString("N"),
                    timestamp, detail);
                var expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
                var actual = item.GetProperty("eventHash").GetString() ?? "";
                if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(actual)))
                { message = $"Не совпадает SHA-256 события {sequence}."; return false; }
                previous = actual;
            }
            if (expectedFinalHash is not null)
            {
                if (expectedFinalHash.Length != 64 || !expectedFinalHash.All(Uri.IsHexDigit) ||
                    !string.Equals(previous, expectedFinalHash, StringComparison.OrdinalIgnoreCase))
                { message = "Конечный SHA-256 не совпадает с доверенной контрольной суммой или имеет неверный формат."; return false; }
                message = $"Проверено событий {sequence}. Конечный SHA-256 совпадает с указанной контрольной суммой.";
                return true;
            }
            message = $"Проверено событий {sequence}. Конечный SHA-256 {previous}. Подпись и источник не подтверждены.";
            return true;
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException or JsonException or OverflowException)
        { return false; }
    }
}
