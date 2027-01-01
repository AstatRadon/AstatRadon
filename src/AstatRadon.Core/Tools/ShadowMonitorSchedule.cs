namespace AstatRadon.Core.Tools;

/// <summary>Timing rules for explicitly enabled SHADOW monitoring.</summary>
public static class ShadowMonitorSchedule
{
    public static readonly TimeSpan MinimumInterval = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan MaximumInterval = TimeSpan.FromDays(1);
    public static readonly TimeSpan MaximumConsent = TimeSpan.FromDays(30);

    public static bool IsValidConsent(DateTimeOffset now, DateTimeOffset expires, TimeSpan interval) =>
        interval >= MinimumInterval && interval <= MaximumInterval &&
        expires > now && expires - now <= MaximumConsent;

    public static string Result(bool stopped, int failures, bool hasNext) =>
        stopped ? "stopped" : failures > 0 ? "provider_error" : !hasNext ? "completed" : "observed";

    public static DateTimeOffset? Next(DateTimeOffset finished, DateTimeOffset expires,
        TimeSpan interval, int consecutiveFailures)
    {
        if (interval < MinimumInterval || interval > MaximumInterval || consecutiveFailures < 0 ||
            finished >= expires) return null;
        // Back off without catching up missed observations after an outage.
        var minutes = Math.Min(1440, interval.TotalMinutes * Math.Pow(2, Math.Min(consecutiveFailures, 7)));
        var delay = TimeSpan.FromMinutes(minutes);
        return expires - finished > delay ? finished + delay : null;
    }
}
