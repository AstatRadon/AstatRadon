#!/usr/bin/env python3
"""Verify an encrypted PostgreSQL archive without restoring into a database."""
import argparse
import hashlib
import hmac
import os
from pathlib import Path
import re
import subprocess
import sys


def verify(archive: Path, identity: Path) -> None:
    if identity.is_symlink() or not identity.is_file():
        raise ValueError("Identity must be a regular file, not a symbolic link")
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]*\.age", archive.name):
        raise ValueError("Invalid archive filename")
    checksum = archive.with_name(archive.name + ".sha256")
    if archive.is_symlink() or checksum.is_symlink() or not archive.is_file() or not checksum.is_file():
        raise ValueError("Archive and checksum must be regular files, not symbolic links")
    with checksum.open("r", encoding="ascii") as stream:
        manifest = stream.read(1024)
        if stream.read(1):
            raise ValueError("Checksum manifest exceeds size limit")
    match = re.fullmatch(r"([0-9a-fA-F]{64})  ([^\r\n]+)\n?", manifest)
    if not match or match[2] != archive.name:
        raise ValueError("Invalid checksum manifest")
    with archive.open("rb") as stream:
        actual = hashlib.file_digest(stream, "sha256").hexdigest()
    if not hmac.compare_digest(actual, match[1].lower()):
        raise ValueError("Archive checksum mismatch")
    with subprocess.Popen(["age", "--decrypt", "--identity", str(identity), str(archive)],
                          stdout=subprocess.PIPE) as decrypt:
        try:
            with subprocess.Popen(["pg_restore", "--file", os.devnull],
                                  stdin=decrypt.stdout) as reader:
                decrypt.stdout.close()
                reader_status = reader.wait()
            decrypt_status = decrypt.wait()
        except BaseException:
            decrypt.kill()
            decrypt.wait()
            raise
    if reader_status or decrypt_status:
        raise ValueError("Decryption or PostgreSQL archive validation failed")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--archive", required=True, type=Path)
    parser.add_argument("--identity", required=True, type=Path)
    args = parser.parse_args()
    try:
        verify(args.archive, args.identity)
    except (OSError, ValueError) as error:
        print(f"Verification failed: {error}", file=sys.stderr)
        return 1
    print("Encrypted archive checksum, decryption and PostgreSQL format verified.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
