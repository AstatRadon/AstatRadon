#!/usr/bin/env python3
"""Review expired encrypted PostgreSQL backups. Deletion requires --apply."""
import argparse
import importlib.util
from pathlib import Path
import stat
import time

spec = importlib.util.spec_from_file_location("verify_backup", Path(__file__).with_name("Verify-PostgresBackup.py"))
verifier = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verifier)


def candidates(directory, cutoff):
    result = []
    for path in directory.glob("*.age"):
        manifest = path.with_name(path.name + ".sha256")
        if path.is_symlink() or manifest.is_symlink() or not path.is_file() or not manifest.is_file():
            continue
        if path.stat().st_mtime < cutoff:
            result.append(path)
    return sorted(result, key=lambda p: p.stat().st_mtime)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, required=True)
    parser.add_argument("--identity", type=Path, required=True)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    directory = args.directory.resolve(strict=True)
    if not directory.is_dir() or directory == Path(directory.anchor) or not args.identity.is_file():
        parser.error("Use a dedicated backup directory and an existing identity file")
    cutoff = time.time() - 30 * 86400
    expired = candidates(directory, cutoff)
    # Keep the newest archive even when all backups are old.
    all_archives = [p for p in directory.glob("*.age") if p.is_file() and not p.is_symlink()]
    newest = max(all_archives, key=lambda p: p.stat().st_mtime, default=None)
    if newest is None:
        return
    verifier.verify(newest, args.identity)
    removable = []
    for path in expired:
        if path == newest:
            continue
        verifier.verify(path, args.identity)
        removable.append(path)
    # Verify the entire deletion set before changing any files.
    for path in removable:
        print(("Remove " if args.apply else "Would remove ") + path.name)
        if args.apply:
            path.unlink()
            path.with_name(path.name + ".sha256").unlink()


if __name__ == "__main__":
    main()
