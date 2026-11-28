using System;

namespace AstatRadon.Core.Models;

public sealed record ModerationNotice(string Action, string Reason, DateTimeOffset CreatedAt, DateTimeOffset? ExpiresAt = null);
