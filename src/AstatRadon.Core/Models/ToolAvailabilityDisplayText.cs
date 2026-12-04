namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for stable tool availability keys.</summary>
public static class ToolAvailabilityDisplayText
{
    public static string Label(string? availability) => availability switch
    {
        "API Required" => "Требуется API-ключ",
        "api_required" => "Требуется API-ключ",
        "Coming Soon" => "Запланировано",
        "Ready" or "ready" => "Доступно",
        "unknown" => "Статус неизвестен",
        null or "" => "Статус неизвестен",
        _ => availability
    };
}
