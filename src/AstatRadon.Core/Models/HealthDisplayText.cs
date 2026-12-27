using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for public service-health metadata.</summary>
public static class HealthDisplayText
{
    private static readonly IReadOnlyDictionary<string, string> Components = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Website"] = "Сайт", ["API"] = "API", ["Authentication"] = "Авторизация",
        ["Community"] = "Сообщество", ["Database"] = "База данных", ["Email Service"] = "Почтовая служба",
        ["Downloads"] = "Загрузки", ["Platform"] = "Платформа"
    };

    private static readonly IReadOnlyDictionary<string, string> Statuses = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Operational"] = "Работает", ["Maintenance"] = "Технические работы",
        ["Degraded"] = "Работает с перебоями", ["Outage"] = "Недоступен"
    };

    public static string Component(string value) => Components.TryGetValue(value, out var translated) ? translated : value;

    public static string Status(string value) => Statuses.TryGetValue(value, out var translated) ? translated : value;
}
