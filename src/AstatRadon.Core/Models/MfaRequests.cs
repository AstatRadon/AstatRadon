namespace AstatRadon.Core.Models;

public sealed record MfaCodeRequest(string Code);
public sealed record MfaDisableRequest(string Password, string Code);
