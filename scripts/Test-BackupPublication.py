import ast
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
import importlib.util
import sys

spec = importlib.util.spec_from_file_location("backup", Path(__file__).with_name("Backup-Postgres.py"))
backup = importlib.util.module_from_spec(spec)
spec.loader.exec_module(backup)
verify_spec = importlib.util.spec_from_file_location("verify", Path(__file__).with_name("Verify-PostgresBackup.py"))
verifier = importlib.util.module_from_spec(verify_spec)
verify_spec.loader.exec_module(verifier)


class BackupPublicationTests(unittest.TestCase):
    def test_restore_verifies_and_reads_private_snapshot(self):
        script = Path(__file__).with_name("Restore-PostgresVerification.sh").read_text()
        snapshot = script.index('snapshot=$(mktemp -d)')
        copy = script.index('cp -- "$archive" "$snapshot/$name"')
        verify = script.index('Verify-PostgresBackup.py')
        use_snapshot = script.index('archive="$snapshot/$name"')
        restore = script.index('age --decrypt --identity "$identity" "$archive"')
        self.assertLess(snapshot, copy)
        self.assertLess(copy, verify)
        self.assertLess(verify, use_snapshot)
        self.assertLess(use_snapshot, restore)
        self.assertIn("umask 077", script)
        self.assertIn('trap \'rm -rf -- "$snapshot"\' EXIT', script)

    def test_backup_rejects_identity_symlink_before_pipeline(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            identity = root / "identity"
            identity.write_text("test")
            args = ["backup", "--database", "fixture", "--recipient", "test",
                    "--identity", str(identity), "--output", str(root / "backup.age")]
            with patch.object(sys, "argv", args), patch.object(Path, "is_symlink", return_value=True) as links, \
                    patch.object(backup, "pipeline") as pipeline:
                # The output must pass the earlier symlink check first.
                links.side_effect = [False, False, True]
                with self.assertRaises(SystemExit) as error:
                    backup.main()
                self.assertEqual(error.exception.code, 2)
                pipeline.assert_not_called()

    def test_verifier_rejects_missing_identity_and_invalid_name_before_process(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            archive = root / "backup.age"
            archive.write_bytes(b"fixture")
            identity = root / "identity"
            with patch.object(verifier.subprocess, "Popen") as process:
                with self.assertRaisesRegex(ValueError, "Identity"):
                    verifier.verify(archive, identity)
                identity.write_text("test")
                with self.assertRaisesRegex(ValueError, "filename"):
                    verifier.verify(root / "bad.sql", identity)
                process.assert_not_called()

    def test_verifier_rejects_nonregular_inputs_before_decryption(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            archive = root / "backup.age"
            manifest = root / "backup.age.sha256"
            identity = root / "identity"
            with patch.object(verifier.subprocess, "Popen") as process:
                with self.assertRaises(ValueError):
                    verifier.verify(archive, identity)
                archive.write_bytes(b"fixture")
                manifest.mkdir()
                with self.assertRaises(ValueError):
                    verifier.verify(archive, identity)
                process.assert_not_called()

    def test_invalid_archive_names_are_rejected_before_pipeline(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            identity = root / "identity"
            identity.write_text("test")
            for name in ("bad\nname.age", "backup.sql", ".hidden.age"):
                with self.subTest(name=name):
                    args = ["backup", "--database", "fixture", "--recipient", "test",
                            "--identity", str(identity), "--output", str(root / name)]
                    with patch.object(sys, "argv", args), patch.object(backup, "pipeline") as pipeline:
                        with self.assertRaises(SystemExit) as error:
                            backup.main()
                        self.assertEqual(error.exception.code, 2)
                        pipeline.assert_not_called()

    def test_checksum_collision_preserves_existing_manifest_and_removes_new_archive(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            identity = root / "identity"
            identity.write_text("test")
            archive = root / "backup.age"
            manifest = root / "backup.age.sha256"
            def pipeline(first, second, output):
                if first[0] == "pg_dump":
                    output.write(b"encrypted fixture")
                    manifest.write_text("existing")
            args = ["backup", "--database", "fixture", "--recipient", "test",
                    "--identity", str(identity), "--output", str(archive)]
            with patch.object(sys, "argv", args), patch.object(backup, "pipeline", pipeline):
                with self.assertRaises(FileExistsError):
                    backup.main()
            self.assertFalse(archive.exists())
            self.assertEqual(manifest.read_text(), "existing")


if __name__ == "__main__":
    unittest.main()
