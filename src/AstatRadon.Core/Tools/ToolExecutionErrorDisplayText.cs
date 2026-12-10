using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Xml;

namespace AstatRadon.Core.Tools;

public static class ToolExecutionErrorDisplayText
{
	public static string Describe(Exception error)
	{
		ArgumentNullException.ThrowIfNull(error);

		return error switch
		{
			JsonException => "Некорректный JSON. Проверьте синтаксис и повторите попытку.",
			XmlException => "Некорректный XML. Проверьте структуру и повторите попытку.",
			InvalidDataException => "Данные не поддерживаются или превышают разрешённый размер.",
			IOException => "Не удалось прочитать или сохранить локальные данные.",
			HttpRequestException => "Внешний источник временно недоступен. Проверьте подключение.",
			FormatException or ArgumentException => "Проверьте введённые данные и формат инструмента.",
			_ => "Не удалось выполнить операцию. Проверьте ввод и повторите попытку."
		};
	}
}
