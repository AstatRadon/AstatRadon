namespace AstatRadon.Core.Tools;

public static class WorkflowTemplateReview
{
    public static bool Required(string? template, int index, int count)
    {
        if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
        return template switch
        {
            "division_handoff_v1" => index is 2 or 5 or 6,
            "nemesis_response_coordination_v1" => index == 3,
            "evidence_intake_v1" or "dns_observation_triage_v1" or "incident_response_planning_v1" or
            "vulnerability_triage_v1" or "forensic_acquisition_v1" or "malware_static_triage_v1" or
            "responsible_handoff_v1" => index == count - 1,
            _ => false
        };
    }
}
