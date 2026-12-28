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
