using System.Collections.Concurrent;
using Npgsql;

namespace AstatRadon.Server.Security;

public static class RoleHierarchy
{
    private static readonly ConcurrentDictionary<string, int> CustomPriorities = new(StringComparer.Ordinal);

    public static int Rank(string? role) => role switch
    {
        "Owner" => 600,
        "Admin" => 500,
        "Moderator" => 400,
        "Analyst" => 300,
        "Member" => 200,
        "Guest" => 100,
        _ => role is not null && CustomPriorities.TryGetValue(role, out var priority) ? priority : 0,
    };

    public static async Task<int> RankAsync(NpgsqlDataSource db, string? role, CancellationToken ct)
    {
        var builtIn = role switch { "Owner" => 600, "Admin" => 500, "Moderator" => 400, "Analyst" => 300, "Member" => 200, "Guest" => 100, _ => 0 };
        if (builtIn != 0 || string.IsNullOrWhiteSpace(role)) return builtIn;
        await using var command = db.CreateCommand("SELECT priority FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role);
        var value = await command.ExecuteScalarAsync(ct);
        if (value is not int priority) return 0;
        CustomPriorities[role] = priority;
        return priority;
    }

    public static async Task<bool> IsAssignableAsync(NpgsqlDataSource db, string role, CancellationToken ct)
    {
        await using var command = db.CreateCommand("SELECT assignable FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role);
        return await command.ExecuteScalarAsync(ct) is true;
    }

    public static void SetCustomPriority(string role, int priority) => CustomPriorities[role] = priority;
    public static void RemoveCustomPriority(string role) => CustomPriorities.TryRemove(role, out _);

    public static bool CanAssign(string? actorRole, string? targetRole, string? requestedRole) =>
        targetRole != "Owner" && requestedRole != "Owner" &&
        Rank(actorRole) > 0 && Rank(actorRole) > Rank(targetRole) &&
        Rank(requestedRole) > 0 && Rank(requestedRole) < Rank(actorRole);
}
