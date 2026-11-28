using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace AstatRadon.Core.Tools;

public static class PasswordGenerator
{
	public static string[] Generate(PasswordOptions options)
	{
		int length = options.Length;
		bool flag = ((length < 1 || length > 1024) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int count = options.Count;
			bool flag3 = ((count < 1 || count > 100) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			throw new ArgumentException("Длина: 1–1024, количество: 1–100.");
		}
		List<string> groups = new List<string>();
		if (options.Upper)
		{
			groups.Add("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
		}
		if (options.Lower)
		{
			groups.Add("abcdefghijklmnopqrstuvwxyz");
		}
		if (options.Digits)
		{
			groups.Add("0123456789");
		}
		if (options.Symbols)
		{
			groups.Add("!@#$%^&*()-_=+[]{};:,.?/~");
		}
		if (options.ExcludeAmbiguous)
		{
			groups = groups.Select((string g) => new string(g.Where((char c) => !"Il1O0o|".Contains(c)).ToArray())).ToList();
		}
		if (groups.Count == 0 || options.Length < groups.Count)
		{
			throw new ArgumentException("Выберите алфавит и длину не меньше числа выбранных групп.");
		}
		string alphabet = string.Concat(groups);
		return Enumerable.Range(0, options.Count).Select((int _) =>
		{
			char[] array = new char[options.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
			}
			for (int j = 0; j < groups.Count; j++)
			{
				array[j] = groups[j][RandomNumberGenerator.GetInt32(groups[j].Length)];
			}
			for (int num = array.Length - 1; num > 0; num--)
			{
				int @int = RandomNumberGenerator.GetInt32(num + 1);
				ref char reference = ref array[num];
				ref char reference2 = ref array[@int];
				char c = array[@int];
				char c2 = array[num];
				reference = c;
				reference2 = c2;
			}
			return new string(array);
		}).ToArray();
	}
}
