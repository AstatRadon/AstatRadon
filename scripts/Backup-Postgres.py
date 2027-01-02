#!/usr/bin/env python3
"""Create and verify an encrypted PostgreSQL custom-format backup using age."""
import argparse
import hashlib
import os
from pathlib import Path
import re
import subprocess
import tempfile


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def pipeline(first, second, output):
    with subprocess.Popen(first, stdout=subprocess.PIPE) as producer:
        try:
            with subprocess.Popen(second, stdin=producer.stdout, stdout=output) as consumer:
                producer.stdout.close()
                consumer_code = consumer.wait()
            producer_code = producer.wait()
        except BaseException:
            producer.kill()
            producer.wait()
            raise
    if producer_code or consumer_code:
        raise RuntimeError(f"Pipeline failed ({producer_code}, {consumer_code})")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--database", required=True, help="PostgreSQL database name or service")
    parser.add_argument("--recipient", required=True, help="age public recipient")
    parser.add_argument("--identity", required=True, help="age identity file for verification")
    parser.add_argument("--output", required=True, type=Path, help="New encrypted archive path")
    args = parser.parse_args()
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]*\.age", args.output.name):
        parser.error("Output must have a simple .age filename")
    if args.output.is_symlink() or args.output.with_name(args.output.name + ".sha256").is_symlink():
        parser.error("Output and checksum must not be symbolic links")
    output = args.output.resolve()
    if output.exists() or output.with_name(output.name + ".sha256").exists():
        parser.error("Output or checksum already exists")
    if Path(args.identity).is_symlink():
        parser.error("Identity must not be a symbolic link")
    if not output.parent.is_dir() or not Path(args.identity).is_file():
        parser.error("Output directory and identity file must exist")
    fd, temporary = tempfile.mkstemp(prefix=".astat-backup-", dir=output.parent)
    temporary = Path(temporary)
    try:
        with os.fdopen(fd, "wb") as stream:
            pipeline(["pg_dump", "--format=custom", "--no-owner", "--no-acl", "--dbname", args.database],
                     ["age", "--encrypt", "--recipient", args.recipient], stream)
            stream.flush()
            os.fsync(stream.fileno())
        # Decode and fully parse the archive without connecting to a database.
        pipeline(["age", "--decrypt", "--identity", args.identity, str(temporary)],
                 ["pg_restore", "--file", os.devnull], subprocess.DEVNULL)
        checksum = digest(temporary)
        # Hard linking prevents replacement of an existing destination.
        os.link(temporary, output)
        checksum_path = output.with_name(output.name + ".sha256")
        checksum_created = False
        try:
            with checksum_path.open("x", encoding="ascii") as stream:
                checksum_created = True
                stream.write(f"{checksum}  {output.name}\n")
                stream.flush()
                os.fsync(stream.fileno())
        except BaseException:
            # Never remove a pre-existing checksum belonging to another invocation.
            if checksum_created:
                checksum_path.unlink(missing_ok=True)
            if output.exists() and os.path.samefile(temporary, output):
                output.unlink()
            raise
        print(f"Verified encrypted archive: {output} SHA256 {checksum}")
    finally:
        temporary.unlink(missing_ok=True)


if __name__ == "__main__":
    main()
