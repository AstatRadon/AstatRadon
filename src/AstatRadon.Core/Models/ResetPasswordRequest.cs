namespace AstatRadon.Core.Models;

public sealed record ResetPasswordRequest(string Token, string Code, string Password);
