namespace AstatRadon.Core.Tools;

public enum WebAttackSimulatorScenario
{
    SqlInjection,
    CrossSiteScripting,
    ServerSideRequestForgery,
    InsecureDirectObjectReference,
    CrossSiteRequestForgery
}

public sealed record WebAttackSimulatorProbe(string Key, string Label);
public sealed record WebAttackSimulatorResult(string Scenario, string SimulatedEffect, string DefensiveControl);

/// <summary>
/// Deterministic, in-memory teaching models. Inputs are fixed labels; no SQL, HTML,
/// network request, browser script, cookie, or real account data is processed.
/// </summary>
public static class WebAttackSimulator
{
    public static IReadOnlyList<WebAttackSimulatorProbe> GetProbes(WebAttackSimulatorScenario scenario) => scenario switch
    {
        WebAttackSimulatorScenario.SqlInjection =>
        [new("literal", "Обычная строка"), new("boundary", "Синтетический маркер границы запроса")],
        WebAttackSimulatorScenario.CrossSiteScripting =>
        [new("plain", "Обычный текст"), new("tag-marker", "Синтетический маркер разметки")],
        WebAttackSimulatorScenario.ServerSideRequestForgery =>
        [new("public", "Синтетический публичный адрес"), new("private", "Синтетический внутренний адрес")],
        WebAttackSimulatorScenario.InsecureDirectObjectReference =>
        [new("own", "Синтетическая собственная запись"), new("other", "Синтетическая запись другого пользователя")],
        WebAttackSimulatorScenario.CrossSiteRequestForgery =>
        [new("same-origin", "Синтетическая форма того же источника"), new("cross-site", "Синтетическая форма другого источника")],
        _ => throw new ArgumentOutOfRangeException(nameof(scenario))
    };

    public static WebAttackSimulatorResult Run(WebAttackSimulatorScenario scenario, bool protectedMode, string? probeKey)
    {
        var probes = GetProbes(scenario);
        if (probeKey is null || !probes.Any(probe => string.Equals(probe.Key, probeKey, StringComparison.Ordinal)))
            throw new ArgumentException("Выберите один из встроенных синтетических вариантов.", nameof(probeKey));

        var effect = scenario switch
        {
            WebAttackSimulatorScenario.SqlInjection => probeKey == "literal"
                ? "Обычная строка вернула одну условную запись."
                : protectedMode
                    ? "Маркер обработан как данные; условная структура запроса не изменилась."
                    : "В уязвимой модели условная логика изменилась и вернула дополнительные синтетические записи.",
            WebAttackSimulatorScenario.CrossSiteScripting => probeKey == "plain"
                ? "Обычный текст показан как текст."
                : protectedMode
                    ? "Маркер показан как закодированный текст; выполнения разметки не было."
                    : "В уязвимой модели браузер мог бы интерпретировать маркер как разметку; здесь ничего не исполнялось.",
            WebAttackSimulatorScenario.ServerSideRequestForgery => probeKey == "public"
                ? "Синтетический публичный адрес прошёл условную проверку области; сетевой запрос не отправлялся."
                : protectedMode
                    ? "Синтетический внутренний адрес отклонён проверкой назначения; сетевой запрос не отправлялся."
                    : "Уязвимая модель попыталась бы обратиться к внутреннему адресу; сетевой запрос не отправлялся.",
            WebAttackSimulatorScenario.InsecureDirectObjectReference => probeKey == "own"
                ? "Синтетическая собственная запись доступна."
                : protectedMode
                    ? "Доступ к чужой синтетической записи отклонён проверкой владельца."
                    : "Уязвимая модель вернула бы чужую синтетическую запись.",
            WebAttackSimulatorScenario.CrossSiteRequestForgery => probeKey == "same-origin"
                ? "Синтетическое действие того же источника прошло проверку."
                : protectedMode
                    ? "Синтетическое межсайтовое действие отклонено проверкой CSRF-токена и контекста cookie."
                    : "Уязвимая модель приняла бы синтетическое межсайтовое действие.",
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };

        var control = scenario switch
        {
            WebAttackSimulatorScenario.SqlInjection => "Используйте параметризованные запросы и минимальные права БД.",
            WebAttackSimulatorScenario.CrossSiteScripting => "Кодируйте вывод для конкретного HTML-контекста и задайте CSP как дополнительный слой.",
            WebAttackSimulatorScenario.ServerSideRequestForgery => "Применяйте строгий список разрешённых назначений и блокируйте внутренние диапазоны на сетевом уровне.",
            WebAttackSimulatorScenario.InsecureDirectObjectReference => "Проверяйте авторизацию и владение объектом на сервере для каждого запроса.",
            WebAttackSimulatorScenario.CrossSiteRequestForgery => "Проверяйте непредсказуемый CSRF-токен и настройте подходящий SameSite для cookie.",
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };
        return new WebAttackSimulatorResult(scenario.ToString(), effect, control);
    }
}

