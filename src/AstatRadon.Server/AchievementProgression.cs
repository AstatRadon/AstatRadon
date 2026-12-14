using Npgsql;
using AstatRadon.Core.Models;

namespace AstatRadon.Server;

internal enum AchievementMetric
{
    TenureDays, Xp, AcademyCount, Course, CtfCount, CtfBeginner, CtfEasy, CtfMedium, CtfHard, CtfExpert,
    HelpfulTopics, HelpfulVotes, HelpfulReplies, ProfileFields, OwnerOnly, WinterCourse, LaunchCohort
}

internal sealed record AchievementDefinition(
    string Code, string Title, string Description, string Category, string Rarity,
    string Condition, string Icon, AchievementMetric Metric, int Target = 0,
    string? Key = null, bool Hidden = false, int XpReward = 0, bool Seasonal = false,
    bool Limited = false, string? AvailableUntil = null);

internal sealed record AchievementProgress(
    string? Code, string Title, string Description, string Category, string Rarity,
    string Condition, string Icon, int XpReward, int Progress, int Target,
    DateTimeOffset? EarnedAt, bool Hidden, bool Seasonal, bool Limited, string? AvailableUntil);

internal static class AchievementProgression
{
    public static IReadOnlyDictionary<string, AchievementDefinition> Catalog { get; } = BuildCatalog();

