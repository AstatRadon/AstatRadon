using System.Globalization;
using System.Resources;

namespace AstatRadon.Desktop.Localization;

/// <summary>
/// Central resource lookup for user-facing Desktop shell text. Russian is the
/// product default; internal route and API identifiers remain unchanged.
/// </summary>
public static class DesktopText
{
    private static readonly ResourceManager Resources = new(
        "AstatRadon.Desktop.Localization.Strings",
        typeof(DesktopText).Assembly);

    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Get(string key) =>
        Resources.GetString(key, Russian) ?? throw new MissingManifestResourceException(
            $"Не найден русский ресурс интерфейса «{key}».");
}
