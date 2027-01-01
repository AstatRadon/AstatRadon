using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ShadowObservationReceipt(DateTimeOffset ObservedAt, string ChangeKind, string ContentHash)
{
    public static ShadowObservationReceipt ParseForTarget(JsonElement result, string domain, string recordType)
    {
        if (recordType is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT") || string.IsNullOrWhiteSpace(domain))
            throw new ArgumentException("Invalid SHADOW target.");
        var receipt = Parse(result);
        if (!result.TryGetProperty("domain", out var target) || target.ValueKind != JsonValueKind.String ||
            !string.Equals(target.GetString(), domain.Trim().TrimEnd('.'), StringComparison.OrdinalIgnoreCase) ||
            ((recordType == "CT" && (!result.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array || result.TryGetProperty("type", out _))) ||
            (recordType != "CT" && (!result.TryGetProperty("type", out var type) ||
                type.ValueKind != JsonValueKind.String || !string.Equals(type.GetString(), recordType, StringComparison.OrdinalIgnoreCase)))))
            throw new InvalidDataException("Сервер вернул неполный снимок SHADOW.");
        return receipt;
    }

    public static ShadowObservationReceipt Parse(JsonElement result)
    {
        if (result.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(result) ||
            !result.TryGetProperty("observedAt", out var time) || time.ValueKind != JsonValueKind.String ||
            !time.TryGetDateTimeOffset(out var observed) || observed == default ||
            !result.TryGetProperty("contentHash", out var hash) || hash.ValueKind != JsonValueKind.String ||
            hash.GetString() is not { Length: 64 } digest || !digest.All(Uri.IsHexDigit) ||
            !result.TryGetProperty("changeKind", out var kind) || kind.ValueKind != JsonValueKind.String ||
            kind.GetString() is not ("baseline" or "unchanged" or "changed"))
            throw new InvalidDataException("Сервер вернул неполный снимок SHADOW.");
        return new(observed.ToUniversalTime(), kind.GetString()!, digest.ToUpperInvariant());
    }
}
