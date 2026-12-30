namespace AstatRadon.Core.Models;

public sealed record DeleteAccountRequest(string Password, string Confirmation, string? TotpCode = null);
