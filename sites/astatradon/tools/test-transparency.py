import json
from pathlib import Path
from datetime import datetime
from urllib.parse import urlsplit
root=Path(__file__).resolve().parents[1]/"src"
def validate_reports(data):
 if not isinstance(data,dict) or data.get("schemaVersion")!=1 or not isinstance(data.get("reports"),list):
  raise ValueError("Invalid report feed")
 seen=set()
 for r in data["reports"]:
  if not isinstance(r,dict) or not all(isinstance(r.get(k),str) and r[k].strip() for k in ("id","publishedAt","title","source","summary")): raise ValueError("Missing report fields")
  if r.get("category") not in {"updates","fixes","threats","research","reports","infrastructure","privacy","pricing","tools"}: raise ValueError("Invalid report category")
  source=urlsplit(r["source"])
  if (r["id"] in seen or source.scheme!="https" or not source.hostname or
      source.username is not None or source.password is not None or
      any(c.isspace() or ord(c)<32 or ord(c)==92 for c in r["source"])):
   raise ValueError("Invalid report identity or source")
  if datetime.fromisoformat(r["publishedAt"].replace("Z","+00:00")).utcoffset() is None: raise ValueError("Report date requires timezone")
  seen.add(r["id"])
 return len(seen)
if __name__=="__main__":
 valid={"id":"test-fixture","publishedAt":"2026-01-01T00:00:00Z","title":"Fixture","source":"https://example.org/report","summary":"Test only","category":"fixes"}
 assert validate_reports({"schemaVersion":1,"reports":[valid]})==1
 for bad in [{**valid,"category":"unknown"},{**valid,"publishedAt":"2026-01-01"},{**valid,"source":"javascript:alert(1)"},{**valid,"source":"https://user@example.org/"},{**valid,"source":"https:///missing-host"}]:
  try: validate_reports({"schemaVersion":1,"reports":[bad]})
  except ValueError: pass
  else: raise AssertionError("Invalid fixture accepted")
 try: validate_reports({"schemaVersion":1,"reports":[valid,valid]})
 except ValueError: pass
 else: raise AssertionError("Duplicate fixture accepted")
 print("Verified report feed entries:",validate_reports(json.loads((root/"transparency/reports.json").read_text(encoding="utf-8"))))
