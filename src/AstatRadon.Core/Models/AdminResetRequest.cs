namespace AstatRadon.Core.Models;

public sealed record AdminResetRequest(string UserName, string Reason, string Password, string? TotpCode = null);
