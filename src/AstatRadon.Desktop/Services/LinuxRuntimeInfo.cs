using System.Collections.Generic;

namespace AstatRadon.Desktop.Services;

public sealed record LinuxRuntimeInfo(IReadOnlyList<string> Distributions, string Status)
{
	public bool IsAvailable => Distributions.Count > 0;
}
