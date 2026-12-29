import hashlib, json, subprocess, tempfile, zipfile
from pathlib import Path

script = Path(__file__).with_name("Test-PortableArchiveContents.ps1")
with tempfile.TemporaryDirectory() as temporary:
    root = Path(temporary)
    data = b"desktop fixture"
    digest = hashlib.sha256(data).hexdigest()
    required = ["AstatRadon.exe", "AstatRadon.runtimeconfig.json",
                "artifacts/startup/probe/Probe.dll", "THIRD-PARTY-NOTICES.txt"]
    for case in ("valid", "tampered", "unlisted", "missing", "duplicate"):
        archive = root / (case + ".zip")
        with zipfile.ZipFile(archive, "w") as package:
            for name in required:
                package.writestr(name, b"fixture")
            package.writestr("artifacts/owner-profile/desktop/AstatRadon.Desktop.exe",
                             b"changed" if case == "tampered" else data)
            row = "desktop\tDesktop\tAstatRadon.Desktop.exe\t" + digest + "\n"
            package.writestr("artifacts/startup/files.tsv",
                             "" if case == "missing" else row + (row if case == "duplicate" else ""))
            if case == "unlisted":
                package.writestr("artifacts/owner-profile/desktop/extra.dll", b"extra")
        result = subprocess.run(["pwsh", "-NoProfile", "-File", str(script), "-Archive", str(archive)],
                                capture_output=True, text=True)
        assert (result.returncode == 0) == (case == "valid"), (case, result.stdout, result.stderr)
    print("PASS portable desktop manifest integrity and tamper rejection")
