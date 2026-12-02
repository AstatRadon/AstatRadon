namespace AstatRadon.Server.Security;

public static class RoleHierarchy
{
    public static int Rank(string? role) => role switch
    {
        "Owner" => 6,
        "Admin" => 5,
        "Moderator" => 4,
        "SupportAgent" => 3,
        "Analyst" => 3,
        "Member" => 2,
        "Guest" => 1,
        _ => 0,
    };

    public static bool CanAssign(string? actorRole, string? targetRole, string? requestedRole) =>
        targetRole != "Owner" && requestedRole != "Owner" &&
        Rank(actorRole) > 0 && Rank(actorRole) > Rank(targetRole) &&
        Rank(requestedRole) > 0 && Rank(requestedRole) < Rank(actorRole);
}
