namespace AstatRadon.Core.Tools;

/// <summary>Runs a user-approved, bounded observation series. No work continues after cancellation.</summary>
public static class ShadowObservationSeries
{
    public const int MaximumObservations = 4;
    public static readonly TimeSpan Interval = ShadowMonitorSchedule.MinimumInterval;

    public static async Task RunAsync(Func<int, CancellationToken, Task> observe,
        CancellationToken cancellation, Func<TimeSpan, CancellationToken, Task>? delay = null)
    {
        ArgumentNullException.ThrowIfNull(observe);
        delay ??= Task.Delay;
        for (int index = 0; index < MaximumObservations; index++)
        {
            cancellation.ThrowIfCancellationRequested();
            await observe(index, cancellation);
            cancellation.ThrowIfCancellationRequested();
            if (index + 1 < MaximumObservations)
                await delay(Interval, cancellation);
        }
    }
}
