# PostgreSQL encrypted backups

The backup helper streams a PostgreSQL custom-format dump into age encryption.
It decrypts and parses the resulting archive with pg_restore before publishing
it and a SHA-256 checksum. It refuses to overwrite an existing destination.
No plaintext dump is written by the helper. It does not back up cluster roles,
server configuration, application secrets or the age identity.

Requirements are Python 3.11+, PostgreSQL client tools compatible with the
server, and age. Use a PostgreSQL service definition or environment variables
for connection credentials. Do not put passwords in command arguments.
Store the age identity separately from the archive and restrict access to both.

Example with a configured PostgreSQL service and an existing recipient

    python3 scripts/Backup-Postgres.py --database service=astatradon --recipient age1... --identity /secure/backup-identity.txt --output /secure/backups/astatradon-20261224.age

The identity must match the recipient. The destination directory must exist
and support hard links. The temporary encrypted file is created with restrictive
permissions. A checksum detects accidental changes and does not authenticate
the archive independently. Copy the encrypted archive to a separate protected
location and monitor backup failures and available space.

For a recovery drill, verify the checksum and restore into a NEW isolated
database with a compatible PostgreSQL version. For example

    sha256sum -c astatradon-20261224.age.sha256
    createdb astatradon_restore_drill
    age --decrypt --identity /secure/backup-identity.txt astatradon-20261224.age | pg_restore --exit-on-error --no-owner --no-acl --dbname astatradon_restore_drill

Use a shell with pipefail enabled. Verify application-level record counts and
Black Vault custody chains on the isolated copy. Recover required roles and
encryption keys separately from approved secret storage. Never point a drill
at production. Retention and deletion require an operator policy and are not
performed by this helper.
