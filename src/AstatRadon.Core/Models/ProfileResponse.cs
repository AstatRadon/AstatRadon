using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

public sealed record ProfileResponse(string Id, string UserName, string Email, bool EmailConfirmed, string Plan, DateTimeOffset CreatedAt, IReadOnlyList<string>? Roles = null, DateTimeOffset? MutedUntil = null, IReadOnlyList<ModerationNotice>? ModerationNotices = null, long AstatId = 0);
