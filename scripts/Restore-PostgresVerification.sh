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
python3 -B "$script_dir/Verify-PostgresBackup.py" --archive "$archive" --identity "$identity"
# createdb fails if the name exists. Never drop or replace an existing database.
createdb -- "$database"
echo "Restoring into newly created database: $database"
if ! age --decrypt --identity "$identity" "$archive" | pg_restore --exit-on-error --single-transaction --no-owner --no-acl --dbname "$database"; then
  echo "Restore failed. The newly created database remains for inspection: $database" >&2
  exit 1
fi
# A syntactically valid but empty dump is not a useful verification restore.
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
SELECT current_database(), count(*) AS user_tables FROM information_schema.tables
WHERE table_schema NOT IN ('pg_catalog','information_schema') AND table_type='BASE TABLE';
SQL
then
  echo "Restore validation failed. Database remains for inspection: $database" >&2
  exit 1
fi
echo "Verification restore completed: $database"
