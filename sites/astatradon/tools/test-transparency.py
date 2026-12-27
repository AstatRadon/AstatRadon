import json
from pathlib import Path
from datetime import datetime
root=Path(__file__).resolve().parents[1]/"src"
def validate_reports(data):
 if not isinstance(data,dict) or data.get("schemaVersion")!=1 or not isinstance(data.get("reports"),list):
  raise ValueError("Invalid report feed")
 seen=set()
 for r in data["reports"]:
  if not isinstance(r,dict) or not all(isinstance(r.get(k),str) and r[k].strip() for k in ("id","publishedAt","title","source","summary")): raise ValueError("Missing report fields")
  if r["id"] in seen or not r["source"].startswith("https://"): raise ValueError("Invalid report identity or source")
  datetime.fromisoformat(r["publishedAt"].replace("Z","+00:00"))
  seen.add(r["id"])
 return len(seen)
if __name__=="__main__":
 print("Verified report feed entries:",validate_reports(json.loads((root/"transparency/reports.json").read_text(encoding="utf-8"))))
