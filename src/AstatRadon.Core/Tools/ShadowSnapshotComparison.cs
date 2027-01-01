namespace AstatRadon.Core.Tools;

public sealed record ShadowDifference(IReadOnlyList<string> Added, IReadOnlyList<string> Removed, bool HashEqual);
public static class ShadowSnapshotComparison
{
    private sealed record CertificateRecord(
        [property: System.Text.Json.Serialization.JsonPropertyName("id")] string? Id,
        [property: System.Text.Json.Serialization.JsonPropertyName("issuer")] string? Issuer,
        [property: System.Text.Json.Serialization.JsonPropertyName("loggedAt")] string? LoggedAt,
        [property: System.Text.Json.Serialization.JsonPropertyName("notBefore")] string? NotBefore,
        [property: System.Text.Json.Serialization.JsonPropertyName("notAfter")] string? NotAfter,
        [property: System.Text.Json.Serialization.JsonPropertyName("names")] string[] Names);

    public sealed record CertificateValidity(string? Id, string? Issuer, DateTimeOffset? NotAfterUtc, string State);

    /// <summary>Classifies published CT entries by their recorded end dates, without asserting deployment.</summary>
    public static IReadOnlyList<CertificateValidity> AssessCertificateDates(IEnumerable<string> records, DateTimeOffset now, TimeSpan warningWindow)
    {
        ArgumentNullException.ThrowIfNull(records);
        if (warningWindow <= TimeSpan.Zero || warningWindow > TimeSpan.FromDays(365))
            throw new ArgumentOutOfRangeException(nameof(warningWindow));
        var result = new List<CertificateValidity>();
        foreach (var record in records)
        {
            if (result.Count >= 50) throw new ArgumentException("Слишком много записей CT.", nameof(records));
            var item = System.Text.Json.JsonSerializer.Deserialize<CertificateRecord>(record);
            if (item is null) throw new ArgumentException("Некорректная запись CT.", nameof(records));
            DateTimeOffset? end = null;
            // A missing offset must never be inferred from the host time zone.
            bool explicitOffset = item.NotAfter is { } raw &&
                (raw.EndsWith("Z", StringComparison.Ordinal) ||
                 (raw.Length >= 6 && raw[^6] is '+' or '-' && raw[^3] == ':' &&
                  char.IsAsciiDigit(raw[^5]) && char.IsAsciiDigit(raw[^4]) &&
                  char.IsAsciiDigit(raw[^2]) && char.IsAsciiDigit(raw[^1])));
            if (explicitOffset && DateTimeOffset.TryParse(item.NotAfter, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var parsed))
                end = parsed;
            var state = end is null ? "unknown" : end <= now ? "expired" :
                end.Value - now <= warningWindow ? "expiring" : "valid";
            result.Add(new(item.Id, item.Issuer, end, state));
        }
        return result;
    }

