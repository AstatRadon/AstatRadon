using System;

namespace AstatRadon.Core.Models;

public sealed record SessionInfo(Guid Family, DateTimeOffset ExpiresAt, bool IsCurrent, string DeviceName = "Неизвестное устройство", string? LastIp = null, DateTimeOffset CreatedAt = default(DateTimeOffset));
