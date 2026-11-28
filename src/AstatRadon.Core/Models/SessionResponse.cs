using System;

namespace AstatRadon.Core.Models;

public sealed record SessionResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);
