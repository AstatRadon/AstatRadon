using System;
using System.CodeDom.Compiler;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace AstatRadon.Core.Validation;

public static partial class AccountValidation
{
	public static void ValidateUserName(string value)
	{
		if (!UserNamePattern().IsMatch(value))
		{
			throw new ArgumentException("Имя пользователя: 3–32 символа, латинские буквы, цифры и знак подчёркивания.");
		}
	}

	public static void ValidateEmail(string value)
	{
		if (value.Length > 254 || !MailAddress.TryCreate(value.Trim(), out MailAddress? result) || result is null || result.Address != value.Trim())
		{
			throw new ArgumentException("Введите корректный адрес электронной почты.");
		}
	}

	public static void ValidateNewPassword(string value)
	{
		int length = value.Length;
		if ((length < 8 || length > 256) ? true : false)
		{
			throw new ArgumentException("Пароль должен содержать от 8 до 256 символов.");
		}
	}

	[GeneratedRegex("\\A[a-zA-Z0-9_]{3,32}\\z")]
	private static partial Regex UserNamePattern();
}



