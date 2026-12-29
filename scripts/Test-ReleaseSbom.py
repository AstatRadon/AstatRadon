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

# Verify the published manifest binds the exact inventory and rejects tampering.
manifest_script=script.with_name("Test-ReleaseSbomManifest.ps1")
with tempfile.TemporaryDirectory() as td:
 root=Path(td)
 inventory=root/"dependency-sbom.spdx.json"
 inventory.write_text(json.dumps({"spdxVersion":"SPDX-2.3","packages":[{"name":"test"}]}),encoding="utf-8")
 digest=hashlib.sha256(inventory.read_bytes()).hexdigest()
 manifest=root/"release.json"
 def check_manifest(data, expected):
  manifest.write_text(json.dumps(data),encoding="utf-8")
  result=subprocess.run(["pwsh","-NoProfile","-File",str(manifest_script),"-DownloadDirectory",str(root)],capture_output=True,text=True)
  assert (result.returncode==0)==expected,(data,result.stderr)
 check_manifest({"sbom":inventory.name,"sbomSha256":digest},True)
 check_manifest({"sbom":inventory.name,"sbomSha256":"0"*64},False)
 check_manifest({"sbom":"../"+inventory.name,"sbomSha256":digest},False)
 inventory.write_text(json.dumps({"spdxVersion":"SPDX-2.3","packages":[]}),encoding="utf-8")
 check_manifest({"sbom":inventory.name,"sbomSha256":hashlib.sha256(inventory.read_bytes()).hexdigest()},False)
 print("PASS release SBOM manifest binding and tamper rejection")