// A learner predicts the effect of a built-in probe before seeing the model result.
public sealed record WebLabAssessment(bool Correct, string Explanation, WebAttackSimulatorResult Result);

public static class WebLabExercise
{
    public static WebLabAssessment Assess(WebAttackSimulatorScenario scenario, bool protectedMode,
        string probeKey, bool predictedRisk)
    {
        var probes = WebAttackSimulator.GetProbes(scenario);
        var result = WebAttackSimulator.Run(scenario, protectedMode, probeKey);
        bool risk = !protectedMode && string.Equals(probeKey, probes[1].Key, StringComparison.Ordinal);
        return new(predictedRisk == risk,
            risk ? "В этой модели опасный вариант принят без защиты."
                 : "В этой модели опасное действие не произошло.", result);
    }
}

// Tracks the latest answer for each built-in exercise in the current local session.
public sealed class WebLabSession
{
    private readonly Dictionary<(WebAttackSimulatorScenario Scenario, bool Protected, string Probe), bool> answers = new();

    public int Completed => answers.Count;
    public int Correct => answers.Values.Count(correct => correct);
    public int Total => Enum.GetValues<WebAttackSimulatorScenario>()
        .Sum(scenario => WebAttackSimulator.GetProbes(scenario).Count * 2);

    public WebLabAssessment Answer(WebAttackSimulatorScenario scenario, bool protectedMode, string probeKey, bool prediction)
    {
        var result = WebLabExercise.Assess(scenario, protectedMode, probeKey, prediction);
        answers[(scenario, protectedMode, probeKey)] = result.Correct;
        return result;
    }

    public int CompletedFor(WebAttackSimulatorScenario scenario) =>
        answers.Keys.Count(key => key.Scenario == scenario);

    public (WebAttackSimulatorScenario Scenario, bool Protected, string Probe)? NextUnanswered()
    {
        foreach (var scenario in Enum.GetValues<WebAttackSimulatorScenario>())
            foreach (var probe in WebAttackSimulator.GetProbes(scenario))
                foreach (var mode in new[] { true, false })
                    if (!answers.ContainsKey((scenario, mode, probe.Key)))
                        return (scenario, mode, probe.Key);
        // Revisit incorrect answers after the first pass.
        foreach (var scenario in Enum.GetValues<WebAttackSimulatorScenario>())
            foreach (var probe in WebAttackSimulator.GetProbes(scenario))
                foreach (var mode in new[] { true, false })
                    if (answers.TryGetValue((scenario, mode, probe.Key), out var correct) && !correct)
                        return (scenario, mode, probe.Key);
        return null;
    }

    public int CorrectFor(WebAttackSimulatorScenario scenario) =>
        answers.Count(pair => pair.Key.Scenario == scenario && pair.Value);

    public sealed record ProgressEntry(
        [property: System.Text.Json.Serialization.JsonRequired] WebAttackSimulatorScenario Scenario,
        [property: System.Text.Json.Serialization.JsonRequired] bool Protected,
        [property: System.Text.Json.Serialization.JsonRequired] string Probe,
        [property: System.Text.Json.Serialization.JsonRequired] bool Correct);
    public sealed record ProgressFile(
        [property: System.Text.Json.Serialization.JsonRequired] int Version,
        [property: System.Text.Json.Serialization.JsonRequired] ProgressEntry[] Entries);

    public string ExportProgress() => System.Text.Json.JsonSerializer.Serialize(new ProgressFile(1,
        answers.Select(pair => new ProgressEntry(pair.Key.Scenario, pair.Key.Protected, pair.Key.Probe, pair.Value)).ToArray()));

    public void ImportProgress(string json)
    {
        if (json.Length > 16384) throw new ArgumentException("Progress file is too large.");
        var file = System.Text.Json.JsonSerializer.Deserialize<ProgressFile>(json, new System.Text.Json.JsonSerializerOptions
        {
            UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
            AllowDuplicateProperties = false,
            MaxDepth = 8
        });
        if (file is null || file.Version != 1 || file.Entries is null || file.Entries.Length > Total)
            throw new ArgumentException("Invalid progress file.");
        var imported = new Dictionary<(WebAttackSimulatorScenario Scenario, bool Protected, string Probe), bool>();
        foreach (var entry in file.Entries)
        {
            if (entry is null || !Enum.IsDefined(entry.Scenario) ||
                !WebAttackSimulator.GetProbes(entry.Scenario).Any(probe => probe.Key == entry.Probe) ||
                !imported.TryAdd((entry.Scenario, entry.Protected, entry.Probe), entry.Correct))
                throw new ArgumentException("Invalid or duplicate progress entry.");
        }
        foreach (var pair in imported) answers[pair.Key] = pair.Value;
    }

    public void Reset() => answers.Clear();
}
