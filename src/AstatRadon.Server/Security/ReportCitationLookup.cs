using Npgsql;

namespace AstatRadon.Server.Security;

public static class ReportCitationLookup
{
    // Final reports may cite materials only after independent acceptance.
    public static async Task<bool> CitedMaterialsAcceptedAsync(NpgsqlConnection connection, NpgsqlTransaction transaction,
        Guid operationId, IReadOnlyList<string> references, CancellationToken ct)
    {
        var ids = references.Where(r => r.StartsWith("MATERIAL|", StringComparison.Ordinal))
            .Select(r => Guid.Parse(r[9..])).Distinct().ToArray();
        if (ids.Length == 0) return true;
        await using var command = new NpgsqlCommand("""
            SELECT id FROM astatradon.black_ops_operation_materials
            WHERE operation=$1 AND id=ANY($2) AND review_status='accepted'
            AND reviewed_by IS NOT NULL AND reviewed_by<>submitted_by
            FOR SHARE
            """, connection, transaction);
        command.Parameters.AddWithValue(operationId);
        command.Parameters.AddWithValue(ids);
        var accepted = new List<Guid>();
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) accepted.Add(reader.GetGuid(0));
        if (accepted.Count != ids.Length) return false;
        foreach (var id in accepted.Order())
            if (!await BlackVaultCustody.VerifyExistingAsync(connection, transaction, id, operationId, ct))
                return false;
        return true;
    }

    // Resolve only within the locked operation, using the caller's transaction.
    public static async Task<bool> AllExistAsync(NpgsqlConnection connection, NpgsqlTransaction transaction,
        Guid operationId, IReadOnlyList<string> references, CancellationToken ct)
    {
        if (references.Count == 0) return true;
        await using var command = new NpgsqlCommand("""
            SELECT 'MATERIAL|' || id::text FROM astatradon.black_ops_operation_materials WHERE operation=$1 AND lower('MATERIAL|' || id::text)=ANY($2)
            UNION ALL SELECT 'TASK|' || id::text FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND lower('TASK|' || id::text)=ANY($2)
            UNION ALL SELECT 'ENTITY|' || id::text FROM astatradon.black_ops_operation_entities WHERE operation=$1 AND lower('ENTITY|' || id::text)=ANY($2)
            UNION ALL SELECT 'LINK|' || id::text FROM astatradon.black_ops_operation_entity_links WHERE operation=$1 AND lower('LINK|' || id::text)=ANY($2)
            UNION ALL SELECT 'ASSET|' || id::text FROM astatradon.black_ops_surface_assets WHERE operation=$1 AND lower('ASSET|' || id::text)=ANY($2)
            UNION ALL SELECT 'APPROVAL|' || id::text FROM astatradon.black_ops_operation_approvals WHERE operation=$1 AND lower('APPROVAL|' || id::text)=ANY($2)
            UNION ALL SELECT 'EVENT|' || id::text FROM astatradon.black_ops_operation_audit WHERE operation=$1 AND lower('EVENT|' || id::text)=ANY($2)
            UNION ALL SELECT 'MESSAGE|' || id::text FROM astatradon.black_ops_operation_messages WHERE operation=$1 AND lower('MESSAGE|' || id::text)=ANY($2)
            """, connection, transaction);
        command.Parameters.AddWithValue(operationId);
        command.Parameters.AddWithValue(references.Select(reference => reference.ToLowerInvariant()).ToArray());
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) found.Add(reader.GetString(0));
        return references.All(found.Contains);
    }
}
