using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

public static class RoleCatalog
{
	private static readonly IReadOnlyDictionary<string, (string Name, string Color)> Values = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
	{
		["Owner"] = ("Владелец", "#FF4B36"),
		["CoOwner"] = ("Совладелец", "#FF7043"),
		["SuperAdministrator"] = ("Суперадминистратор", "#F97316"),
		["Admin"] = ("Администратор", "#F97316"),
		["Administrator"] = ("Администратор", "#FB923C"),
		["SecurityOfficer"] = ("Специалист безопасности", "#EF4444"),
		["SeniorModerator"] = ("Старший модератор", "#EAB308"),
		["Moderator"] = ("Модератор", "#EAB308"),
		["SupportLead"] = ("Руководитель поддержки", "#14B8A6"),
		["CommunityManager"] = ("Менеджер сообщества", "#22C55E"),
		["ContentManager"] = ("Менеджер контента", "#84CC16"),
		["AcademyManager"] = ("Руководитель академии", "#06B6D4"),
		["Auditor"] = ("Аудитор", "#38BDF8"),
		["SupportAgent"] = ("Специалист поддержки", "#2DD4BF"),
		["Instructor"] = ("Инструктор", "#A78BFA"),
		["JuniorModerator"] = ("Младший модератор", "#FACC15"),
		["Analyst"] = ("Аналитик", "#38BDF8"),
		["Member"] = ("Участник", "#A78BFA"),
		["Guest"] = ("Гость", "#94A3B8")
	};

	public static string RussianName(string role)
	{
		if (!Values.TryGetValue(role, out (string, string) value))
		{
			return role;
		}
		return value.Item1;
	}

	public static string Color(string role)
	{
		if (!Values.TryGetValue(role, out (string, string) value))
		{
			return "#94A3B8";
		}
		return value.Item2;
	}
}
