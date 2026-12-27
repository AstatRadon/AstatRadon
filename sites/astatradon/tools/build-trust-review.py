"""Create a local trust review bundle. This is not a deployable website."""
from pathlib import Path
import hashlib, json, shutil, tempfile, runpy
root=Path(__file__).resolve().parents[1]
src=root/"src"
verify=runpy.run_path(str(root/"tools/verify-trust-candidate.py"))["verify"]
verify(src)
out=Path(tempfile.mkdtemp(prefix="astat-trust-review-"))
names=["about","trust","mission","privacy","security","pricing","legal","transparency","downloads","black-ops","faq","status","sitemap.xml","robots.txt","llms.txt","llms-full.txt","project.json"]
for name in names:
 source=src/name
 if source.is_dir():shutil.copytree(source,out/name)
 else:shutil.copy2(source,out/name)
files=[{"path":p.relative_to(out).as_posix(),"sha256":hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted(out.rglob("*")) if p.is_file()]
(out/"review-manifest.json").write_text(json.dumps({"purpose":"review-only","files":files},indent=2),encoding="utf-8")
verify(out)
print("Review bundle:",out,"files:",len(files))
