namespace AstatRadon.Core.Models;

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
