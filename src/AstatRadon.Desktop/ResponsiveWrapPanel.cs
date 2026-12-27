using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace AstatRadon.Desktop;

/// <summary>Arranges child controls into responsive rows without horizontal scrolling.</summary>
internal sealed class ResponsiveWrapPanel : Panel
{
    public double Spacing { get; set; } = 8;
    public double MinimumItemWidth { get; set; } = 145;
    public double MaximumItemWidth { get; set; } = 220;

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width)
            ? Math.Max(0, availableSize.Width)
            : Math.Max(1, MaximumItemWidth);
        var columns = GetColumnCount(width);
        var itemWidth = GetItemWidth(width, columns);
        var rowCount = (Children.Count + columns - 1) / columns;
        var rowHeights = new double[rowCount];

        for (var index = 0; index < Children.Count; index++)
        {
            var child = Children[index];
            if (child is FrameworkElement element)
                element.Width = itemWidth;

            child.Measure(new Size(itemWidth, double.PositiveInfinity));
            var row = index / columns;
            rowHeights[row] = Math.Max(rowHeights[row], child.DesiredSize.Height);
        }

        var height = rowHeights.Sum() + Math.Max(0, rowCount - 1) * Spacing;
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = Math.Max(0, finalSize.Width);
        var columns = GetColumnCount(width);
        var itemWidth = GetItemWidth(width, columns);
        var rowCount = (Children.Count + columns - 1) / columns;
        var rowHeights = new double[rowCount];

        for (var index = 0; index < Children.Count; index++)
        {
            var row = index / columns;
            rowHeights[row] = Math.Max(rowHeights[row], Children[index].DesiredSize.Height);
        }

        var rowTop = new double[rowCount];
        for (var row = 1; row < rowCount; row++)
            rowTop[row] = rowTop[row - 1] + rowHeights[row - 1] + Spacing;

        for (var index = 0; index < Children.Count; index++)
        {
            var row = index / columns;
            var column = index % columns;
            var child = Children[index];
            if (child is FrameworkElement element)
                element.Width = itemWidth;

            child.Arrange(new Rect(column * (itemWidth + Spacing), rowTop[row], itemWidth, rowHeights[row]));
        }

        return finalSize;
    }

    private int GetColumnCount(double width)
    {
        var minimum = Math.Max(1, MinimumItemWidth);
        var spacing = Math.Max(0, Spacing);
        var count = (int)Math.Floor((width + spacing) / (minimum + spacing));
        return Math.Clamp(count, 1, Math.Max(1, Children.Count));
    }

    private double GetItemWidth(double width, int columns)
    {
        var spacing = Math.Max(0, Spacing);
        var availableItemWidth = Math.Max(0, (width - Math.Max(0, columns - 1) * spacing) / columns);
        return Math.Min(Math.Max(1, MaximumItemWidth), availableItemWidth);
    }
}
