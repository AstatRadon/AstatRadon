using System.Security.Cryptography;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class VaultDownload
{
    public const int MaximumBytes = 1_572_864;

    public static byte[] Decode(JsonElement response, Guid operationId, Guid materialId, string? listedSha256)
    {
        if (operationId == Guid.Empty || materialId == Guid.Empty || response.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response) ||
            !response.TryGetProperty("operationId", out var operation) || operation.ValueKind != JsonValueKind.String ||
            !operation.TryGetGuid(out var receivedOperation) || receivedOperation != operationId ||
            !response.TryGetProperty("materialId", out var id) || id.ValueKind != JsonValueKind.String ||
            !id.TryGetGuid(out var receivedId) || receivedId != materialId ||
            !response.TryGetProperty("bytes", out var size) || size.ValueKind != JsonValueKind.Number ||
            !size.TryGetInt32(out var length) || length is <= 0 or > MaximumBytes ||
            !response.TryGetProperty("sha256", out var digest) || digest.ValueKind != JsonValueKind.String ||
            !response.TryGetProperty("contentBase64", out var content) || content.ValueKind != JsonValueKind.String)
            throw new InvalidDataException("Ответ вложения не соответствует выбранному материалу.");

        var hash = digest.GetString();
        var encoded = content.GetString();
        if (hash is null || hash.Length != 64 || !hash.All(Uri.IsHexDigit) ||
            (!string.IsNullOrEmpty(listedSha256) && !string.Equals(hash, listedSha256, StringComparison.OrdinalIgnoreCase)) ||
            encoded is null || encoded.Length != 4 * ((length + 2) / 3))
            throw new InvalidDataException("Размер или SHA-256 вложения не соответствует ожидаемому.");

        byte[] bytes;
        try { bytes = Convert.FromBase64String(encoded); }
        catch (FormatException ex) { throw new InvalidDataException("Некорректное содержимое вложения.", ex); }
        if (bytes.Length != length || !CryptographicOperations.FixedTimeEquals(SHA256.HashData(bytes), Convert.FromHexString(hash)))
        {
            CryptographicOperations.ZeroMemory(bytes);
            throw new InvalidDataException("Проверка SHA-256 вложения не пройдена.");
        }
        return bytes;
    }
}
