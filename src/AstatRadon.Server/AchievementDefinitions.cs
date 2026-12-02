namespace AstatRadon.Server;

internal enum AchievementMetric
{
    AccountAgeDays,
    TotalXp,
    AcademyCourseCount,
    AcademyCourse,
    CtfCount,
    CtfChallenge,
    CtfDifficulty,
    HelpfulVotesReceived,
    HelpfulTopicsByCategory,
    ProfileFields,
    SeasonalXp,
    FieldReady,
    MultiTopicHelper
}

internal sealed record AchievementDefinition(
    string Code,
    string Title,
    string Description,
    string Category,
    string Rarity,
    string Icon,
    string Criteria,
    AchievementMetric? Metric = null,
    string? Filter = null,
    long Target = 0,
    bool Manual = false,
    bool Hidden = false,
    bool Limited = false,
    DateTimeOffset? AvailableFrom = null,
    DateTimeOffset? AvailableUntil = null);

internal static class AchievementDefinitions
{
    private static readonly DateTimeOffset SeasonStart = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset SeasonEnd = new(2027, 2, 1, 0, 0, 0, TimeSpan.Zero);

    public static IReadOnlyList<AchievementDefinition> All { get; } = Build();
    public static IReadOnlyDictionary<string, AchievementDefinition> ByCode { get; } =
        All.ToDictionary(x => x.Code, StringComparer.Ordinal);

