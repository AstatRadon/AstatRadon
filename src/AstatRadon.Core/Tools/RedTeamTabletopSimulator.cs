namespace AstatRadon.Core.Tools;

public enum RedTeamTabletopFinding
{
    NotReviewed = 0,
    Observed = 1,
    NotObserved = 2,
    OutOfScope = 3
}

public sealed record RedTeamTabletopStep(
    string TechniqueId,
    string TechniqueName,
    string SyntheticEvent,
    string ReviewPrompt);

public sealed record RedTeamTabletopAssessment(
    int Observed,
    int NotObserved,
    int OutOfScope,
    int NotReviewed);

public static class RedTeamTabletopSimulator
{
    private static readonly RedTeamTabletopStep[] ScenarioSteps =
    [
        new("T1566", "Phishing", "Синтетическое уведомление о подозрительном сообщении; содержимое и адреса отсутствуют.", "Сможет ли ответственный аналитик подтвердить поступление и зафиксировать сообщение без открытия вложений или перехода по ссылкам?"),
        new("T1078", "Valid Accounts", "Синтетическое событие входа учебной учётной записи с нетипичного устройства; учётные данные не заданы.", "Проверяются ли MFA, контекст входа и процедура блокировки или отзыва сессии?"),
        new("T1059", "Command and Scripting Interpreter", "Синтетическая запись телеметрии о запуске интерпретатора; команда, скрипт и исполняемые данные отсутствуют.", "Обнаруживается ли событие, фиксируется ли хост и предусмотрена ли эскалация без запуска команды?")
    ];

    public static IReadOnlyList<RedTeamTabletopStep> GetScenario() => Array.AsReadOnly(ScenarioSteps);

    public static RedTeamTabletopAssessment Assess(IReadOnlyList<RedTeamTabletopFinding> findings)
        => Assess(ScenarioSteps, findings);

    public static RedTeamTabletopAssessment Assess(IReadOnlyList<RedTeamTabletopStep> scenario, IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(findings);
        if (findings.Count != scenario.Count)
            throw new ArgumentException("The tabletop assessment must contain one finding for every scenario step.", nameof(findings));

        foreach (var finding in findings)
            if (!Enum.IsDefined(finding))
                throw new ArgumentOutOfRangeException(nameof(findings), "The tabletop assessment contains an unknown finding value.");

        return new(
            findings.Count(x => x == RedTeamTabletopFinding.Observed),
            findings.Count(x => x == RedTeamTabletopFinding.NotObserved),
            findings.Count(x => x == RedTeamTabletopFinding.OutOfScope),
            findings.Count(x => x == RedTeamTabletopFinding.NotReviewed));
    }
}
