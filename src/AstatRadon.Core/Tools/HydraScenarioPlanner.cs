namespace AstatRadon.Core.Tools;

public sealed record HydraScenarioNode(
    string TechniqueId,
    string TechniqueName,
    RedTeamTabletopFinding Finding,
    string DefensivePriority,
    int PriorityRank);

public sealed record HydraScenarioEdge(string FromTechniqueId, string ToTechniqueId, string Relationship);

public sealed record HydraScenarioAssessment(
    IReadOnlyList<HydraScenarioNode> Nodes,
    IReadOnlyList<HydraScenarioEdge> Edges,
    IReadOnlyList<HydraScenarioNode> Priorities);

/// <summary>Builds a deterministic defensive graph from the fixed synthetic tabletop; it never models a real target.</summary>
public static class HydraScenarioPlanner
{
    /// <summary>Groups manual reviews into dependency-ordered rounds for a tabletop discussion.</summary>
    public static IReadOnlyList<IReadOnlyList<string>> GetReviewRounds(HydraScenarioDefinition definition,
        IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        var assessment = Assess(definition, findings);
        var positions = GetGraphPositions(definition);
        return assessment.Nodes
            .Where(n => n.Finding is RedTeamTabletopFinding.NotReviewed or RedTeamTabletopFinding.NotObserved)
            .GroupBy(n => positions[n.TechniqueId].Row)
            .OrderBy(group => group.Key)
            .Select(group => (IReadOnlyList<string>)Array.AsReadOnly(group
                .OrderBy(n => positions[n.TechniqueId].Column)
                .Select(n => n.TechniqueId).ToArray()))
            .ToArray();
    }

    /// <summary>Places predecessors above their successors in a validated scenario.</summary>
    public static IReadOnlyDictionary<string, (int Column, int Row)> GetGraphPositions(HydraScenarioDefinition definition)
    {
        var scenario = HydraScenarioDefinition.Validate(definition);
        var assessment = Assess(scenario, Enumerable.Repeat(RedTeamTabletopFinding.NotReviewed, scenario.Steps.Count).ToArray());
        var incoming = assessment.Nodes.ToDictionary(n => n.TechniqueId, _ => 0);
        var depth = assessment.Nodes.ToDictionary(n => n.TechniqueId, _ => 0);
        var outgoing = assessment.Edges.ToLookup(e => e.FromTechniqueId);
        foreach (var edge in assessment.Edges) incoming[edge.ToTechniqueId]++;
        var ready = new Queue<string>(assessment.Nodes.Where(n => incoming[n.TechniqueId] == 0).Select(n => n.TechniqueId));
        int processed = 0;
        while (ready.TryDequeue(out var id))
        {
            processed++;
            foreach (var edge in outgoing[id])
            {
                depth[edge.ToTechniqueId] = Math.Max(depth[edge.ToTechniqueId], depth[id] + 1);
                if (--incoming[edge.ToTechniqueId] == 0) ready.Enqueue(edge.ToTechniqueId);
            }
        }
        if (processed != assessment.Nodes.Count)
            throw new ArgumentException("Граф сценария содержит цикл.", nameof(definition));
        var columns = new Dictionary<int, int>();
        var positions = new Dictionary<string, (int Column, int Row)>();
        foreach (var node in assessment.Nodes)
        {
            int row = depth[node.TechniqueId];
            int column = columns.GetValueOrDefault(row);
            positions.Add(node.TechniqueId, (column, row));
            columns[row] = column + 1;
        }
        return positions;
    }

