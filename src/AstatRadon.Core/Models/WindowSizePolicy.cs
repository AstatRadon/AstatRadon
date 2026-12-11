namespace AstatRadon.Core.Models;

/// <summary>Converts a preferred logical window size to pixels without exceeding the active display work area.</summary>
public static class WindowSizePolicy
{
    private const int MinimumWidthDip = 640;
    private const int MinimumHeightDip = 480;
    private const int MaximumWidthDip = 7680;
    private const int MaximumHeightDip = 4320;

    public static (int Width, int Height) ResolvePixelSize(
        int widthDip,
        int heightDip,
        double rasterizationScale,
        int workAreaWidthPixels,
        int workAreaHeightPixels)
    {
        var scale = double.IsFinite(rasterizationScale) && rasterizationScale > 0
            ? rasterizationScale
            : 1d;

        var maxWidthDip = AvailableDip(workAreaWidthPixels, scale, MaximumWidthDip);
        var maxHeightDip = AvailableDip(workAreaHeightPixels, scale, MaximumHeightDip);
        var minWidthDip = Math.Min(MinimumWidthDip, maxWidthDip);
        var minHeightDip = Math.Min(MinimumHeightDip, maxHeightDip);
        var resolvedWidthDip = Math.Clamp(widthDip, minWidthDip, maxWidthDip);
        var resolvedHeightDip = Math.Clamp(heightDip, minHeightDip, maxHeightDip);

        var width = Math.Max(1, (int)Math.Round(resolvedWidthDip * scale, MidpointRounding.AwayFromZero));
        var height = Math.Max(1, (int)Math.Round(resolvedHeightDip * scale, MidpointRounding.AwayFromZero));
        if (workAreaWidthPixels > 0) width = Math.Min(width, workAreaWidthPixels);
        if (workAreaHeightPixels > 0) height = Math.Min(height, workAreaHeightPixels);
        return (width, height);
    }

    public static (int X, int Y) ResolvePixelPosition(
        int x,
        int y,
        int width,
        int height,
        int workAreaX,
        int workAreaY,
        int workAreaWidth,
        int workAreaHeight)
    {
        if (workAreaWidth <= 0 || workAreaHeight <= 0)
            return (x, y);

        var maxX = (int)Math.Clamp((long)workAreaX + workAreaWidth - Math.Max(1, width), workAreaX, int.MaxValue);
        var maxY = (int)Math.Clamp((long)workAreaY + workAreaHeight - Math.Max(1, height), workAreaY, int.MaxValue);
        return (Math.Clamp(x, workAreaX, maxX), Math.Clamp(y, workAreaY, maxY));
    }

    private static int AvailableDip(int workAreaPixels, double scale, int fallbackMaximum) =>
        workAreaPixels > 0
            ? Math.Clamp((int)Math.Floor(workAreaPixels / scale), 1, fallbackMaximum)
            : fallbackMaximum;
}
