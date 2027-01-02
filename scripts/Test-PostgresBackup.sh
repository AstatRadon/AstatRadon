#!/usr/bin/env bash
set -Eeuo pipefail
[[ ${ASTAT_BACKUP_TEST:-} == 1 ]] || { echo "Disposable test environment required" >&2; exit 64; }
tmp=$(mktemp -d)
source_db="astat_backup_$$_$RANDOM"
restore_db="astat_verify_$$_$RANDOM"
source_created=0
restore_created=0
cleanup() {
  if (( source_created )); then dropdb --if-exists "$source_db" || true; fi
  if (( restore_created )); then dropdb --if-exists "$restore_db" || true; fi
  rm -rf -- "$tmp"
}
trap cleanup EXIT
age-keygen -o "$tmp/identity" 2>/dev/null
recipient=$(age-keygen -y "$tmp/identity")
createdb "$source_db"
source_created=1
# Empty dumps must fail the post-restore validation. Use a separate new name.
empty_restore="astat_verify_empty_$$_$RANDOM"
python3 scripts/Backup-Postgres.py --database "$source_db" --recipient "$recipient" --identity "$tmp/identity" --output "$tmp/empty.age"
if bash scripts/Restore-PostgresVerification.sh "$tmp/empty.age" "$tmp/identity" "$empty_restore"; then
  echo "Empty database was unexpectedly accepted" >&2
  exit 1
fi
# The restore intentionally leaves the newly created database for inspection.
[[ $(psql -At -d postgres -c "SELECT count(*) FROM pg_database WHERE datname='$empty_restore'") == 1 ]]
dropdb -- "$empty_restore"
psql -v ON_ERROR_STOP=1 -d "$source_db" -c "CREATE TABLE evidence(id integer PRIMARY KEY, value text); INSERT INTO evidence VALUES (1,'fixture');"
python3 scripts/Backup-Postgres.py --database "$source_db" --recipient "$recipient" --identity "$tmp/identity" --output "$tmp/unrelated.age"
unrelated_restore="astat_verify_unrelated_$$_$RANDOM"
if bash scripts/Restore-PostgresVerification.sh "$tmp/unrelated.age" "$tmp/identity" "$unrelated_restore"; then
  echo "Unrelated database was unexpectedly accepted" >&2
  exit 1
fi
dropdb --if-exists -- "$unrelated_restore"
psql -v ON_ERROR_STOP=1 -d "$source_db" -c "CREATE SCHEMA astatradon;
  CREATE TABLE astatradon.accounts(id uuid PRIMARY KEY);
  CREATE TABLE astatradon.sessions(account uuid);
  CREATE TABLE astatradon.black_ops_operations(id uuid PRIMARY KEY);
  CREATE TABLE astatradon.black_ops_operation_members(operation uuid, account uuid);
  CREATE TABLE astatradon.black_ops_operation_materials(operation uuid);"
psql -v ON_ERROR_STOP=1 -d "$source_db" -c "INSERT INTO astatradon.black_ops_operation_members VALUES (gen_random_uuid(),gen_random_uuid());"
python3 scripts/Backup-Postgres.py --database "$source_db" --recipient "$recipient" --identity "$tmp/identity" --output "$tmp/orphan.age"
orphan_restore="astat_verify_orphan_$$_$RANDOM"
if bash scripts/Restore-PostgresVerification.sh "$tmp/orphan.age" "$tmp/identity" "$orphan_restore"; then
  echo "Orphaned membership was unexpectedly accepted" >&2
  exit 1
fi
dropdb --if-exists -- "$orphan_restore"
psql -v ON_ERROR_STOP=1 -d "$source_db" -c "DELETE FROM astatradon.black_ops_operation_members;"
python3 scripts/Backup-Postgres.py --database "$source_db" --recipient "$recipient" --identity "$tmp/identity" --output "$tmp/backup.age"
(cd "$tmp" && sha256sum -c backup.age.sha256)
python3 scripts/Verify-PostgresBackup.py --archive "$tmp/backup.age" --identity "$tmp/identity"
cp "$tmp/backup.age" "$tmp/tampered.age"
(cd "$tmp" && sha256sum backup.age | sed "s/  backup.age/  tampered.age/" > tampered.age.sha256)
printf 'tamper' >> "$tmp/tampered.age"
if python3 scripts/Verify-PostgresBackup.py --archive "$tmp/tampered.age" --identity "$tmp/identity"; then
  echo "Tampered archive was unexpectedly accepted" >&2
  exit 1
fi

if python3 scripts/Backup-Postgres.py --database "$source_db" --recipient "$recipient" --identity "$tmp/identity" --output "$tmp/backup.age"; then
  echo "Existing archive was unexpectedly overwritten" >&2
  exit 1
fi
(cd "$tmp" && sha256sum tampered.age > tampered.age.sha256)
if python3 scripts/Verify-PostgresBackup.py --archive "$tmp/tampered.age" --identity "$tmp/identity"; then
  echo "Tampered ciphertext was unexpectedly accepted" >&2
  exit 1
fi
link_restore="astat_verify_link_$$_$RANDOM"
ln -s -- "$tmp/identity" "$tmp/identity-link"
if bash scripts/Restore-PostgresVerification.sh "$tmp/backup.age" "$tmp/identity-link" "$link_restore"; then
  echo "Symbolic identity was unexpectedly accepted" >&2
  exit 1
fi
[[ $(psql -At -d postgres -c "SELECT count(*) FROM pg_database WHERE datname='$link_restore'") == 0 ]]
ln -s -- "$tmp/backup.age" "$tmp/link.age"
sed 's/  backup.age/  link.age/' "$tmp/backup.age.sha256" > "$tmp/link.age.sha256"
if bash scripts/Restore-PostgresVerification.sh "$tmp/link.age" "$tmp/identity" "$link_restore"; then
  echo "Symbolic archive was unexpectedly accepted" >&2
  exit 1
fi
[[ $(psql -At -d postgres -c "SELECT count(*) FROM pg_database WHERE datname='$link_restore'") == 0 ]]
bash scripts/Restore-PostgresVerification.sh "$tmp/backup.age" "$tmp/identity" "$restore_db"
restore_created=1
if bash scripts/Restore-PostgresVerification.sh "$tmp/backup.age" "$tmp/identity" "$restore_db"; then
  echo "Existing database was unexpectedly accepted" >&2
  exit 1
fi
if bash scripts/Restore-PostgresVerification.sh "$tmp/backup.age" "$tmp/identity" postgres; then
  echo "Unrestricted database name was unexpectedly accepted" >&2
  exit 1
fi
[[ $(psql -At -d "$restore_db" -c 'SELECT value FROM evidence WHERE id=1') == fixture ]]
echo 'Encrypted PostgreSQL backup and isolated restore verified'
