namespace AstatRadon.Core.Models;

public sealed record LoginRequest(string Email, string Password, string? DeviceId = null, string? DeviceName = null,
    string? OperatingSystem = null, string? AppVersion = null, string? TotpCode = null);
