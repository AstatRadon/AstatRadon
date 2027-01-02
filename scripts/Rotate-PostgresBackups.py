#!/usr/bin/env python3
"""Review expired encrypted PostgreSQL backups. Deletion requires --apply."""
import argparse
import importlib.util
from pathlib import Path
import sys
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


def snapshot(path):
    """Identify a regular file before and after verification."""
    if path.is_symlink() or not path.is_file():
        raise ValueError(f"Not a regular file: {path.name}")
    stat = path.stat()
    return stat.st_dev, stat.st_ino, stat.st_size, stat.st_mtime_ns


def pair_snapshot(path):
    return snapshot(path), snapshot(path.with_name(path.name + ".sha256"))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, required=True)
    parser.add_argument("--identity", type=Path, required=True)
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--check-health", action="store_true",
                        help="Report missing or stale backups as a failure (maximum age 48 hours)")
    args = parser.parse_args()
    if args.check_health and args.apply:
        parser.error("Health checks cannot delete backups")
    if args.directory.is_symlink() or args.identity.is_symlink():
        parser.error("Backup directory and identity must not be symbolic links")
    directory = args.directory.resolve(strict=True)
    if not directory.is_dir() or directory == Path(directory.anchor) or not args.identity.is_file():
        parser.error("Use a dedicated backup directory and an existing identity file")
    # A missing archive or manifest must not be hidden by a newer healthy pair,
    # including during an apply run.
    for path in directory.glob("*.age"):
        manifest = path.with_name(path.name + ".sha256")
        if path.is_symlink() or not path.is_file() or manifest.is_symlink() or not manifest.is_file():
            print("Incomplete or unsafe backup pair: " + path.name, file=sys.stderr)
            return 1
    for manifest in directory.glob("*.age.sha256"):
        archive = manifest.with_name(manifest.name[:-7])
        if not archive.is_file() or manifest.is_symlink() or not manifest.is_file():
            print("Incomplete or unsafe backup pair: " + manifest.name, file=sys.stderr)
            return 1
    cutoff = time.time() - 30 * 86400
    expired = candidates(directory, cutoff)
    # Keep the newest archive even when all backups are old.
    all_archives = [p for p in directory.glob("*.age") if p.is_file() and not p.is_symlink()]
    newest = max(all_archives, key=lambda p: p.stat().st_mtime, default=None)
    if newest is None:
        if args.check_health:
            print("No encrypted backups found", file=sys.stderr)
            return 1
        return 0
    if newest.stat().st_mtime > time.time():
        print("Newest backup timestamp is in the future", file=sys.stderr)
        return 1
    newest_snapshot = pair_snapshot(newest)
    verifier.verify(newest, args.identity)
    if pair_snapshot(newest) != newest_snapshot:
        raise ValueError("Newest backup changed during verification")
    if args.check_health:
        age = time.time() - newest.stat().st_mtime
        if age < 0 or age > 48 * 3600:
            print("Newest backup timestamp is in the future or older than 48 hours", file=sys.stderr)
            return 1
        print("Newest encrypted backup verified and within 48 hours")
        return 0
    removable = []
    for path in expired:
        if path == newest:
            continue
        before = pair_snapshot(path)
        verifier.verify(path, args.identity)
        if pair_snapshot(path) != before:
            raise ValueError(f"Backup changed during verification: {path.name}")
        removable.append((path, before))
    # Verify the entire deletion set before changing any files.
    if pair_snapshot(newest) != newest_snapshot or any(pair_snapshot(path) != before for path, before in removable):
        raise ValueError("Backup set changed during verification")
    for path, before in removable:
        if pair_snapshot(path) != before:
            raise ValueError(f"Backup changed before removal: {path.name}")
        print(("Remove " if args.apply else "Would remove ") + path.name)
        if args.apply:
            path.unlink()
            path.with_name(path.name + ".sha256").unlink()
    return 0


if __name__ == "__main__":
    sys.exit(main())