    private static IReadOnlyList<AchievementDefinition> Build()
    {
        var rows = new List<AchievementDefinition>();
        void Add(string code, string title, string description, string category, string rarity,
            string criteria, AchievementMetric? metric = null, long target = 0, string? filter = null,
            bool manual = false, bool hidden = false, bool limited = false,
            DateTimeOffset? from = null, DateTimeOffset? until = null) =>
            rows.Add(new(code, title, description, category, rarity, code, criteria, metric, filter,
                target, manual, hidden, limited, from, until));

        Add("founder", "Основатель", "Подтверждённый владелец платформы.", "Особые", "Unique",
            "Назначается только владельцу платформы.", manual: true, hidden: true);
        Add("early_access", "Первопроходец", "Раннее участие подтверждено владельцем.", "Особые", "Legendary",
            "Решение владельца с указанным основанием.", manual: true);
        Add("bug_hunter", "Исследователь безопасности", "Полезный отчёт об ошибке подтверждён владельцем.", "Особые", "Epic",
            "Подтверждённый владельцем отчёт с указанным основанием.", manual: true);
        Add("responsible_disclosure", "Ответственное раскрытие", "Ответственное раскрытие уязвимости подтверждено владельцем.", "Особые", "Mythic",
            "Решение владельца после проверки раскрытия.", manual: true, hidden: true);
        Add("official_partner", "Официальный партнёр", "Партнёрство подтверждено владельцем.", "Особые", "Unique",
            "Решение владельца с указанным основанием.", manual: true, hidden: true);
        Add("unique_contribution", "Уникальный вклад", "Исключительный вклад подтверждён владельцем.", "Особые", "Mythic",
            "Решение владельца с указанным основанием.", manual: true, hidden: true);
        Add("closed_beta", "Закрытая бета", "Участие в закрытом тестировании подтверждено владельцем.", "Особые", "Legendary",
            "Решение владельца с указанным основанием.", manual: true, hidden: true, limited: true);
        Add("platform_developer", "Разработчик платформы", "Вклад в разработку подтверждён владельцем.", "Особые", "Unique",
            "Решение владельца с указанным основанием.", manual: true, hidden: true);

        Add("first_trace", "Первый урок", "Завершён первый курс Academy.", "Академия", "Common",
            "Завершить один курс Academy.", AchievementMetric.AcademyCourseCount, 1);
        var courses = new (string Id, string Code, string Title, string Description, string Rarity)[]
        {
            ("osint-fundamentals", "investigator", "Исследователь OSINT", "Завершён курс OSINT Fundamentals.", "Rare"),
            ("ethical-hacking", "ethical_hacker", "Этичный тестировщик", "Завершён курс Ethical Hacking.", "Rare"),
            ("digital-forensics", "forensics_analyst", "Аналитик цифровых следов", "Завершён курс Digital Forensics.", "Epic"),
            ("network-security", "network_hunter", "Сетевой аналитик", "Завершён курс Network Security.", "Rare"),
            ("web-security", "cyber_defender", "Защитник веб-систем", "Завершён курс Web Security.", "Epic"),
            ("linux-fundamentals", "linux_operator", "Оператор Linux", "Завершён курс Linux Fundamentals.", "Uncommon"),
            ("programming", "code_master", "Мастер кода", "Завершён курс Programming.", "Epic"),
            ("ctf-challenges", "ctf_student", "Ученик CTF", "Завершён курс CTF Challenges.", "Uncommon"),
            ("digital-privacy", "digital_ghost", "Цифровая приватность", "Завершён курс Digital Privacy.", "Epic")
        };
        foreach (var course in courses)
            Add(course.Code, course.Title, course.Description, "Академия", course.Rarity,
                $"Завершить курс {course.Id} с правильным ответом.", AchievementMetric.AcademyCourse,
                1, course.Id);
        Add("academy_analyst", "Ученик", "Завершены три курса Academy.", "Академия", "Uncommon",
            "Завершить три разных курса.", AchievementMetric.AcademyCourseCount, 3);
        Add("academy_specialist", "Специалист", "Завершены пять курсов Academy.", "Академия", "Rare",
            "Завершить пять разных курсов.", AchievementMetric.AcademyCourseCount, 5);
        Add("academy_graduate", "Выпускник", "Завершены все девять опубликованных курсов Academy.", "Академия", "Legendary",
            "Завершить все девять курсов из каталога.", AchievementMetric.AcademyCourseCount, 9);

        var challenges = new (string Id, string Title, string Description, string Rarity)[]
        {
            ("lab-auth-source", "След аутентификации", "Решена лабораторная задача Authentication Log.", "Common"),
            ("lab-evidence-sha256", "Целостность доказательства", "Решена лабораторная задача Evidence Integrity.", "Rare"),
            ("lab-auth-pattern", "Анализ шаблона", "Решена лабораторная задача Authentication Pattern.", "Epic")
        };
        foreach (var challenge in challenges)
            Add("ctf_" + challenge.Id.Replace("lab-", "", StringComparison.Ordinal).Replace('-', '_'),
                challenge.Title, challenge.Description, "CTF", challenge.Rarity,
                $"Отправить правильный ответ для {challenge.Id}.", AchievementMetric.CtfChallenge, 1, challenge.Id);
        Add("ctf_first_flag", "Первый флаг", "Решена первая CTF-задача.", "CTF", "Uncommon",
            "Решить одну из проверяемых CTF-задач.", AchievementMetric.CtfCount, 1);
        Add("ctf_all_labs", "Мастер CTF", "Решены все три опубликованные CTF-задачи.", "CTF", "Legendary",
            "Решить все три опубликованные CTF-задачи.", AchievementMetric.CtfCount, 3);
        foreach (var difficulty in new[] { ("Easy", "Начинающий CTF"), ("Medium", "Аналитик CTF"), ("Hard", "Эксперт CTF") })
            Add("ctf_difficulty_" + difficulty.Item1.ToLowerInvariant(), difficulty.Item2,
                $"Решена CTF-задача сложности {difficulty.Item1}.", "CTF",
                difficulty.Item1 == "Hard" ? "Epic" : "Rare",
                $"Решить проверяемую CTF-задачу сложности {difficulty.Item1}.",
                AchievementMetric.CtfDifficulty, 1, difficulty.Item1);

        foreach (var milestone in new (int Days, string Code, string Title, string Rarity)[]
        {
            (7, "community_week", "Первая неделя", "Common"),
            (30, "community_month", "Месяц в сообществе", "Uncommon"),
            (90, "community_quarter", "Квартал в сообществе", "Rare"),
            (180, "community_half_year", "Полгода вместе", "Epic"),
            (365, "astat_veteran", "Ветеран ASTAT", "Legendary"),
            (730, "community_two_years", "Два года вместе", "Mythic"),
            (1095, "community_three_years", "Три года вместе", "Unique")
        })
            Add(milestone.Code, milestone.Title, $"Подтверждённая регистрация не менее {milestone.Days} дней.",
                "Аккаунт", milestone.Rarity, $"Аккаунт зарегистрирован не менее {milestone.Days} дней назад.",
                AchievementMetric.AccountAgeDays, milestone.Days);

        foreach (var milestone in new (int Xp, string Code, string Title, string Rarity)[]
        {
            (100, "rank_recruit", "Новобранец", "Common"),
            (500, "rank_operator", "Оператор", "Uncommon"),
            (1000, "rank_analyst", "Аналитик", "Rare"),
            (2500, "rank_specialist", "Специалист ASTAT", "Epic"),
            (5000, "rank_legend", "Легенда ASTAT", "Legendary")
        })
            Add(milestone.Code, milestone.Title, $"Набрано {milestone.Xp} XP за подтверждённые сервером задания.",
                "Ранг", milestone.Rarity, $"Набрать не менее {milestone.Xp} подтверждённых XP.",
                AchievementMetric.TotalXp, milestone.Xp);

        foreach (var milestone in new (int Count, string Code, string Title, string Rarity)[]
        {
            (1, "forum_first_helpful", "Первый полезный ответ", "Common"),
            (3, "forum_three_helpful", "Помощник сообщества", "Uncommon"),
            (10, "forum_ten_helpful", "Надёжный советник", "Rare"),
            (25, "forum_twentyfive_helpful", "Наставник", "Epic"),
            (50, "forum_fifty_helpful", "Хранитель сообщества", "Legendary")
        })
            Add(milestone.Code, milestone.Title, $"Получено {milestone.Count} полезных голосов на активных темах форума.",
                "Сообщество", milestone.Rarity, $"Получить полезные голоса от участников на своих активных темах (порог {milestone.Count}).",
                AchievementMetric.HelpfulVotesReceived, milestone.Count);

        foreach (var category in new (string Key, string Label)[]
        {
            ("General", "Общие темы"), ("OSINT Research", "OSINT-исследования"), ("Red Team", "Red Team"),
            ("Blue Team", "Blue Team"), ("Digital Forensics", "Цифровая криминалистика"),
            ("Programming", "Программирование"), ("Tool Requests", "Инструменты"),
            ("Bug Reports", "Отчёты об ошибках"), ("Showcase", "Демонстрации")
        })
            Add("forum_helpful_" + Slug(category.Key), category.Label, $"Полезный вклад в категории «{category.Label}».",
                "Сообщество", "Rare", $"Получить хотя бы один полезный голос на своей активной теме в категории «{category.Label}».",
                AchievementMetric.HelpfulTopicsByCategory, 1, category.Key);
        Add("forum_multidiscipline", "Многопрофильный наставник", "Полезные ответы отмечены в пяти категориях форума.",
            "Сообщество", "Epic", "Получить полезные голоса на темах минимум в пяти разных категориях.",
            AchievementMetric.MultiTopicHelper, 5);

        foreach (var milestone in new (int Count, string Code, string Title)[]
        {
            (4, "profile_contributor", "Профиль исследователя"),
            (7, "profile_practitioner", "Профиль специалиста"),
            (10, "profile_complete", "Полный профиль")
        })
            Add(milestone.Code, milestone.Title, $"Заполнено не менее {milestone.Count} разделов публичного профиля.",
                "Identity", milestone.Count == 10 ? "Epic" : "Uncommon",
                $"Заполнить минимум {milestone.Count} непустых разделов профиля.", AchievementMetric.ProfileFields, milestone.Count);

        foreach (var season in new (long Xp, string Code, string Title, string Rarity)[]
        {
            (100, "season_2026_q4_100", "Старт сезона", "Common"),
            (250, "season_2026_q4_250", "Ритм сезона", "Uncommon"),
            (500, "season_2026_q4_500", "Сезонный аналитик", "Rare"),
            (750, "season_2026_q4_750", "Сезонный специалист", "Epic"),
            (1000, "season_2026_q4_1000", "Сезонный эксперт", "Legendary"),
            (1500, "season_2026_q4_1500", "Сезонный мастер", "Mythic"),
            (2500, "season_2026_q4_2500", "Легенда сезона", "Unique")
        })
            Add(season.Code, season.Title, $"Набрать {season.Xp} XP в сезоне 2026–27.", "Сезон 2026–27",
                season.Rarity, $"Набрать {season.Xp} XP за проверяемые задания с 1 декабря 2026 по 31 января 2027.",
                AchievementMetric.SeasonalXp, season.Xp, limited: true, from: SeasonStart, until: SeasonEnd);

        Add("field_ready", "Готов к практике", "Завершены все курсы Academy и все опубликованные CTF-лаборатории.",
            "Академия", "Mythic", "Завершить 9 курсов Academy и 3 CTF-задачи.", AchievementMetric.FieldReady, 1);

        return rows;
    }

    private static string Slug(string value) => new(value.ToLowerInvariant()
        .Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
}