    /// <summary>Creates a reviewable lead from a verified stored CT snapshot.</summary>
    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest CreateCertificateLead(
        string domain, long snapshotId, DateTimeOffset observedAt, string hash,
        IReadOnlyList<string> records, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(domain) || domain.Length > 253 || snapshotId <= 0 ||
            !VerifyCertificateHash(records, hash))
            throw new ArgumentException("Нужен сохранённый CT-снимок с подтверждённым хешем.");
        var dates = AssessCertificateDates(records, now, TimeSpan.FromDays(30));
        var candidates = dates.Where(d => d.State is "expired" or "expiring").OrderBy(d => d.NotAfterUtc).ToArray();
        if (candidates.Length == 0) throw new ArgumentException("В снимке нет записей с истёкшим или близким сроком.");
        var details = string.Join("; ", candidates.Take(12).Select(d => $"{d.Id}: {d.NotAfterUtc:u} ({d.State})"));
        var summary = $"CT-снимок {snapshotId} для {domain}, наблюдение {observedAt.ToUniversalTime():O}, SHA-256 {hash}. " +
            $"Записи с истёкшим или близким сроком: {candidates.Length}. {details}. " +
            "Публикация CT не подтверждает установку сертификата. Требуется независимая проверка.";
        if (summary.Length > 4000) throw new ArgumentException("Сводка превышает допустимый размер.");
        return new("SHADOW · сроки сертификатов", "Certificate Transparency", $"SHADOW · CT #{snapshotId} · {domain}", summary, 1, "lead", null);
    }

    public sealed record SnapshotIntegrity(string Domain, string Type, string Hash, string State)
    {
        public long? SnapshotId { get; init; }
        public DateTimeOffset? ObservedAtUtc { get; init; }
    }

    public sealed record IntegrityTrend(string Domain, string Type, int Verified, int Mismatch,
        int Unavailable, int Invalid, DateTimeOffset? LatestObservationUtc);

    public static IReadOnlyList<IntegrityTrend> SummarizeIntegrity(IEnumerable<SnapshotIntegrity> results) =>
        results.GroupBy(x => (x.Domain, x.Type)).Select(group => new IntegrityTrend(group.Key.Domain, group.Key.Type,
            group.Count(x => x.State == "verified"), group.Count(x => x.State == "mismatch"),
            group.Count(x => x.State == "unavailable"), group.Count(x => x.State == "invalid"),
            group.Max(x => x.ObservedAtUtc))).OrderBy(x => x.Domain, StringComparer.Ordinal)
            .ThenBy(x => x.Type, StringComparer.Ordinal).ToArray();

    /// <summary>Checks stored snapshot contents against their recorded digest.</summary>
    public static SnapshotIntegrity AssessIntegrity(string domain, string type, string hash,
        IReadOnlyList<string> records, int? dnsStatus)
    {
        if (string.IsNullOrWhiteSpace(domain) || domain.Length > 253 || records.Count > 50)
            return new(domain, type, hash, "invalid");
        if (hash.Length != 64 || !hash.All(Uri.IsHexDigit)) return new(domain, type, hash, "invalid");
        if (type == "CT") return new(domain, type, hash, VerifyCertificateHash(records, hash) ? "verified" : "mismatch");
        if (type is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT")) return new(domain, type, hash, "invalid");
        if (!dnsStatus.HasValue) return new(domain, type, hash, "unavailable");
        return new(domain, type, hash, VerifyDnsHash(dnsStatus.Value, records, hash) ? "verified" : "mismatch");
    }

    public static string ExportIntegrityAudit(IEnumerable<SnapshotIntegrity> results, DateTimeOffset checkedAt)
    {
        var items = results.Take(1001).ToArray();
        if (items.Length > 1000) throw new ArgumentException("Предел проверки — 1000 снимков.");
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.shadow.integrity.v1",
            checkedAtUtc = checkedAt.ToUniversalTime(),
            snapshots = items,
            groups = SummarizeIntegrity(items),
            limitation = "Проверка хеша не удостоверяет источник и полноту истории."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    public static bool VerifyCertificateHash(IEnumerable<string> records, string expectedHash)
    {
        if (records is null || expectedHash is null || expectedHash.Length != 64 || !expectedHash.All(Uri.IsHexDigit)) return false;
        try
        {
            var parsed = new List<CertificateRecord>();
            foreach (var record in records)
            {
                if (parsed.Count >= 50 || string.IsNullOrWhiteSpace(record) || record.Length > 16384) return false;
                var item = System.Text.Json.JsonSerializer.Deserialize<CertificateRecord>(record);
                if (item?.Names is null || item.Names.Length > 20 || item.Names.Any(n => string.IsNullOrWhiteSpace(n) || n.Length > 253 || n.Any(char.IsControl))) return false;
                parsed.Add(item);
            }
            // PostgreSQL jsonb may reorder object properties. Restore the server's serialization order.
            var canonical = System.Text.Json.JsonSerializer.Serialize(parsed);
            var actual = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(canonical)));
            return string.Equals(actual, expectedHash, StringComparison.OrdinalIgnoreCase);
        }
        catch (System.Text.Json.JsonException) { return false; }
    }

    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest CreateCertificateChangeLead(
        string domain, long beforeId, long afterId, DateTimeOffset beforeTime, DateTimeOffset afterTime,
        string beforeHash, string afterHash, IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        if (string.IsNullOrWhiteSpace(domain) || domain.Length > 253 || beforeId <= 0 || afterId <= 0 ||
            beforeId == afterId || beforeTime >= afterTime ||
            !VerifyCertificateHash(before, beforeHash) || !VerifyCertificateHash(after, afterHash))
            throw new ArgumentException("Нужны два последовательных CT-снимка с подтверждёнными хешами.");
        // Compare canonical records so PostgreSQL jsonb property ordering does not create false changes.
        static string Canonical(string record) => System.Text.Json.JsonSerializer.Serialize(
            System.Text.Json.JsonSerializer.Deserialize<CertificateRecord>(record));
        var diff = Compare(domain, "CT", beforeHash, before.Select(Canonical), domain, "CT", afterHash, after.Select(Canonical));
        if (diff.HashEqual) throw new ArgumentException("Изменений CT не обнаружено.");
        var summary = $"CT · {domain}. Снимок #{beforeId} {beforeTime.ToUniversalTime():O}, SHA-256 {beforeHash}. " +
            $"Снимок #{afterId} {afterTime.ToUniversalTime():O}, SHA-256 {afterHash}. " +
            $"Добавлено записей: {diff.Added.Count}, удалено: {diff.Removed.Count}. " +
            "Публикации CT не подтверждают установку сертификатов. Требуется независимая проверка.";
        return new("SHADOW · изменение CT", "Certificate Transparency", $"SHADOW · {domain} · #{beforeId} → #{afterId}",
            summary, 1, "lead", null);
    }

    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest CreateDnsChangeLead(
        string domain, string type, long beforeId, long afterId, DateTimeOffset beforeTime, DateTimeOffset afterTime,
        string beforeHash, string afterHash, int beforeStatus, int afterStatus,
        IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        if (string.IsNullOrWhiteSpace(domain) || domain.Length > 253 ||
            type is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT") ||
            beforeId <= 0 || afterId <= 0 || beforeId == afterId || beforeTime >= afterTime ||
            !VerifyDnsHash(beforeStatus, before, beforeHash) || !VerifyDnsHash(afterStatus, after, afterHash))
            throw new ArgumentException("Нужны два последовательных DNS-снимка с подтверждёнными хешами.");
        var diff = Compare(domain, type, beforeHash, before, domain, type, afterHash, after, beforeStatus, afterStatus);
        if (diff.HashEqual) throw new ArgumentException("Изменений DNS не обнаружено.");
        var summary = $"DNS {type} · {domain}. Снимок #{beforeId} {beforeTime.ToUniversalTime():O}, SHA-256 {beforeHash}. " +
            $"Снимок #{afterId} {afterTime.ToUniversalTime():O}, SHA-256 {afterHash}. " +
            $"{DescribeDnsStatus(beforeStatus, afterStatus)}. Добавлено: {diff.Added.Count}, удалено: {diff.Removed.Count}. " +
            "Изменение публичного ответа не подтверждает инцидент. Требуется независимая проверка.";
        return new("SHADOW · изменение DNS", "Публичный DNS", $"SHADOW · {domain} · {type} · #{beforeId} → #{afterId}",
            summary, 1, "lead", null);
    }

    public static bool VerifyDnsHash(int status, IEnumerable<string> records, string expectedHash)
    {
        if (status is < 0 or > 15 || expectedHash is null || expectedHash.Length != 64 ||
            !expectedHash.All(Uri.IsHexDigit) || records is null) return false;
        var bounded = new List<string>();
        foreach (var record in records)
        {
            if (bounded.Count >= 50 || string.IsNullOrWhiteSpace(record) || record.Length > 1024 ||
                record.Any(char.IsControl)) return false;
            bounded.Add(record);
        }
        var canonical = status.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\n" + string.Join("\n", bounded);
        var actual = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(canonical)));
        return string.Equals(actual, expectedHash, StringComparison.OrdinalIgnoreCase);
    }

    public static string DescribeDnsStatus(int? before, int? after)
    {
        static string Name(int? value) => value switch
        {
            null => "не сохранён", 0 => "0 · NOERROR", 2 => "2 · SERVFAIL",
            3 => "3 · NXDOMAIN", 5 => "5 · REFUSED", _ => value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };
        return $"DNS RCODE: {Name(before)} → {Name(after)}";
    }

    public static string ExportJson(string domain, string type, string beforeHash, string afterHash,
        DateTimeOffset beforeTime, DateTimeOffset afterTime, ShadowDifference difference, int? beforeDnsStatus = null, int? afterDnsStatus = null,
        bool beforeHashVerified = false, bool afterHashVerified = false)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.shadow.comparison.v1",
            domain, type, before = new { observedAtUtc = beforeTime.ToUniversalTime(), contentHash = beforeHash, hashVerified = beforeHashVerified, dnsStatus = beforeDnsStatus },
            after = new { observedAtUtc = afterTime.ToUniversalTime(), contentHash = afterHash, hashVerified = afterHashVerified, dnsStatus = afterDnsStatus },
            difference
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    public static ShadowDifference Compare(string firstDomain, string firstType, string firstHash, IEnumerable<string> first,
        string secondDomain, string secondType, string secondHash, IEnumerable<string> second,
        int? firstDnsStatus = null, int? secondDnsStatus = null)
    {
        if (!string.Equals(firstDomain, secondDomain, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(firstType, secondType, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Снимки должны относиться к одному домену и типу.");
        var before = first.ToHashSet(StringComparer.Ordinal);
        var after = second.ToHashSet(StringComparer.Ordinal);
        var added = after.Except(before).Order(StringComparer.Ordinal).ToArray();
        var removed = before.Except(after).Order(StringComparer.Ordinal).ToArray();
        var hashEqual = string.Equals(firstHash, secondHash, StringComparison.OrdinalIgnoreCase);
        if (firstDnsStatus is < 0 or > 15 || secondDnsStatus is < 0 or > 15)
            throw new InvalidDataException("Недопустимый код ответа DNS.");
        if (hashEqual && firstDnsStatus.HasValue && secondDnsStatus.HasValue && firstDnsStatus != secondDnsStatus)
            throw new InvalidDataException("Одинаковые хеши сопровождаются разными кодами DNS. Проверьте снимки.");
        if (hashEqual && (added.Length != 0 || removed.Length != 0))
            throw new InvalidDataException("Одинаковые хеши сопровождаются различными записями. Проверьте снимки.");
        return new(added, removed, hashEqual);
    }
}
