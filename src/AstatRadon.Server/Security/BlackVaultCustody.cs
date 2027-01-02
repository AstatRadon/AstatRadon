using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Appends and verifies a per-material tamper-evident metadata history.</summary>
public static class BlackVaultCustody
{
    private const string Genesis = "0000000000000000000000000000000000000000000000000000000000000000";

    public static async Task AppendAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        Guid materialId,
        string action,
        Guid actorId,
        string detail,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken)
    {
        // Lock the material itself before reading the tail. This also serializes
        // the first concurrent events, when no custody row exists to lock yet.
        await using (var materialLock = new NpgsqlCommand(
            "SELECT id FROM astatradon.black_ops_operation_materials WHERE id=$1 FOR UPDATE",
            connection, transaction))
        {
            materialLock.Parameters.AddWithValue(materialId);
            if (await materialLock.ExecuteScalarAsync(cancellationToken) is not Guid)
                throw new InvalidOperationException("Custody material does not exist.");
        }

        // PostgreSQL timestamptz stores microseconds. Millisecond precision keeps
        // the canonical value identical before and after the database round trip.
        occurredAt = DateTimeOffset.FromUnixTimeMilliseconds(occurredAt.ToUnixTimeMilliseconds());
        var existingEvents = await ReadLockedAsync(connection, transaction, materialId, cancellationToken);
        if (materialId == Guid.Empty || actorId == Guid.Empty || occurredAt == default || string.IsNullOrWhiteSpace(action) || string.IsNullOrEmpty(detail) ||
            existingEvents.Count == 0 && action != "submitted" || existingEvents.Count >= 10000 ||
            existingEvents.Count > 0 && !Verify(materialId, existingEvents))
            throw new CryptographicException("Black Vault custody history failed integrity verification.");
        var sequence = checked(existingEvents.Count + 1);
        var previousHash = existingEvents.Count == 0 ? Genesis : existingEvents[^1].EventHash;

        var eventHash = ComputeEventHash(materialId, sequence, action, actorId, detail, occurredAt, previousHash);
        await using var insert = new NpgsqlCommand("INSERT INTO astatradon.black_ops_material_custody(material,sequence_no,action,actor,detail,occurred_at,previous_hash,event_hash) VALUES($1,$2,$3,$4,$5,$6,$7,$8)", connection, transaction);
        insert.Parameters.AddWithValue(materialId);
        insert.Parameters.AddWithValue(sequence);
        insert.Parameters.AddWithValue(action);
        insert.Parameters.AddWithValue(actorId);
        insert.Parameters.AddWithValue(detail);
        insert.Parameters.AddWithValue(occurredAt);
        insert.Parameters.AddWithValue(previousHash);
        insert.Parameters.AddWithValue(eventHash);
        await insert.ExecuteNonQueryAsync(cancellationToken);
    }

    public static async Task<bool> VerifyExistingAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid materialId, Guid operationId, CancellationToken cancellationToken)
    {
        await using var materialLock = new NpgsqlCommand(
            "SELECT id FROM astatradon.black_ops_operation_materials WHERE id=$1 AND operation=$2 AND review_status='accepted' AND reviewed_by IS NOT NULL AND reviewed_by<>submitted_by FOR UPDATE", connection, transaction);
        materialLock.Parameters.AddWithValue(materialId);
        materialLock.Parameters.AddWithValue(operationId);
        if (await materialLock.ExecuteScalarAsync(cancellationToken) is not Guid) return false;
        var events = await ReadLockedAsync(connection, transaction, materialId, cancellationToken);
        return HasAcceptedHistory(materialId, events);
    }

    private static async Task<List<CustodyEvent>> ReadLockedAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid materialId, CancellationToken cancellationToken)
    {
        var existingEvents = new List<CustodyEvent>();
        await using (var previous = new NpgsqlCommand(
            "SELECT sequence_no,action,actor,detail,occurred_at,previous_hash,event_hash FROM astatradon.black_ops_material_custody WHERE material=$1 ORDER BY sequence_no LIMIT 10001 FOR UPDATE",
            connection, transaction))
        {
            previous.Parameters.AddWithValue(materialId);
            await using var reader = await previous.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                existingEvents.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetGuid(2), reader.GetString(3), reader.GetFieldValue<DateTimeOffset>(4), reader.GetString(5), reader.GetString(6)));
        }

        return existingEvents;
    }

    public static bool HasAcceptedHistory(Guid materialId, IReadOnlyList<CustodyEvent> events)
    {
        if (events.Count is < 2 or > 10000 || !Verify(materialId, events) || events[0].Action != "submitted")
            return false;
        var decisions = events.Where(item => item.Action is "accepted" or "rejected").ToArray();
        return decisions.Length == 1 && decisions[0].Action == "accepted" &&
            decisions[0].ActorId != events[0].ActorId && !events.Skip(1).Any(item => item.Action == "submitted");
    }

    public static bool Verify(Guid materialId, IReadOnlyList<CustodyEvent> events)
    {
        if (materialId == Guid.Empty || events is null || events.Count is < 1 or > 10000) return false;
        var previousHash = Genesis;
        for (var index = 0; index < events.Count; index++)
        {
            var item = events[index];
            if (item is null || item.ActorId == Guid.Empty || item.OccurredAt == default ||
                string.IsNullOrWhiteSpace(item.Action) || item.Detail is null ||
                !ValidDigest(item.PreviousHash) || !ValidDigest(item.EventHash)) return false;
            if (item.Sequence != index + 1 || !string.Equals(item.PreviousHash, previousHash, StringComparison.Ordinal)) return false;
            var expected = ComputeEventHash(materialId, item.Sequence, item.Action, item.ActorId, item.Detail, item.OccurredAt, previousHash);
            if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(item.EventHash))) return false;
            previousHash = item.EventHash;
        }
        return true;
    }

    private static bool ValidDigest(string? hash) => hash is { Length: 64 } && hash.All(Uri.IsHexDigit);

    public static string ComputeEventHash(Guid materialId, int sequence, string action, Guid actorId, string detail, DateTimeOffset occurredAt, string previousHash)
    {
        var timestamp = occurredAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture);
        var canonical = string.Join('\n', previousHash, materialId.ToString("N"), sequence.ToString(System.Globalization.CultureInfo.InvariantCulture), action, actorId.ToString("N"), timestamp, detail);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }

    public sealed record CustodyEvent(int Sequence, string Action, Guid ActorId, string Detail, DateTimeOffset OccurredAt, string PreviousHash, string EventHash);
}
