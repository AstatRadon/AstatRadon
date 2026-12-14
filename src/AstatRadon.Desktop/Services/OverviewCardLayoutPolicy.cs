namespace AstatRadon.Desktop.Services;

/// <summary>Chooses a readable dashboard card count from the available content width.</summary>
public static class OverviewCardLayoutPolicy
{
    public const double TwoColumnBreakpoint = 640;
    public const double ThreeColumnBreakpoint = 1120;

    public static int GetColumnCount(double width)
    {
        if (!double.IsFinite(width) || width < 0)
            return 1;

        return width >= ThreeColumnBreakpoint ? 3 : width >= TwoColumnBreakpoint ? 2 : 1;
    }
}
