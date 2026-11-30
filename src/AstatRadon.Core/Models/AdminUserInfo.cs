using System;
using System.Collections.Generic;
using System.Linq;

namespace AstatRadon.Core.Models;

public sealed record AdminUserInfo(string UserName, string Email, bool EmailConfirmed, IReadOnlyList<string> Roles, string Plan = "Basic", DateTimeOffset CreatedAt = default(DateTimeOffset), bool IsBlocked = false, string? BlockReason = null, DateTimeOffset? SuspendedUntil = null, DateTimeOffset? MutedUntil = null, bool ReviewRequired = false, string? ReviewReason = null, int WarningCount = 0, IReadOnlyList<ModerationNotice>? ModerationNotices = null, long AstatId = 0, Guid AccountId = default)
{
	public string RoleSummary
	{
		get
		{
			if (Roles.Count != 0)
			{
				return string.Join(", ", Roles.Select(RoleCatalog.RussianName));
			}
			return "Гость";
		}
	}

	public string WarningSummary => $"Предупреждений: {WarningCount}";

	public string ModerationStatus
	{
		get
		{
			if (!IsBlocked)
			{
				if (!ReviewRequired)
				{
					DateTimeOffset? suspendedUntil = SuspendedUntil;
					if (suspendedUntil.HasValue)
					{
						DateTimeOffset valueOrDefault = suspendedUntil.GetValueOrDefault();
						if (valueOrDefault > DateTimeOffset.UtcNow)
						{
							return $"Временно заблокирован до {valueOrDefault.ToLocalTime():g}";
						}
					}
					suspendedUntil = MutedUntil;
					if (suspendedUntil.HasValue)
					{
						DateTimeOffset valueOrDefault2 = suspendedUntil.GetValueOrDefault();
						if (valueOrDefault2 > DateTimeOffset.UtcNow)
						{
							return $"Мут до {valueOrDefault2.ToLocalTime():g}";
						}
					}
					return "Активен";
				}
				return "Ожидает проверки";
			}
			return "Заблокирован";
		}
	}
}
