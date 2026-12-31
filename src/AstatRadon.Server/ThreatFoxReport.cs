using System.Text.Json;
using AstatRadon.Core.Diagnostics;

namespace AstatRadon.Server;

public static class ThreatFoxReport
{
    public static JsonElement? TryMap(JsonElement root,string query,DateTimeOffset observedAt)
    {
        if(root.ValueKind!=JsonValueKind.Object || !UniqueJsonFields.AreUnique(root) ||
           !root.TryGetProperty("query_status",out var status) || status.ValueKind!=JsonValueKind.String)
            return null;
        var state=status.GetString();
        if(state is not ("ok" or "no_result")) return null;
        if(state=="no_result")
            return JsonSerializer.SerializeToElement(new{source="ThreatFox",state="ready",query,updatedAt=observedAt,results=Array.Empty<object>()});
        if(!root.TryGetProperty("data",out var data)||data.ValueKind!=JsonValueKind.Array) return null;
        var rows=new List<object>();
        foreach(var item in data.EnumerateArray().Take(30))
        {
            if(item.ValueKind!=JsonValueKind.Object || !item.TryGetProperty("ioc",out var indicator) ||
               indicator.ValueKind!=JsonValueKind.String || !string.Equals(indicator.GetString(),query,StringComparison.Ordinal))
                return null;
            string? Read(string name)
            {
                if(!item.TryGetProperty(name,out var node)||node.ValueKind!=JsonValueKind.String)return null;
                var value=node.GetString();
                return value is null?null:new string(value.Where(c=>!char.IsControl(c)).Take(500).ToArray());
            }
            int? confidence=item.TryGetProperty("confidence_level",out var score)&&score.ValueKind==JsonValueKind.Number &&
                score.TryGetInt32(out var n)&&n is >=0 and <=100?n:null;
            rows.Add(new{ioc=Read("ioc"),iocType=Read("ioc_type"),malware=Read("malware"),
                threatType=Read("threat_type"),confidence,firstSeen=Read("first_seen_utc"),
                lastSeen=Read("last_seen_utc"),reference=Read("reference")});
        }
        return JsonSerializer.SerializeToElement(new{source="ThreatFox",state="ready",query,updatedAt=observedAt,results=rows});
    }
}
