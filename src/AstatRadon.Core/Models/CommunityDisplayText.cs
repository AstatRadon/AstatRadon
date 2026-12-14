using System;
using System.Collections.Generic;
using System.Linq;

namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for Community values; API values remain the source of truth.</summary>
public static class CommunityDisplayText
{
    private static readonly IReadOnlyDictionary<string, string> NewsCategories = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Platform Update"] = "Обновление платформы", ["Security Advisory"] = "Предупреждение безопасности",
        ["Announcement"] = "Объявление", ["New Tools"] = "Новые инструменты",
        ["Maintenance"] = "Технические работы", ["Research"] = "Исследования"
    };

    private static readonly IReadOnlyDictionary<string, string> ForumCategories = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["General"] = "Общие темы", ["OSINT Research"] = "Исследования OSINT", ["Red Team"] = "Красная команда",
        ["Blue Team"] = "Синяя команда", ["Digital Forensics"] = "Цифровая криминалистика",
        ["Programming"] = "Программирование", ["Tool Requests"] = "Запросы инструментов",
        ["Bug Reports"] = "Сообщения об ошибках", ["Showcase"] = "Витрина работ", ["Research"] = "Исследования",
        ["Questions"] = "Вопросы", ["Tools"] = "Инструменты", ["Security"] = "Безопасность", ["Community"] = "Сообщество"
    };

    private static readonly IReadOnlyDictionary<string, string> TicketStatuses = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Open"] = "Открыто", ["In Progress"] = "В работе", ["Waiting for User"] = "Ожидает ответа",
        ["Resolved"] = "Решено", ["Closed"] = "Закрыто"
    };

    private static readonly IReadOnlyDictionary<string, string> TicketCategories = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Technical"] = "Техническая проблема", ["Account"] = "Аккаунт", ["Security"] = "Безопасность",
        ["Suggestion"] = "Предложение", ["Report"] = "Жалоба", ["Appeal"] = "Обжалование блокировки"
    };

    private static readonly IReadOnlyDictionary<string, string> TicketPriorities = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Low"] = "Низкий", ["Normal"] = "Обычный", ["High"] = "Высокий", ["Urgent"] = "Срочный"
    };

    private static readonly IReadOnlyDictionary<string, string> Severities = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Critical"] = "Критический", ["High"] = "Высокий", ["Medium"] = "Средний", ["Low"] = "Низкий", ["Unknown"] = "Не указан"
    };

    public static string NewsCategory(string value) => Translate(NewsCategories, value);
    public static string ForumCategory(string value) => Translate(ForumCategories, value);
    public static string TicketStatus(string value) => Translate(TicketStatuses, value);
    public static string TicketCategory(string value) => Translate(TicketCategories, value);
    public static string TicketPriority(string value) => Translate(TicketPriorities, value);
    public static string Severity(string value) => Translate(Severities, value);

    public static string NewsCategoryValue(string displayValue) => Reverse(NewsCategories, displayValue);
    public static string ForumCategoryValue(string displayValue) => Reverse(ForumCategories, displayValue);
    public static string TicketStatusValue(string displayValue) => Reverse(TicketStatuses, displayValue);
    public static string TicketCategoryValue(string displayValue) => Reverse(TicketCategories, displayValue);
    public static string TicketPriorityValue(string displayValue) => Reverse(TicketPriorities, displayValue);

    private static string Translate(IReadOnlyDictionary<string, string> values, string value) =>
        values.TryGetValue(value, out var translated) ? translated : value;

    private static string Reverse(IReadOnlyDictionary<string, string> values, string displayValue) =>
        values.FirstOrDefault(pair => StringComparer.Ordinal.Equals(pair.Value, displayValue)).Key ?? displayValue;
}
