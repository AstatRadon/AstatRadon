using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for Academy catalog values; persisted course and challenge keys stay unchanged.</summary>
public static class AcademyDisplayText
{
    private static readonly IReadOnlyDictionary<string, string> CourseTitles = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["OSINT Fundamentals"] = "Основы OSINT",
        ["Ethical Hacking"] = "Этичный взлом",
        ["Digital Forensics"] = "Цифровая криминалистика",
        ["Network Security"] = "Безопасность сетей",
        ["Web Security"] = "Безопасность веб-приложений",
        ["Linux Fundamentals"] = "Основы Linux",
        ["Programming"] = "Программирование",
        ["CTF Challenges"] = "Задания CTF",
        ["Digital Privacy"] = "Цифровая приватность"
    };

    private static readonly IReadOnlyDictionary<string, string> CourseIds = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["osint-fundamentals"] = "OSINT Fundamentals",
        ["ethical-hacking"] = "Ethical Hacking",
        ["digital-forensics"] = "Digital Forensics",
        ["network-security"] = "Network Security",
        ["web-security"] = "Web Security",
        ["linux-fundamentals"] = "Linux Fundamentals",
        ["programming"] = "Programming",
        ["ctf-challenges"] = "CTF Challenges",
        ["digital-privacy"] = "Digital Privacy"
    };

    private static readonly IReadOnlyDictionary<string, string> ChallengeTitles = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Authentication Log: Source Address"] = "Журнал аутентификации: адрес источника",
        ["Evidence Integrity: SHA-256"] = "Целостность доказательств: SHA-256",
        ["Authentication Log: Pattern Classification"] = "Журнал аутентификации: классификация событий",
        ["Offline Artifact: Base64 Warm-up"] = "Локальный артефакт: основы Base64",
        ["Authentication Timeline: Evidence Correlation"] = "Временная шкала входов: корреляция событий",
        ["Offline Lab: Patch Applicability"] = "Локальная лаборатория: применимость обновления"
    };

    private static readonly IReadOnlyDictionary<string, string> Difficulties = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Beginner"] = "Начальный",
        ["Easy"] = "Лёгкий",
        ["Medium"] = "Средний",
        ["Hard"] = "Сложный",
        ["Expert"] = "Экспертный"
    };

    public static string CourseTitle(string value) => Translate(CourseTitles, value);
    public static string? CourseTitleFromId(string id) =>
        CourseIds.TryGetValue(id, out var title) ? CourseTitle(title) : null;
    public static string ChallengeTitle(string value) => Translate(ChallengeTitles, value);
    public static string Difficulty(string value) => Translate(Difficulties, value);

    public static string CourseLevel(string value)
    {
        if (value.StartsWith("INTRO", StringComparison.Ordinal)) return "ВВЕДЕНИЕ" + value["INTRO".Length..];
        if (value.StartsWith("SANDBOX", StringComparison.Ordinal)) return "ПЕСОЧНИЦА" + value["SANDBOX".Length..];
        return value;
    }

    private static string Translate(IReadOnlyDictionary<string, string> values, string value) =>
        values.TryGetValue(value, out var translated) ? translated : value;
}
