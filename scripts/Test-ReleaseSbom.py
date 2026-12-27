import json, tempfile, subprocess, zipfile, hashlib
from pathlib import Path
script=Path(__file__).with_name("Export-ReleaseSbom.ps1")
with tempfile.TemporaryDirectory() as td:
 root=Path(td)
 for name,content,valid in [("valid",{"spdxVersion":"SPDX-2.3","packages":[{"name":"test"}]},True),("invalid",{"spdxVersion":"wrong"},False)]:
  archive=root/(name+".zip")
  with zipfile.ZipFile(archive,"w") as z: z.writestr("dependency-sbom.spdx.json",json.dumps(content))
  out=root/name
  result=subprocess.run(["pwsh","-NoProfile","-File",str(script),"-Archive",str(archive),"-OutputDirectory",str(out)],capture_output=True,text=True)
  assert (result.returncode==0)==valid,(name,result.stderr)
  if valid:
   digest=hashlib.sha256((out/"dependency-sbom.spdx.json").read_bytes()).hexdigest()
   assert result.stdout.strip()==digest
 print("PASS release SBOM extraction, hash and invalid inventory rejection")
