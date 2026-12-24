using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

/// <summary>Verifies the exported Black Vault custody chain without trusting the server's verification flag.</summary>
public static class CustodyExportVerifier
{
    public static bool Verify(JsonElement export, out string message)
    {
        message = "Некорректный формат экспорта.";
        try
        {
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
                var timestamp = item.GetProperty("occurredAt").GetDateTimeOffset().ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
                var canonical = string.Join('\n', previous, material.ToString("N"), sequence.ToString(CultureInfo.InvariantCulture),
                    item.GetProperty("action").GetString(), item.GetProperty("actorId").GetGuid().ToString("N"),
                    timestamp, item.GetProperty("detail").GetString());
                var expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
                var actual = item.GetProperty("eventHash").GetString() ?? "";
                if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(actual)))
                { message = $"Не совпадает SHA-256 события {sequence}."; return false; }
                previous = actual;
            }
            message = $"Проверено событий {sequence}. Конечный SHA-256 {previous}. Подпись и источник не подтверждены.";
            return true;
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException or JsonException or OverflowException)
        { return false; }
    }
}
