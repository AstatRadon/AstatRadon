namespace AstatRadon.Core.Models;

public sealed record AdminDeleteRequest(string UserName, string Confirmation, string Reason, string Password, string? TotpCode = null);
