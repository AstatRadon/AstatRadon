import importlib.util
from pathlib import Path
import tempfile
import time
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location("rotation", Path(__file__).with_name("Rotate-PostgresBackups.py"))
rotation = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rotation)


class RotationTests(unittest.TestCase):
    def test_incomplete_pairs_block_review_and_apply(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            identity = root / "identity"
            identity.write_text("fixture")
            archive = root / "unpaired.age"
            manifest = root / "unpaired.age.sha256"
            for missing in ("manifest", "archive"):
                archive.unlink(missing_ok=True)
                manifest.unlink(missing_ok=True)
                (archive if missing == "manifest" else manifest).write_text("fixture")
                for mode in ([], ["--apply"], ["--check-health"]):
                    with self.subTest(missing=missing, mode=mode), patch("sys.argv", ["rotate", "--directory", temp, "--identity", str(identity), *mode]), patch.object(rotation.verifier, "verify") as verify:
                        self.assertEqual(rotation.main(), 1)
                        verify.assert_not_called()

    def test_rejects_symlink_inputs_before_health_or_apply(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            directory = root / "backups"
            directory.mkdir()
            identity = root / "identity"
            identity.write_text("fixture")
            for linked in (directory, identity):
                link = root / "link"
                try:
                    link.symlink_to(linked, target_is_directory=linked.is_dir())
                except OSError:
                    self.skipTest("Symbolic links unavailable")
                try:
                    args = ["rotate", "--directory", str(link if linked == directory else directory),
                            "--identity", str(link if linked == identity else identity), "--apply"]
                    with patch("sys.argv", args), patch.object(rotation.verifier, "verify") as verify:
                        with self.assertRaises(SystemExit) as error:
                            rotation.main()
                        self.assertEqual(error.exception.code, 2)
                        verify.assert_not_called()
                finally:
                    link.unlink()

    def test_health_rejects_unpaired_backup_files(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            identity = root / "identity"
            identity.write_text("fixture")
            args = ["rotate", "--directory", temp, "--identity", str(identity), "--check-health"]
            archive = root / "backup.age"
            manifest = root / "backup.age.sha256"
            with patch("sys.argv", args), patch.object(rotation.verifier, "verify") as verify:
                archive.write_bytes(b"fixture")
                self.assertEqual(rotation.main(), 1)
                archive.unlink()
                manifest.write_text("fixture")
                self.assertEqual(rotation.main(), 1)
                verify.assert_not_called()

    def test_scheduled_retention_checks_health_before_applying(self):
        root = Path(__file__).resolve().parents[1]
        service = (root / "docs/systemd/astatradon-backup-retention.service").read_text()
        timer = (root / "docs/systemd/astatradon-backup-retention.timer").read_text()
        commands = [line for line in service.splitlines() if line.startswith("ExecStart=")]
        self.assertEqual(len(commands), 2)
        self.assertTrue(any("--check-health" in line for line in commands))
        self.assertIn("--check-health", commands[0])
        self.assertNotIn("--apply", service)
        self.assertIn("Rotate-PostgresBackups.py", commands[1])
        self.assertNotIn("ReadWritePaths=", service)
        self.assertIn("ReadOnlyPaths=/var/backups/astatradon /etc/astatradon", service)
        self.assertIn("OnCalendar=daily", timer)

    def test_optional_apply_unit_checks_health_first(self):
        root = Path(__file__).resolve().parents[1]
        service = (root / "docs/systemd/astatradon-backup-retention-apply.service").read_text()
        commands = [line for line in service.splitlines() if line.startswith("ExecStart=")]
        self.assertEqual(len(commands), 2)
        self.assertIn("--check-health", commands[0])
        self.assertNotIn("--apply", commands[0])
        self.assertIn("--apply", commands[1])
        timer = (root / "docs/systemd/astatradon-backup-retention-apply.timer").read_text()
        self.assertIn("Unit=astatradon-backup-retention-apply.service", timer)
        self.assertIn("OnCalendar=daily", timer)
        self.assertIn("ReadWritePaths=/var/backups/astatradon", service)
        self.assertIn("ReadOnlyPaths=/etc/astatradon", service)
        self.assertNotIn("--apply", (root / "docs/systemd/astatradon-backup-retention.service").read_text())

    def test_changed_archive_or_manifest_aborts_before_deletion(self):
        import os
        for changed in ("old.age", "old.age.sha256", "new.age"):
            with self.subTest(changed=changed), tempfile.TemporaryDirectory() as temp:
                root = Path(temp)
                for name, stamp in (("old.age", 100), ("new.age", 200)):
                    path = root / name
                    path.write_bytes(b"fixture")
                    path.with_name(name + ".sha256").write_text("fixture")
                    os.utime(path, (stamp, stamp))
                identity = root / "identity"
                identity.write_text("fixture")

                def verify(path, _identity):
                    if path.name == "old.age":
                        (root / changed).write_bytes(b"changed content")

                with patch("sys.argv", ["rotate", "--directory", temp, "--identity", str(identity), "--apply"]), patch.object(rotation.verifier, "verify", side_effect=verify):
                    with self.assertRaises(ValueError):
                        rotation.main()
                self.assertTrue((root / "old.age").exists())
                self.assertTrue((root / "new.age").exists())

    def test_health_requires_recent_verified_archive_and_never_deletes(self):
        import os
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            identity = root / "identity"
            identity.write_text("fixture")
            args = ["rotate", "--directory", temp, "--identity", str(identity), "--check-health"]
            with patch("sys.argv", args):
                self.assertEqual(rotation.main(), 1)
            archive = root / "backup.age"
            archive.write_bytes(b"fixture")
            archive.with_name(archive.name + ".sha256").write_text("fixture")
            now = time.time()
            with patch.object(rotation.verifier, "verify") as verify:
                for age, expected in ((3600, 0), (49 * 3600, 1), (-60, 1)):
                    os.utime(archive, (now - age, now - age))
                    with patch("sys.argv", args), patch.object(rotation.time, "time", return_value=now):
                        self.assertEqual(rotation.main(), expected)
                    self.assertTrue(archive.exists())
                self.assertEqual(verify.call_count, 2)
            with patch("sys.argv", args + ["--apply"]):
                with self.assertRaises(SystemExit):
                    rotation.main()

    def test_future_backup_prevents_apply(self):
        import os
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            now = time.time()
            identity = root / "identity"
            identity.write_text("fixture")
            for name, stamp in (("old.age", now - 40 * 86400), ("future.age", now + 60)):
                archive = root / name
                archive.write_bytes(b"fixture")
                archive.with_name(name + ".sha256").write_text("fixture")
                os.utime(archive, (stamp, stamp))
            with patch("sys.argv", ["rotate", "--directory", temp, "--identity", str(identity), "--apply"]), \
                    patch.object(rotation.verifier, "verify") as verify:
                self.assertEqual(rotation.main(), 1)
                verify.assert_not_called()
            self.assertTrue((root / "old.age").exists())
            self.assertTrue((root / "old.age.sha256").exists())

    def test_retention_preserves_recent_and_newest(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            now = 4_000_000
            import os
            for name, age in (("expired.age", 31), ("recent.age", 29), ("newest.age", 1)):
                path = root / name
                path.write_bytes(b"fixture")
                path.with_name(name + ".sha256").write_text("fixture")
                stamp = now - age * 86400
                os.utime(path, (stamp, stamp))
            identity = root / "identity"
            identity.write_text("fixture")
            args = ["rotate", "--directory", temp, "--identity", str(identity)]
            with patch("sys.argv", args), patch.object(rotation.time, "time", return_value=now), patch.object(rotation.verifier, "verify"):
                rotation.main()
            self.assertTrue((root / "expired.age").exists())
            with patch("sys.argv", args + ["--apply"]), patch.object(rotation.time, "time", return_value=now), patch.object(rotation.verifier, "verify"):
                rotation.main()
            self.assertFalse((root / "expired.age").exists())
            self.assertFalse((root / "expired.age.sha256").exists())
            self.assertTrue((root / "recent.age").exists())
            self.assertTrue((root / "newest.age").exists())

    def test_invalid_later_archive_preserves_entire_set(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            for index, name in enumerate(("first.age", "invalid.age", "newest.age")):
                path = root / name
                path.write_bytes(b"fixture")
                path.with_name(name + ".sha256").write_text("fixture")
                import os
                os.utime(path, (100 + index, 100 + index))
            identity = root / "identity"
            identity.write_text("fixture")

            def verify(path, _identity):
                if path.name == "invalid.age":
                    raise ValueError("invalid")

            with patch("sys.argv", ["rotate", "--directory", temp, "--identity", str(identity), "--apply"]), patch.object(rotation.verifier, "verify", side_effect=verify):
                with self.assertRaises(ValueError):
                    rotation.main()
            self.assertEqual(len(list(root.glob("*.age"))), 3)

    def test_only_complete_regular_pairs_are_candidates(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            archive = root / "old.age"
            archive.write_bytes(b"fixture")
            self.assertEqual(rotation.candidates(root, time.time() + 10), [])
            archive.with_name("old.age.sha256").write_text("fixture")
            self.assertEqual(rotation.candidates(root, time.time() + 10), [archive])
            self.assertEqual(rotation.candidates(root, time.time() - 10), [])

    def test_failed_newest_verification_prevents_deletion(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            for name in ("old.age", "new.age"):
                (root / name).write_bytes(b"fixture")
                (root / (name + ".sha256")).write_text("fixture")
            identity = root / "identity"
            identity.write_text("fixture")
            with patch("sys.argv", ["rotate", "--directory", temp, "--identity", str(identity), "--apply"]), patch.object(rotation.verifier, "verify", side_effect=ValueError("invalid")):
                with self.assertRaises(ValueError):
                    rotation.main()
            self.assertTrue((root / "old.age").exists())
            self.assertTrue((root / "new.age").exists())


if __name__ == "__main__":
    unittest.main()
