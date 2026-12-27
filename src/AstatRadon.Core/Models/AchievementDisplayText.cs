using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for server-owned achievement metadata. Catalog keys remain unchanged.</summary>
public static class AchievementDisplayText
{
    private static readonly IReadOnlyDictionary<string, string> Titles = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["First Trace"] = "Первый след", ["Network Hunter"] = "Сетевой исследователь",
        ["Code Master"] = "Мастер кода", ["Cyber Defender"] = "Защитник киберпространства",
        ["Digital Ghost"] = "Цифровой призрак", ["Early Access"] = "Ранний доступ",
        ["Bug Hunter"] = "Охотник за ошибками", ["Investigator"] = "Исследователь",
        ["ASTAT Veteran"] = "Ветеран ASTAT", ["Founder"] = "Основатель",
        ["First Week"] = "Первая неделя", ["One Month"] = "Один месяц",
        ["Quarter Year"] = "Три месяца", ["Half Year"] = "Полгода",
        ["Two Year Veteran"] = "Ветеран двух лет", ["Three Year Veteran"] = "Ветеран трёх лет",
        ["First Hundred"] = "Первая сотня опыта", ["Rising Analyst"] = "Растущий аналитик",
        ["Field Learner"] = "Полевой ученик", ["Focused Researcher"] = "Целеустремлённый исследователь",
        ["Knowledge Seeker"] = "Искатель знаний", ["Advanced Analyst"] = "Продвинутый аналитик",
        ["Senior Analyst"] = "Старший аналитик", ["Principal Analyst"] = "Ведущий аналитик",
        ["Master Analyst"] = "Мастер аналитики", ["Grandmaster"] = "Гроссмейстер",
        ["Veteran Scholar"] = "Опытный исследователь", ["Astat Luminary"] = "Светило Astat",
        ["Astat Paragon"] = "Образец Astat", ["Curious Student"] = "Любознательный ученик",
        ["Dedicated Student"] = "Усердный ученик", ["Academy Scholar"] = "Знаток академии",
        ["Advanced Scholar"] = "Продвинутый знаток", ["Academy Graduate"] = "Выпускник академии",
        ["Ethical Operator"] = "Этичный практик", ["Evidence Keeper"] = "Хранитель доказательств",
        ["Linux Practitioner"] = "Практик Linux", ["Challenge Tactician"] = "Тактик испытаний",
        ["Offline Lab Starter"] = "Начинающий лаборатории", ["Timeline Correlator"] = "Коррелятор временной шкалы",
        ["First Flag"] = "Первый флаг", ["Lab Explorer"] = "Исследователь лаборатории",
        ["Lab Finisher"] = "Завершитель лаборатории", ["Easy Solver"] = "Решатель простых задач",
        ["Evidence Analyst"] = "Аналитик доказательств", ["Hard Challenge Solver"] = "Решатель сложных задач",
        ["Useful Topic"] = "Полезная тема", ["Research Contributor"] = "Участник исследований",
        ["Trusted Researcher"] = "Надёжный исследователь", ["Community Reference"] = "Авторитет сообщества",
        ["Knowledge Beacon"] = "Маяк знаний", ["First Helpful Vote"] = "Первый голос «Полезно»",
        ["Helpful Voice"] = "Полезный голос", ["Reliable Contributor"] = "Надёжный участник",
        ["Trusted Source"] = "Проверенный источник", ["Community Mentor"] = "Наставник сообщества",
        ["Helpful Reply"] = "Полезный ответ", ["Research Guide"] = "Проводник в исследованиях",
        ["Discussion Mentor"] = "Наставник дискуссий", ["Profile Started"] = "Начало профиля",
        ["Profile Curated"] = "Оформленный профиль", ["Complete Profile"] = "Полный профиль",
        ["Winter Learner"] = "Зимний ученик", ["Launch Cohort"] = "Первая сотня аккаунтов"
    };

    private static readonly IReadOnlyDictionary<string, string> Rarities = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Common"] = "Обычная", ["Uncommon"] = "Необычная", ["Rare"] = "Редкая",
        ["Epic"] = "Эпическая", ["Legendary"] = "Легендарная", ["Mythic"] = "Мифическая",
        ["Unique"] = "Уникальная", ["Hidden"] = "Скрытая"
    };

    public static string Title(string value) => Titles.TryGetValue(value, out var translated) ? translated : value;

    public static string Rarity(string value) => Rarities.TryGetValue(value, out var translated) ? translated : value;
}
