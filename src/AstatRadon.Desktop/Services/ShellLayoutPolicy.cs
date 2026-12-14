namespace AstatRadon.Desktop.Services;

/// <summary>Pure responsive layout decisions shared by the Desktop shell and its smoke checks.</summary>
public static class ShellLayoutPolicy
{
    public const double MinimumWindowWidthDip = 760;
    public const double ContextPaneBreakpoint = 1280;

    public static int ResolveMinimumWidthPixels(double rasterizationScale)
    {
        var scale = double.IsFinite(rasterizationScale) && rasterizationScale > 0 ? rasterizationScale : 1d;
        return (int)Math.Ceiling(MinimumWindowWidthDip * scale);
    }

    public static bool ShouldShowContextPane(double windowWidthDip, bool gatewayScreen) =>
        !gatewayScreen && double.IsFinite(windowWidthDip) && windowWidthDip >= ContextPaneBreakpoint;
}
