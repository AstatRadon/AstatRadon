import hashlib, json, subprocess, tempfile, zipfile
from pathlib import Path

script = Path(__file__).with_name("Test-PortableArchiveContents.ps1")
yara = script.parent.parent / "src/AstatRadon.Desktop/Assets/Tools/YARA/yara64.exe"
with tempfile.TemporaryDirectory() as temporary:
    root = Path(temporary)
    data = b"desktop fixture"
    digest = hashlib.sha256(data).hexdigest()
    required = ["AstatRadon.exe", "AstatRadon.runtimeconfig.json",
                "artifacts/startup/probe/Probe.dll", "THIRD-PARTY-NOTICES.txt"]
    for case in ("valid", "tampered", "unlisted", "missing", "duplicate", "yara-tampered", "yara-license-missing"):
        archive = root / (case + ".zip")
        with zipfile.ZipFile(archive, "w") as package:
            for name in required:
                package.writestr(name, b"fixture")
            package.writestr("artifacts/owner-profile/desktop/AstatRadon.Desktop.exe",
                             b"changed" if case == "tampered" else data)
            yara_path = "artifacts/owner-profile/desktop/Assets/Tools/YARA/"
            package.writestr(yara_path + "yara64.exe", b"changed" if case == "yara-tampered" else yara.read_bytes())
            if case != "yara-license-missing":
                package.writestr(yara_path + "LICENSE.txt", b"license fixture")
            row = "desktop\tDesktop\tAstatRadon.Desktop.exe\t" + digest + "\n"
            for name in ("yara64.exe", "LICENSE.txt"):
                entry = yara_path + name
                if entry in package.namelist():
                    payload = (b"changed" if case == "yara-tampered" else yara.read_bytes()) if name == "yara64.exe" else b"license fixture"
                    row += "desktop\tDesktop\tAssets/Tools/YARA/" + name + "\t" + hashlib.sha256(payload).hexdigest() + "\n"
            package.writestr("artifacts/startup/files.tsv",
                             "" if case == "missing" else row + (row if case == "duplicate" else ""))
            if case == "unlisted":
                package.writestr("artifacts/owner-profile/desktop/extra.dll", b"extra")
        result = subprocess.run(["pwsh", "-NoProfile", "-File", str(script), "-Archive", str(archive)],
                                capture_output=True, text=True)
        assert (result.returncode == 0) == (case == "valid"), (case, result.stdout, result.stderr)
    print("PASS portable desktop manifest integrity and tamper rejection")
