namespace AstatRadon.Core.Models;

public sealed record MfaCodeRequest(string Code);
public sealed record MfaDisableRequest(string Password, string Code);

public sealed record DeviceTrustEnrollRequest(Guid ChallengeId,string? Password,string? PublicKeySpki,string? Signature,string? Name,string? OperatingSystem,string? AppVersion,bool StrictIp=false,string? SidPseudonym=null,string? InstallationId=null);
public sealed record DeviceTrustRevokeRequest(Guid DeviceId,string? Password);
public sealed record DeviceTrustRevokeAllRequest(string? Password);
public sealed record DeviceTrustChallengeRequest(Guid DeviceId,string? TrustToken,string? SidPseudonym,string? InstallationId);
public sealed record DeviceTrustLoginRequest(Guid ChallengeId,Guid DeviceId,string? TrustToken,string? Signature,string? TotpCode,string? SidPseudonym,string? InstallationId);
