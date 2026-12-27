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

    public static string Status(string value) => Translate(Statuses, value);
    public static string Priority(string value) => Translate(Priorities, value);

    private static string Translate(IReadOnlyDictionary<string, string> values, string value) =>
        values.TryGetValue(value, out var translated) ? translated : value;
}
