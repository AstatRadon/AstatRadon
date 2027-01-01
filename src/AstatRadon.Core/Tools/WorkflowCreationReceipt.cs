using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class WorkflowCreationReceipt
{
    // Validate the server receipt before presenting the workflow as created.
    public static bool MatchesLinearTemplate(JsonElement response, string template, int count)
    {
        if (count < 1 || response.ValueKind != JsonValueKind.Object ||
            !response.TryGetProperty("templateId", out var id) || id.ValueKind != JsonValueKind.String ||
            id.GetString() != template || !response.TryGetProperty("tasks", out var tasks) ||
            tasks.ValueKind != JsonValueKind.Array || tasks.GetArrayLength() != count) return false;
        var seen = new HashSet<Guid>();
        Guid previous = Guid.Empty;
        int index = 0;
        foreach (var task in tasks.EnumerateArray())
        {
            if (task.ValueKind != JsonValueKind.Object || !task.TryGetProperty("id", out var taskId) ||
                taskId.ValueKind != JsonValueKind.String || !taskId.TryGetGuid(out var key) ||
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
