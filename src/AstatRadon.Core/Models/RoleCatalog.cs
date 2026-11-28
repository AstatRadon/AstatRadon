using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

public static class RoleCatalog
{
	private static readonly IReadOnlyDictionary<string, (string Name, string Color)> Values = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
	{
		["Owner"] = ("Владелец", "#FF4B36"),
		["Admin"] = ("Администратор", "#F97316"),
		["Moderator"] = ("Модератор", "#EAB308"),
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
