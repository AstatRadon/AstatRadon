using System.Text.Json;
using System.Text.RegularExpressions;
using AstatRadon.Core.Tools;

namespace AstatRadon.Server;

public static class ShadowCertificateResponse
{
    public sealed record Certificate(string? id, string? issuer, string? loggedAt,
        string? notBefore, string? notAfter, string[] names);

    public static bool TryRead(JsonElement root, string domain, out Certificate[] records)
    {
        records = Array.Empty<Certificate>();
        if (root.ValueKind != JsonValueKind.Array || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root))
            return false;
        var result = new List<Certificate>();
        foreach (var item in root.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) return false;
            var rawNames = CertificateTransparencyFields.Read(item, "name_value");
            if (string.IsNullOrWhiteSpace(rawNames)) return false;
            var names = rawNames.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.TrimStart('*', '.').TrimEnd('.').ToLowerInvariant())
                .Where(name => name.Length <= 253 && (name == domain || name.EndsWith("." + domain, StringComparison.Ordinal)) &&
                    name.Split('.').All(label => label.Length is > 0 and <= 63 &&
                        Regex.IsMatch(label, "^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", RegexOptions.CultureInvariant)))
                .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).Take(20).ToArray();
            if (names.Length == 0) continue;
            var id = CertificateTransparencyFields.Read(item, "id");
            if (string.IsNullOrWhiteSpace(id) || id.Length > 32 || !id.All(char.IsAsciiDigit)) return false;
            static string? Field(JsonElement row, string key)
            {
                var value = CertificateTransparencyFields.Read(row, key);
                return value is null ? null : new string(value.Where(c => !char.IsControl(c)).Take(240).ToArray());
            }
            result.Add(new(id, Field(item, "issuer_name"), Field(item, "entry_timestamp"),
                Field(item, "not_before"), Field(item, "not_after"), names));
        }
        records = result.OrderBy(x => x.id, StringComparer.Ordinal).ThenBy(x => x.loggedAt, StringComparer.Ordinal)
            .Take(50).ToArray();
        return true;
    }
}
