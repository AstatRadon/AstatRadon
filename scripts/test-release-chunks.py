import tempfile,hashlib,json,subprocess
from pathlib import Path
script=Path(__file__).with_name("Test-ReleaseChunks.ps1")
with tempfile.TemporaryDirectory() as t:
 p=Path(t)
 data=b"firstsecond"
 (p/"part-0.bin").write_bytes(b"first")
 (p/"part-1.bin").write_bytes(b"second")
 manifest={"sha256":hashlib.sha256(data).hexdigest(),"size":len(data),"parts":["part-0.bin","part-1.bin"]}
 def save():(p/"release.json").write_text(json.dumps(manifest))
 def run():return subprocess.run(["pwsh","-NoProfile","-File",str(script),"-DownloadDirectory",t],capture_output=True)
 save()
 assert run().returncode==0
 (p/"part-1.bin").write_bytes(b"broken")
 assert run().returncode!=0
 (p/"part-1.bin").write_bytes(b"second")
 manifest["parts"][0]="../part-0.bin"
 save()
 assert run().returncode!=0
 manifest["parts"][0]="part-0.bin"
 manifest["size"]+=1
 save()
 assert run().returncode!=0
 print("PASS release chunks integrity and rejection cases")
