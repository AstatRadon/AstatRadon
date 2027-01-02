using System.Text.Json;
using System.Security.Cryptography;

namespace AstatRadon.Core.Tools;

public static class WorkflowDeadlineReport
{
    public static string Export(Guid operation, IReadOnlyList<WorkflowTask> tasks,
        IReadOnlyDictionary<Guid, DateTimeOffset?> deadlines, bool incomplete)
    {
        if (operation == Guid.Empty || tasks.Count > 5000)
            throw new ArgumentException("Invalid operation or task count.");
        var conflicts = OperationWorkflowAnalysis.DeadlineConflicts(tasks, deadlines);
        return JsonSerializer.Serialize(new
        {
            schema = "astatradon.workflow.deadlines.v2",
            snapshotSha256 = SnapshotHash(tasks, deadlines),
            operation,
            incomplete,
            taskCount = tasks.Count,
            missingPrerequisites = OperationWorkflowAnalysis.MissingPrerequisites(tasks),
            cycle = OperationWorkflowAnalysis.FindCycle(tasks),
            conflicts
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    // Bind all inputs, including tasks that produce no deadline conflicts.
    private static string SnapshotHash(IReadOnlyList<WorkflowTask> tasks,
        IReadOnlyDictionary<Guid, DateTimeOffset?> deadlines)
    {
        var snapshot = new
        {
            tasks = tasks.OrderBy(t => t.Id).Select(t => new
            {
                t.Id, t.Status, prerequisites = t.Prerequisites.Distinct().Order(),
                t.ReviewRequired, t.ReviewDecision
            }),
            deadlines = deadlines.OrderBy(d => d.Key).Select(d => new
            {
                task = d.Key, due = d.Value?.ToUniversalTime()
            })
        };
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(snapshot)));
    }

    public static bool Verify(string json, Guid operation, IReadOnlyList<WorkflowTask> tasks,
        IReadOnlyDictionary<Guid, DateTimeOffset?> deadlines, bool incomplete)
    {
        if (json is null || json.Length > 4_000_000) return false;
        try
        {
            using var actual = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 16 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(actual.RootElement)) return false;
            using var expected = JsonDocument.Parse(Export(operation, tasks, deadlines, incomplete));
            return JsonElement.DeepEquals(actual.RootElement, expected.RootElement);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException) { return false; }
    }
}