    /// <summary>Summarizes manual review coverage without inferring real control effectiveness.</summary>
    public static (int Reviewed, int Pending, int Excluded) GetReviewCoverage(HydraScenarioAssessment assessment)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        return (assessment.Nodes.Count(n => n.Finding is RedTeamTabletopFinding.Observed or RedTeamTabletopFinding.NotObserved),
            assessment.Nodes.Count(n => n.Finding == RedTeamTabletopFinding.NotReviewed),
            assessment.Nodes.Count(n => n.Finding == RedTeamTabletopFinding.OutOfScope));
    }
    /// <summary>Finds downstream discussion items affected by a manually identified control gap.</summary>
    public static IReadOnlyList<string> GetAffectedReviews(HydraScenarioAssessment assessment, string techniqueId)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        ArgumentException.ThrowIfNullOrWhiteSpace(techniqueId);
        if (!assessment.Nodes.Any(n => n.TechniqueId == techniqueId))
            throw new ArgumentException("Шаг отсутствует в сценарии.", nameof(techniqueId));
        var visited = new HashSet<string>(StringComparer.Ordinal) { techniqueId };
        var queue = new Queue<string>();
        queue.Enqueue(techniqueId);
        while (queue.TryDequeue(out var current))
            foreach (var edge in assessment.Edges.Where(e => e.FromTechniqueId == current))
                if (visited.Add(edge.ToTechniqueId)) queue.Enqueue(edge.ToTechniqueId);
        visited.Remove(techniqueId);
        return assessment.Nodes.Where(n => visited.Contains(n.TechniqueId) && n.Finding != RedTeamTabletopFinding.OutOfScope)
            .Select(n => n.TechniqueId).Order(StringComparer.Ordinal).ToArray();
    }
    public static string CreateReviewSummary(HydraScenarioDefinition definition, IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        var validated = HydraScenarioDefinition.Validate(definition);
        var assessment = Assess(validated, findings);
        var coverage = GetReviewCoverage(assessment);
        var summary = "Синтетическое обсуждение HYDRA: " + validated.Name + "\n" +
            $"Ручная оценка: {coverage.Reviewed} · ожидают: {coverage.Pending} · исключено: {coverage.Excluded}\n" +
            string.Join("\n", assessment.Nodes.Select(node => $"{node.TechniqueId} · {node.TechniqueName} · {node.DefensivePriority}")) +
            "\nСвязи: " + string.Join(", ", assessment.Edges.Select(edge => edge.FromTechniqueId + " → " + edge.ToTechniqueId)) +
            "\nРучные отметки. Реальные системы и телеметрия не проверялись.";
        if (summary.Length > 4000) throw new ArgumentException("Итог превышает лимит материала 4000 символов.", nameof(definition));
        return summary;
    }
    public static HydraScenarioAssessment Assess(IReadOnlyList<RedTeamTabletopFinding> findings)
        => Assess(new HydraScenarioDefinition("Synthetic ATT&CK tabletop", RedTeamTabletopSimulator.GetScenario()), findings);

    public static HydraScenarioAssessment Assess(HydraScenarioDefinition definition, IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        definition = HydraScenarioDefinition.Validate(definition);
        ArgumentNullException.ThrowIfNull(findings);
        var scenario = definition.Steps;
        if (findings.Count != scenario.Count)
            throw new ArgumentException("HYDRA requires one manual assessment for each synthetic tabletop step.", nameof(findings));

        var nodes = new List<HydraScenarioNode>(scenario.Count);
        for (var index = 0; index < scenario.Count; index++)
        {
            var finding = findings[index];
            if (!Enum.IsDefined(finding))
                throw new ArgumentOutOfRangeException(nameof(findings), "HYDRA received an unknown tabletop finding.");

            var (priority, rank) = finding switch
            {
                RedTeamTabletopFinding.NotObserved => ("Высокий · проверить пробел обнаружения", 1),
                RedTeamTabletopFinding.NotReviewed => ("Средний · собрать данные для проверки", 2),
                RedTeamTabletopFinding.Observed => ("Низкий · сохранить подтверждение контроля", 3),
                RedTeamTabletopFinding.OutOfScope => ("Исключено · вне области tabletop", 4),
                _ => throw new ArgumentOutOfRangeException(nameof(findings))
            };

            nodes.Add(new(scenario[index].TechniqueId, scenario[index].TechniqueName, finding, priority, rank));
        }

        var edges = definition.Links is null
            ? scenario.Zip(scenario.Skip(1), (from, to) =>
                new HydraScenarioEdge(from.TechniqueId, to.TechniqueId, "Синтетическая последовательность для обсуждения")).ToArray()
            : definition.Links.Select(link => new HydraScenarioEdge(link.From, link.To, "Заданная связь для защитного обсуждения")).ToArray();
        var priorities = nodes
            .Where(node => node.Finding is RedTeamTabletopFinding.NotObserved or RedTeamTabletopFinding.NotReviewed)
            .OrderBy(node => node.PriorityRank)
            .ThenBy(node => node.TechniqueId, StringComparer.Ordinal)
            .ToArray();

        return new(nodes.AsReadOnly(), Array.AsReadOnly(edges), Array.AsReadOnly(priorities));
    }
}
