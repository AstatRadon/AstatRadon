#!/usr/bin/env bash
# Restore only into a newly created, explicitly named verification database.
set -Eeuo pipefail
if [[ $# != 3 || ! $3 =~ ^astat_verify_[a-z0-9_]{1,45}$ ]]; then
  echo "Usage: Restore-PostgresVerification.sh ARCHIVE IDENTITY astat_verify_NAME" >&2
  exit 64
fi
archive=$1
identity=$2
database=$3
script_dir=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)

# Verify and restore the same private snapshot, even if the source changes.
umask 077
snapshot=$(mktemp -d)
trap 'rm -rf -- "$snapshot"' EXIT
[[ -f "$archive" && ! -L "$archive" && -f "$archive.sha256" && ! -L "$archive.sha256" && -f "$identity" && ! -L "$identity" ]] || {
  echo "Archive, checksum and identity must be regular files" >&2
  exit 1
}
name=$(basename -- "$archive")
cp -- "$archive" "$snapshot/$name"
cp -- "$archive.sha256" "$snapshot/$name.sha256"
cp -- "$identity" "$snapshot/identity"
identity="$snapshot/identity"
python3 -B "$script_dir/Verify-PostgresBackup.py" --archive "$snapshot/$name" --identity "$identity"
archive="$snapshot/$name"
# createdb fails if the name exists. Never drop or replace an existing database.
createdb -- "$database"
echo "Restoring into newly created database: $database"
if ! age --decrypt --identity "$identity" "$archive" | pg_restore --exit-on-error --single-transaction --no-owner --no-acl --dbname "$database"; then
  echo "Restore failed. The newly created database remains for inspection: $database" >&2
  exit 1
fi
# Verify the application schema and core references in the isolated restore.
if ! psql -v ON_ERROR_STOP=1 --dbname "$database" <<'SQL'
DO $$
BEGIN
  IF NOT EXISTS (
    SELECT 1 FROM information_schema.tables
    WHERE table_schema NOT IN ('pg_catalog','information_schema')
      AND table_type = 'BASE TABLE'
  ) THEN
    RAISE EXCEPTION 'Restored database has no user tables';
  END IF;
END;
$$;
DO $$
DECLARE required text;
BEGIN
  FOREACH required IN ARRAY ARRAY['accounts','sessions','black_ops_operations',
    'black_ops_operation_members','black_ops_operation_materials'] LOOP
    IF to_regclass(format('astatradon.%I', required)) IS NULL THEN
      RAISE EXCEPTION 'Missing required AstatRadon table: %', required;
    END IF;
  END LOOP;
  IF EXISTS (SELECT 1 FROM astatradon.sessions s LEFT JOIN astatradon.accounts a ON a.id=s.account WHERE s.account IS NOT NULL AND a.id IS NULL)
     OR EXISTS (SELECT 1 FROM astatradon.black_ops_operation_members m
       LEFT JOIN astatradon.black_ops_operations o ON o.id=m.operation
       LEFT JOIN astatradon.accounts a ON a.id=m.account WHERE o.id IS NULL OR a.id IS NULL)
     OR EXISTS (SELECT 1 FROM astatradon.black_ops_operation_materials m
       LEFT JOIN astatradon.black_ops_operations o ON o.id=m.operation WHERE o.id IS NULL) THEN
    RAISE EXCEPTION 'Restored AstatRadon core references are inconsistent';
  END IF;
END;
$$;
SELECT current_database(), count(*) AS user_tables FROM information_schema.tables
WHERE table_schema NOT IN ('pg_catalog','information_schema') AND table_type='BASE TABLE';
SQL
then
  echo "Restore validation failed. Database remains for inspection: $database" >&2
  exit 1
fi
echo "Verification restore completed: $database"
