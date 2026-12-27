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
  if r.get("category") not in {"updates","fixes","threats","research","reports","infrastructure","privacy","pricing","tools"}: raise ValueError("Invalid report category")
  if r["id"] in seen or not r["source"].startswith("https://"): raise ValueError("Invalid report identity or source")
  if datetime.fromisoformat(r["publishedAt"].replace("Z","+00:00")).utcoffset() is None: raise ValueError("Report date requires timezone")
  seen.add(r["id"])
 return len(seen)
if __name__=="__main__":
 valid={"id":"test-fixture","publishedAt":"2026-01-01T00:00:00Z","title":"Fixture","source":"https://example.org/report","summary":"Test only","category":"fixes"}
 assert validate_reports({"schemaVersion":1,"reports":[valid]})==1
 for bad in [{**valid,"category":"unknown"},{**valid,"publishedAt":"2026-01-01"},{**valid,"source":"javascript:alert(1)"}]:
  try: validate_reports({"schemaVersion":1,"reports":[bad]})
  except ValueError: pass
  else: raise AssertionError("Invalid fixture accepted")
 try: validate_reports({"schemaVersion":1,"reports":[valid,valid]})
 except ValueError: pass
 else: raise AssertionError("Duplicate fixture accepted")
 print("Verified report feed entries:",validate_reports(json.loads((root/"transparency/reports.json").read_text(encoding="utf-8"))))
