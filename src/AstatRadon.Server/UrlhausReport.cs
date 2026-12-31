using System.Text.Json;
using AstatRadon.Core.Diagnostics;

namespace AstatRadon.Server;

public static class UrlhausReport
{
    public static JsonElement? TryMap(JsonElement root,string query,bool isHash,DateTimeOffset observedAt)
    {
        if(root.ValueKind!=JsonValueKind.Object || !UniqueJsonFields.AreUnique(root) ||
           !root.TryGetProperty("query_status",out var status) || status.ValueKind!=JsonValueKind.String)
            return null;
        var state=status.GetString();
        if(state is not ("ok" or "no_results"))return null;
        string? Read(string name)
        {
            if(!root.TryGetProperty(name,out var node)||node.ValueKind!=JsonValueKind.String)return null;
            var value=node.GetString();
            return value is null?null:new string(value.Where(c=>!char.IsControl(c)).Take(500).ToArray());
        }
        var url=Read("url");
        var hash=Read("sha256_hash");
        if(state=="ok" && (isHash
            ? !string.Equals(hash,query,StringComparison.OrdinalIgnoreCase)
            : !string.Equals(url,query,StringComparison.Ordinal)))return null;
        var tags=root.TryGetProperty("tags",out var tagNodes)&&tagNodes.ValueKind==JsonValueKind.Array
            ? tagNodes.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String)
                .Select(x=>new string((x.GetString()??"").Where(c=>!char.IsControl(c)).Take(100).ToArray())).Take(20).ToArray()
            : Array.Empty<string>();
        return JsonSerializer.SerializeToElement(new{source="URLhaus",state="ready",query,updatedAt=observedAt,
            queryStatus=state,url,urlStatus=Read("url_status"),host=Read("host"),dateAdded=Read("date_added"),
            threat=Read("threat"),tags,payloadHash=isHash&&state=="ok"?hash?.ToLowerInvariant():null});
    }
}
