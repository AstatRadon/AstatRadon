namespace AstatRadon.Core.Models;

/// <summary>Russian presentation labels for stable local note keys and title prefixes.</summary>
public static class LocalNoteDisplayText
{
    public static string Title(string? value)
    {
        if (string.IsNullOrEmpty(value)) return value ?? "";

        foreach (var (stored, display) in new (string Stored, string Display)[]
        {
            ("Case · ", "Кейс · "),
            ("Research · ", "Исследование · "),
            ("Entity · ", "Сущность · "),
            ("Evidence · ", "Доказательство · ")
        })
        {
            if (value.StartsWith(stored, StringComparison.OrdinalIgnoreCase))
                return display + value[stored.Length..];
        }

        return value;
    }

    public static string Kind(string? value) => value switch
    {
        "Case" => "Кейс",
        "Note" => "Заметка",
        "Evidence" => "Доказательство",
        _ => value ?? "Неизвестный тип"
    };

    public static string Status(string? value) => value switch
    {
        "Open" => "Открыт",
        "Active" => "В работе",
        "On Hold" => "Приостановлен",
        "Resolved" => "Решён",
        "Closed" => "Закрыт",
        _ => value ?? "Неизвестный статус"
    };

    public static string Priority(string? value) => value switch
    {
        "Low" => "Низкий",
        "Normal" => "Обычный",
        "High" => "Высокий",
        "Critical" => "Критический",
        _ => value ?? "Неизвестный приоритет"
    };
}
