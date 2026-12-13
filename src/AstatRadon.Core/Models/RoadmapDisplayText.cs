using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for Roadmap workflow values; API values remain unchanged.</summary>
public static class RoadmapDisplayText
{
    private static readonly IReadOnlyDictionary<string, string> Statuses = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Planned"] = "Запланировано",
        ["In Development"] = "В разработке",
        ["Testing"] = "Тестирование",
        ["Released"] = "Выпущено"
    };

    private static readonly IReadOnlyDictionary<string, string> Priorities = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Low"] = "Низкий",
        ["Normal"] = "Обычный",
        ["High"] = "Высокий"
    };

    private static readonly IReadOnlyDictionary<string, string> Categories = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Platform"] = "Платформа",
        ["Desktop"] = "Настольное приложение",
        ["Website"] = "Сайт",
        ["API"] = "API",
        ["Security"] = "Безопасность",
        ["Community"] = "Сообщество",
        ["Academy"] = "Академия",
        ["Infrastructure"] = "Инфраструктура",
        ["Other"] = "Другое"
    };

    public static string Status(string value) => Translate(Statuses, value);
    public static string Priority(string value) => Translate(Priorities, value);
    public static string Category(string value) => Translate(Categories, value, "Неизвестная категория");
    public static bool IsValidCategory(string? value) => value is not null && Categories.ContainsKey(value);

    private static string Translate(IReadOnlyDictionary<string, string> values, string value, string? fallback = null) =>
        values.TryGetValue(value, out var translated) ? translated : fallback ?? value;
}
