using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class WorkflowCreationReceipt
{
    public static bool MatchesRequest(JsonElement response, Guid operationId, Guid requestId)
    {
        if (operationId == Guid.Empty || requestId == Guid.Empty || response.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response)) return false;
        return response.TryGetProperty("operationId", out var operation) && operation.ValueKind == JsonValueKind.String &&
            operation.TryGetGuid(out var actualOperation) && actualOperation == operationId &&
            response.TryGetProperty("requestId", out var request) && request.ValueKind == JsonValueKind.String &&
            request.TryGetGuid(out var actualRequest) && actualRequest == requestId;
    }

    public static bool MatchesCustom(JsonElement response, IReadOnlyList<CustomWorkflowStep> steps)
    {
        if (!CustomWorkflowDefinition.IsValid(steps) || response.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response) ||
            !response.TryGetProperty("templateId", out var template) || template.ValueKind != JsonValueKind.String ||
            template.GetString() != "custom_v1" || !response.TryGetProperty("tasks", out var tasks) ||
            tasks.ValueKind != JsonValueKind.Array || tasks.GetArrayLength() != steps.Count) return false;
        var ids = new HashSet<Guid>();
        var ordered = new List<Guid>();
        foreach (var task in tasks.EnumerateArray())
        {
            if (task.ValueKind != JsonValueKind.Object || !task.TryGetProperty("id", out var id) ||
                id.ValueKind != JsonValueKind.String || !id.TryGetGuid(out var key) || key == Guid.Empty || !ids.Add(key)) return false;
            ordered.Add(key);
        }
        for (int i = 0; i < steps.Count; i++)
        {
            var task = tasks[i];
            var step = steps[i];
            if (!task.TryGetProperty("title", out var title) || title.ValueKind != JsonValueKind.String || title.GetString() != step.Title!.Trim() ||
                !task.TryGetProperty("description", out var description) || description.ValueKind != JsonValueKind.String || description.GetString() != step.Description!.Trim() ||
                !task.TryGetProperty("priority", out var priority) || !priority.TryGetInt32(out var p) || p != step.Priority ||
                !task.TryGetProperty("requiresIndependentReview", out var review) || review.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                review.GetBoolean() != step.RequiresIndependentReview ||
                !task.TryGetProperty("dependsOn", out var parents) || parents.ValueKind != JsonValueKind.Array ||
                parents.GetArrayLength() != step.DependsOn!.Length) return false;
            var expected = step.DependsOn.Select(index => ordered[index]).ToHashSet();
            foreach (var parent in parents.EnumerateArray())
                if (parent.ValueKind != JsonValueKind.String || !parent.TryGetGuid(out var key) || !expected.Remove(key)) return false;
            if (expected.Count != 0) return false;
        }
        return true;
    }

    // Validate the server receipt before presenting the workflow as created.
    public static bool MatchesLinearTemplate(JsonElement response, string template, int count)
    {
        int expectedCount = template switch
        {
            "division_handoff_v1" => 7,
            "evidence_intake_v1" or "dns_observation_triage_v1" or "incident_response_planning_v1" => 4,
            "vulnerability_triage_v1" or "nemesis_response_coordination_v1" or "forensic_acquisition_v1" or
            "malware_static_triage_v1" or "responsible_handoff_v1" => 5,
            _ => 0
        };
        if (expectedCount == 0 || count != expectedCount || response.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response) ||
            !response.TryGetProperty("templateId", out var id) || id.ValueKind != JsonValueKind.String ||
            id.GetString() != template || !response.TryGetProperty("tasks", out var tasks) ||
            tasks.ValueKind != JsonValueKind.Array || tasks.GetArrayLength() != count) return false;
        var expectedSteps = WorkflowTemplates.Get(template);
        if (expectedSteps.Length != count) return false;
        var seen = new HashSet<Guid>();
        Guid previous = Guid.Empty;
        int index = 0;
        foreach (var task in tasks.EnumerateArray())
        {
            if (task.ValueKind != JsonValueKind.Object ||
                !task.TryGetProperty("id", out var taskId) ||
                taskId.ValueKind != JsonValueKind.String || !taskId.TryGetGuid(out var key) ||
                !task.TryGetProperty("title", out var title) || title.ValueKind != JsonValueKind.String || title.GetString() != expectedSteps[index].Title ||
                !task.TryGetProperty("description", out var description) || description.ValueKind != JsonValueKind.String || description.GetString() != expectedSteps[index].Description ||
                !task.TryGetProperty("priority", out var priority) || !priority.TryGetInt32(out var priorityValue) || priorityValue != expectedSteps[index].Priority ||
                key == Guid.Empty || !seen.Add(key) ||
                !task.TryGetProperty("requiresIndependentReview", out var review) ||
                review.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                review.GetBoolean() != WorkflowTemplateReview.Required(template, index, count) ||
                !task.TryGetProperty("dependsOn", out var parents) || parents.ValueKind != JsonValueKind.Array ||
                parents.GetArrayLength() != (index == 0 ? 0 : 1)) return false;
            if (index > 0 && (parents[0].ValueKind != JsonValueKind.String ||
                !parents[0].TryGetGuid(out var parent) || parent != previous)) return false;
            previous = key;
            index++;
        }
        return true;
    }
}