    public static async Task<IReadOnlyList<AchievementProgress>> EvaluateAsync(
        NpgsqlDataSource dataSource, Guid accountId, Guid? ownerAccountId, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var metrics = await ReadMetricsAsync(connection, transaction, accountId, cancellationToken);
        var earned = new Dictionary<string, DateTimeOffset>(StringComparer.Ordinal);
        await using (var existing = new NpgsqlCommand(
            "SELECT code,earned_at FROM astatradon.achievements WHERE account=$1", connection, transaction))
        {
            existing.Parameters.AddWithValue(accountId);
            await using var reader = await existing.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                earned[reader.GetString(0)] = reader.GetFieldValue<DateTimeOffset>(1);
        }

        foreach (var definition in Catalog.Values)
        {
            if (!MeetsCondition(definition, metrics, accountId, ownerAccountId) || earned.ContainsKey(definition.Code))
                continue;
            await using var insert = new NpgsqlCommand("""
                INSERT INTO astatradon.achievements(account,code,reason)
                VALUES($1,$2,$3) ON CONFLICT(account,code) DO NOTHING RETURNING code
                """, connection, transaction);
            insert.Parameters.AddWithValue(accountId);
            insert.Parameters.AddWithValue(definition.Code);
            insert.Parameters.AddWithValue("Verified condition: " + definition.Condition);
            if (await insert.ExecuteScalarAsync(cancellationToken) is string)
            {
                earned[definition.Code] = DateTimeOffset.UtcNow;
                if (definition.Code == "founder" && ownerAccountId is Guid owner)
                {
                    await using var audit = new NpgsqlCommand("""
                        INSERT INTO astatradon.admin_audit(actor,target,action,reason)
                        VALUES($1,$2,'achievement_awarded','founder: verified platform owner')
                        """, connection, transaction);
                    audit.Parameters.AddWithValue(owner);
                    audit.Parameters.AddWithValue(accountId);
                    await audit.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return Catalog.Values.Select(definition =>
        {
            var isEarned = earned.TryGetValue(definition.Code, out var earnedAt);
            int current = CurrentProgress(definition, metrics, accountId, ownerAccountId, isEarned);
            bool conceal = definition.Hidden && !isEarned;
            return new AchievementProgress(
                conceal ? null : definition.Code,
                conceal ? "Скрытое достижение" : definition.Title,
                conceal ? "Выполните особые условия, чтобы открыть это достижение." : definition.Description,
                definition.Category, conceal ? "Hidden" : definition.Rarity,
                conceal ? "Скрытое условие" : definition.Condition,
                conceal ? "lock-keyhole" : definition.Icon,
                definition.XpReward, current, definition.Target,
                isEarned ? earnedAt : null, conceal, definition.Seasonal, definition.Limited, definition.AvailableUntil);
        }).ToArray();
    }

    private static async Task<Metrics> ReadMetricsAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, Guid accountId, CancellationToken ct)
    {
        const string sql = """
            SELECT a.xp,a.created_at,
              (SELECT count(*)::int FROM astatradon.academy_completions c WHERE c.account=a.id),
              (SELECT array_agg(c.course) FROM astatradon.academy_completions c WHERE c.account=a.id),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id AND c.difficulty='Beginner'),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id AND c.difficulty='Easy'),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id AND c.difficulty='Medium'),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id AND c.difficulty='Hard'),
              (SELECT count(*)::int FROM astatradon.academy_ctf_completions c WHERE c.account=a.id AND c.difficulty='Expert'),
              (SELECT count(DISTINCT t.id)::int FROM astatradon.forum_topics t WHERE t.author=a.id AND t.deleted_at IS NULL
                 AND EXISTS(SELECT 1 FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.helpful)),
              (SELECT count(*)::int FROM astatradon.forum_votes v JOIN astatradon.forum_topics t ON t.id=v.topic
                 WHERE t.author=a.id AND t.deleted_at IS NULL AND v.helpful),
              (SELECT count(DISTINCT p.topic)::int FROM astatradon.forum_posts p JOIN astatradon.forum_topics t ON t.id=p.topic
                 WHERE p.author=a.id AND p.deleted_at IS NULL AND t.author<>a.id AND t.deleted_at IS NULL
                   AND EXISTS(SELECT 1 FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.helpful)),
              EXISTS(SELECT 1 FROM astatradon.academy_completions c WHERE c.account=a.id
                AND c.completed_at>=timestamptz '2026-12-01 00:00:00+00' AND c.completed_at<timestamptz '2027-03-01 00:00:00+00'),
              (a.public_id<=100 AND a.created_at<timestamptz '2027-01-01 00:00:00+00'),
              (SELECT (CASE WHEN NULLIF(btrim(p.display_name),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.about),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.specialization),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN jsonb_typeof(p.skills)='array' AND jsonb_array_length(p.skills)>0 THEN 1 ELSE 0 END +
                       CASE WHEN jsonb_typeof(p.languages)='array' AND jsonb_array_length(p.languages)>0 THEN 1 ELSE 0 END +
                       CASE WHEN jsonb_typeof(p.operating_systems)='array' AND jsonb_array_length(p.operating_systems)>0 THEN 1 ELSE 0 END +
                       CASE WHEN jsonb_typeof(p.interests)='array' AND jsonb_array_length(p.interests)>0 THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.github_url),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.experience),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.avatar_data),'') IS NOT NULL THEN 1 ELSE 0 END +
                       CASE WHEN NULLIF(btrim(p.banner_data),'') IS NOT NULL THEN 1 ELSE 0 END)::int
               FROM astatradon.profiles p WHERE p.account=a.id)
            FROM astatradon.accounts a WHERE a.id=$1 AND a.confirmed AND a.deleted_at IS NULL
            """;
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue(accountId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) throw new InvalidOperationException("Verified account record was not found.");
        var completedCourses = reader.IsDBNull(3) ? new HashSet<string>(StringComparer.Ordinal) :
            reader.GetFieldValue<string[]>(3).ToHashSet(StringComparer.Ordinal);
        return new Metrics(
            reader.GetInt64(0), reader.GetFieldValue<DateTimeOffset>(1), reader.GetInt32(2), completedCourses,
            reader.GetInt32(4), reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8), reader.GetInt32(9),
            reader.GetInt32(10), reader.GetInt32(11), reader.GetInt32(12), reader.GetBoolean(13),
            reader.GetBoolean(14), reader.IsDBNull(15) ? 0 : reader.GetInt32(15));
    }

    private static bool MeetsCondition(AchievementDefinition d, Metrics m, Guid accountId, Guid? ownerAccountId) => d.Metric switch
    {
        AchievementMetric.TenureDays => m.TenureDays >= d.Target,
        AchievementMetric.Xp => m.Xp >= d.Target,
        AchievementMetric.AcademyCount => m.AcademyCount >= d.Target,
        AchievementMetric.Course => d.Key is not null && m.Courses.Contains(d.Key),
        AchievementMetric.CtfCount => m.CtfCount >= d.Target,
        AchievementMetric.CtfBeginner => m.CtfBeginner >= d.Target,
        AchievementMetric.CtfEasy => m.CtfEasy >= d.Target,
        AchievementMetric.CtfMedium => m.CtfMedium >= d.Target,
        AchievementMetric.CtfHard => m.CtfHard >= d.Target,
        AchievementMetric.CtfExpert => m.CtfExpert >= d.Target,
        AchievementMetric.HelpfulTopics => m.HelpfulTopics >= d.Target,
        AchievementMetric.HelpfulVotes => m.HelpfulVotes >= d.Target,
        AchievementMetric.HelpfulReplies => m.HelpfulReplies >= d.Target,
        AchievementMetric.ProfileFields => m.ProfileFields >= d.Target,
        AchievementMetric.WinterCourse => m.WinterCourse && DateTimeOffset.UtcNow < DateTimeOffset.Parse("2027-03-01T00:00:00Z"),
        AchievementMetric.LaunchCohort => m.LaunchCohort && DateTimeOffset.UtcNow < DateTimeOffset.Parse("2027-01-01T00:00:00Z"),
        AchievementMetric.OwnerOnly => d.Key == "founder" && ownerAccountId == accountId,
        _ => false
    };

    private static int CurrentProgress(AchievementDefinition d, Metrics m, Guid accountId, Guid? ownerAccountId, bool earned) => d.Metric switch
    {
        AchievementMetric.TenureDays => Math.Min(m.TenureDays, d.Target),
        AchievementMetric.Xp => (int)Math.Min(m.Xp, d.Target),
        AchievementMetric.AcademyCount => Math.Min(m.AcademyCount, d.Target),
        AchievementMetric.Course => earned ? 1 : d.Key is not null && m.Courses.Contains(d.Key) ? 1 : 0,
        AchievementMetric.CtfCount => Math.Min(m.CtfCount, d.Target),
        AchievementMetric.CtfBeginner => Math.Min(m.CtfBeginner, d.Target),
        AchievementMetric.CtfEasy => Math.Min(m.CtfEasy, d.Target),
        AchievementMetric.CtfMedium => Math.Min(m.CtfMedium, d.Target),
        AchievementMetric.CtfHard => Math.Min(m.CtfHard, d.Target),
        AchievementMetric.CtfExpert => Math.Min(m.CtfExpert, d.Target),
        AchievementMetric.HelpfulTopics => Math.Min(m.HelpfulTopics, d.Target),
        AchievementMetric.HelpfulVotes => Math.Min(m.HelpfulVotes, d.Target),
        AchievementMetric.HelpfulReplies => Math.Min(m.HelpfulReplies, d.Target),
        AchievementMetric.ProfileFields => Math.Min(m.ProfileFields, d.Target),
        AchievementMetric.WinterCourse => m.WinterCourse ? 1 : 0,
        AchievementMetric.LaunchCohort => m.LaunchCohort ? 1 : 0,
        AchievementMetric.OwnerOnly => ownerAccountId == accountId ? 1 : 0,
        _ => 0
    };

    private static IReadOnlyDictionary<string, AchievementDefinition> BuildCatalog()
    {
        var list = new List<AchievementDefinition>
        {
            Def("first_trace","First Trace","Завершите первый учебный курс.","Академия","Common","academy","graduation-cap",AchievementMetric.AcademyCount,1),
            Def("network_hunter","Network Hunter","Завершите курс сетевой безопасности.","Академия","Rare","network-security","radar",AchievementMetric.Course,key:"network-security"),
            Def("code_master","Code Master","Завершите курс безопасного программирования.","Академия","Rare","programming","code-xml",AchievementMetric.Course,key:"programming"),
            Def("cyber_defender","Cyber Defender","Завершите курс веб-безопасности.","Академия","Epic","web-security","shield-check",AchievementMetric.Course,key:"web-security"),
            Def("digital_ghost","Digital Ghost","Завершите курс цифровой приватности.","Академия","Epic","digital-privacy","scan-eye",AchievementMetric.Course,key:"digital-privacy"),
            Def("early_access","Early Access","Владелец подтвердил участие в раннем доступе.","Особые","Rare","Вручено владельцем с записью в журнале аудита.","badge-check",AchievementMetric.OwnerOnly,hidden:true),
            Def("bug_hunter","Bug Hunter","Владелец подтвердил полезный отчёт об ошибке.","Особые","Epic","Вручено владельцем с записью в журнале аудита.","bug",AchievementMetric.OwnerOnly,hidden:true),
            Def("investigator","Investigator","Завершите курс основ OSINT.","Академия","Rare","osint-fundamentals","scan-search",AchievementMetric.Course,key:"osint-fundamentals"),
            Def("astat_veteran","ASTAT Veteran","Будьте зарегистрированы не менее года.","Аккаунт","Legendary","365 дней после создания аккаунта.","calendar-check",AchievementMetric.TenureDays,365),
            Def("founder","Founder","Подтверждённый владелец платформы.","Особые","Unique","Подтверждённая роль Owner в конфигурации сервера.","crown",AchievementMetric.OwnerOnly,key:"founder",hidden:true)
        };

        AddSeries(list, AchievementMetric.TenureDays, "tenure", "Аккаунт", "calendar-days", "Дней с подтверждённой регистрации.",
            [(7,"First Week","Uncommon"),(30,"One Month","Uncommon"),(90,"Quarter Year","Rare"),(180,"Half Year","Epic"),(730,"Two Year Veteran","Legendary"),(1095,"Three Year Veteran","Mythic")]);
        AddSeries(list, AchievementMetric.Xp, "xp", "Развитие", "sparkles", "Подтверждённый сервером суммарный опыт.",
            [(100,"First Hundred","Common"),(250,"Rising Analyst","Uncommon"),(500,"Field Learner","Uncommon"),(750,"Focused Researcher","Rare"),(1000,"Knowledge Seeker","Rare"),(1500,"Advanced Analyst","Epic"),(2500,"Senior Analyst","Epic"),(5000,"Principal Analyst","Legendary"),(10000,"Master Analyst","Mythic"),(20000,"Grandmaster","Mythic"),(30000,"Veteran Scholar","Mythic"),(50000,"Astat Luminary","Unique"),(100000,"Astat Paragon","Unique")]);
        AddSeries(list, AchievementMetric.AcademyCount, "academy", "Академия", "graduation-cap", "Количество уникальных завершённых курсов.",
            [(2,"Curious Student","Common"),(3,"Dedicated Student","Uncommon"),(5,"Academy Scholar","Rare"),(7,"Advanced Scholar","Epic"),(9,"Academy Graduate","Legendary")]);
        AddCourse(list, "ethical-hacking", "Ethical Operator", "Завершите курс этичного тестирования.", "shield", "Rare");
        AddCourse(list, "digital-forensics", "Evidence Keeper", "Завершите курс цифровой криминалистики.", "fingerprint", "Rare");
        AddCourse(list, "linux-fundamentals", "Linux Practitioner", "Завершите курс основ Linux.", "terminal", "Uncommon");
        AddCourse(list, "ctf-challenges", "Challenge Tactician", "Завершите вводный курс CTF.", "flag-triangle-right", "Rare");
        AddSeries(list, AchievementMetric.CtfCount, "ctf", "CTF", "flag", "Количество решённых уникальных учебных задач.",
            [(1,"First Flag","Common"),(2,"Lab Explorer","Rare"),(5,"Lab Finisher","Epic")]);
        AddSeries(list, AchievementMetric.CtfBeginner, "ctf_beginner", "CTF", "flag", "Решённые задания начального уровня.", [(1,"Offline Lab Starter","Common")]);
        AddSeries(list, AchievementMetric.CtfEasy, "ctf_easy", "CTF", "flag", "Решённые задачи уровня Easy.", [(1,"Easy Solver","Common")]);
        AddSeries(list, AchievementMetric.CtfMedium, "ctf_medium", "CTF", "flag", "Решённые задачи уровня Medium.", [(1,"Evidence Analyst","Rare")]);
        AddSeries(list, AchievementMetric.CtfHard, "ctf_hard", "CTF", "flag", "Решённые задачи уровня Hard.", [(1,"Hard Challenge Solver","Legendary")]);
        AddSeries(list, AchievementMetric.CtfExpert, "ctf_expert", "CTF", "flag", "Решённые задания экспертного уровня.", [(1,"Timeline Correlator","Mythic")]);
        AddSeries(list, AchievementMetric.HelpfulTopics, "helpful_topics", "Сообщество", "thumbs-up", "Ваши темы с хотя бы одной отметкой «Полезно» от другого аккаунта.",
            [(1,"Useful Topic","Uncommon"),(2,"Research Contributor","Rare"),(5,"Trusted Researcher","Epic"),(10,"Community Reference","Legendary"),(25,"Knowledge Beacon","Mythic")]);
        AddSeries(list, AchievementMetric.HelpfulVotes, "helpful_votes", "Сообщество", "heart-handshake", "Полученные отметки «Полезно» на ваших темах.",
            [(1,"First Helpful Vote","Uncommon"),(3,"Helpful Voice","Rare"),(5,"Reliable Contributor","Epic"),(10,"Trusted Source","Legendary"),(25,"Community Mentor","Mythic")]);
        AddSeries(list, AchievementMetric.HelpfulReplies, "helpful_replies", "Сообщество", "messages-square", "Ваши ответы в чужих темах, отмеченных другими участниками как полезные.",
            [(1,"Helpful Reply","Uncommon"),(3,"Research Guide","Rare"),(5,"Discussion Mentor","Epic")]);
        AddSeries(list, AchievementMetric.ProfileFields, "profile", "Профиль", "contact-round", "Заполненные поля профиля; изображения учитываются отдельно.",
            [(4,"Profile Started","Common"),(7,"Profile Curated","Uncommon"),(10,"Complete Profile","Rare")]);
        list.Add(new AchievementDefinition("winter_learner", "Winter Learner", "Завершите курс Академии в зимнем сезоне 2026–2027.",
            "Сезонные", "Rare", "Подтверждённое завершение курса с 1 декабря 2026 по 28 февраля 2027 UTC.",
            "snowflake", AchievementMetric.WinterCourse, 1, Seasonal:true, AvailableUntil:"2027-03-01T00:00:00Z"));
        list.Add(new AchievementDefinition("launch_cohort", "Launch Cohort", "Войдите в первую сотню подтверждённых аккаунтов платформы.",
            "Ограниченные", "Unique", "Публичный номер аккаунта не выше 100; награда доступна до 1 января 2027 UTC.",
            "rocket", AchievementMetric.LaunchCohort, 1, Limited:true, AvailableUntil:"2027-01-01T00:00:00Z"));

        if (list.Count < 60 || list.Select(item => item.Code).Distinct(StringComparer.Ordinal).Count() != list.Count)
            throw new InvalidOperationException("Achievement catalog must contain at least 60 unique definitions.");
        return list.ToDictionary(item => item.Code, StringComparer.Ordinal);
    }

    private static void AddCourse(List<AchievementDefinition> list, string id, string title, string description, string icon, string rarity)
    {
        var courseTitle = id switch
        {
            "osint-fundamentals" => "OSINT Fundamentals",
            "ethical-hacking" => "Ethical Hacking",
            "digital-forensics" => "Digital Forensics",
            "linux-fundamentals" => "Linux Fundamentals",
            "ctf-challenges" => "CTF Challenges",
            _ => id
        };
        var condition = $"Завершите курс «{AcademyDisplayText.CourseTitle(courseTitle)}».";
        list.Add(Def("course_" + id.Replace('-', '_'), title, description, "Академия", rarity, condition, icon, AchievementMetric.Course, key:id));
    }

    private static void AddSeries(List<AchievementDefinition> list, AchievementMetric metric, string prefix, string category, string icon, string condition, (int Target, string Title, string Rarity)[] levels)
    {
        foreach (var level in levels)
            list.Add(Def($"{prefix}_{level.Target}", level.Title, condition, category, level.Rarity,
                $"{condition} Порог: {level.Target}.", icon, metric, level.Target));
    }

    private static AchievementDefinition Def(string code, string title, string description, string category, string rarity,
        string condition, string icon, AchievementMetric metric, int target = 1, string? key = null, bool hidden = false) =>
        new(code, title, description, category, rarity, condition, icon, metric, target, key, hidden);

    private sealed record Metrics(long Xp, DateTimeOffset CreatedAt, int AcademyCount, HashSet<string> Courses,
        int CtfCount, int CtfBeginner, int CtfEasy, int CtfMedium, int CtfHard, int CtfExpert,
        int HelpfulTopics, int HelpfulVotes,
        int HelpfulReplies, bool WinterCourse, bool LaunchCohort, int ProfileFields)
    {
        public int TenureDays => Math.Max(0, (int)(DateTimeOffset.UtcNow - CreatedAt).TotalDays);
    }
}
