namespace AstatRadon.Desktop.Services;

/// <summary>Pure responsive layout decisions shared by the Desktop shell and its smoke checks.</summary>
public static class ShellLayoutPolicy
{
    public const double ContextPaneBreakpoint = 1280;

    public static bool ShouldShowContextPane(double windowWidthDip, bool gatewayScreen) =>
        !gatewayScreen && double.IsFinite(windowWidthDip) && windowWidthDip >= ContextPaneBreakpoint;
}
