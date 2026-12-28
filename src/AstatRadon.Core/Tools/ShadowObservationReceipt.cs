using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ShadowObservationReceipt(DateTimeOffset ObservedAt, string ChangeKind, string ContentHash)
{
    public static ShadowObservationReceipt Parse(JsonElement result)
    {
        if (result.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(result) ||
            !result.TryGetProperty("observedAt", out var time) || time.ValueKind != JsonValueKind.String ||
            !time.TryGetDateTimeOffset(out var observed) ||
            !result.TryGetProperty("contentHash", out var hash) || hash.ValueKind != JsonValueKind.String ||
            hash.GetString() is not { Length: 64 } digest || !digest.All(Uri.IsHexDigit) ||
            !result.TryGetProperty("changeKind", out var kind) || kind.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(kind.GetString()))
            throw new InvalidDataException("Сервер вернул неполный снимок SHADOW.");
        return new(observed.ToUniversalTime(), kind.GetString()!, digest.ToUpperInvariant());
    }
}
