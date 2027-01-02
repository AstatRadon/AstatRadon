namespace AstatRadon.Server.Security;

public static class ReportCitationPermissions
{
    // ViewOperations is checked by the report endpoints. References to individual
    // resources additionally require the corresponding resource permission.
    public static IEnumerable<string> Required(IEnumerable<string> references)
    {
        var kinds = references.Select(reference => reference.Split('|', 2)[0])
            .ToHashSet(StringComparer.Ordinal);
        if (kinds.Contains("MATERIAL")) yield return "ReadMaterials";
        if (kinds.Contains("TASK")) yield return "ReadTasks";
        if (kinds.Contains("ENTITY") || kinds.Contains("LINK")) yield return "ReadMatrix";
        if (kinds.Contains("ASSET")) yield return "ReadSurface";
        if (kinds.Contains("MESSAGE")) yield return "Communicate";
        if (kinds.Contains("APPROVAL")) yield return "ManageApprovals";
    }

    public static bool HasOnlyKnownKinds(IEnumerable<string> references)
    {
        return references.All(reference =>
        {
            if (string.IsNullOrWhiteSpace(reference)) return false;
            var fields = reference.Split('|', 2);
            return fields.Length == 2 && !string.IsNullOrWhiteSpace(fields[1]) && !fields[1].Contains('|') &&
                fields[0] is "MATERIAL" or "TASK" or "ENTITY" or "LINK" or "ASSET" or "MESSAGE" or "APPROVAL" or "EVENT";
        });
    }
    public static async Task<bool> AllowedAsync(Npgsql.NpgsqlDataSource db, HttpContext context,
        Guid accountId, IEnumerable<string> references, CancellationToken ct)
    {
        var citations = references.ToArray();
        if (!HasOnlyKnownKinds(citations)) return false;
        foreach (var permission in Required(citations))
            if (!await BlackOperationsPermissions.HasAsync(db, context, accountId, permission, ct))
                return false;
        return true;
    }
}
