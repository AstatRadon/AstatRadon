namespace AstatRadon.Desktop.Services;

/// <summary>Chooses a readable dashboard card count from the available content width.</summary>
public static class OverviewCardLayoutPolicy
{
    public const double TwoColumnBreakpoint = 640;
    public const double ThreeColumnBreakpoint = 1120;
    public const double InlineQuickActionsBreakpoint = 820;

    public static bool ShouldStackQuickActions(double width) =>
        !double.IsFinite(width) || width < InlineQuickActionsBreakpoint;

    public static int GetColumnCount(double width)
    {
        if (!double.IsFinite(width) || width < 0)
            return 1;

        return width >= ThreeColumnBreakpoint ? 3 : width >= TwoColumnBreakpoint ? 2 : 1;
    }

    public static (int Row, int Column) GetGridPosition(int index, int columnCount)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (columnCount < 1)
            throw new ArgumentOutOfRangeException(nameof(columnCount));

        return (index / columnCount, index % columnCount);
    }
}
