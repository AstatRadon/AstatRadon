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

For a recovery drill, use a separate PostgreSQL instance with a compatible
version. Set PGHOST, PGPORT, PGUSER and the appropriate protected credential
source for that instance before running the commands. Confirm the destination
host independently. The helper does not identify production hosts.

    python3 scripts/Verify-PostgresBackup.py --archive /secure/backups/astatradon-20261224.age --identity /secure/backup-identity.txt
    bash scripts/Restore-PostgresVerification.sh /secure/backups/astatradon-20261224.age /secure/backup-identity.txt astat_verify_drill

The restore helper verifies the checksum and decrypted archive format first.
It creates a new database with the astat_verify_ prefix, refuses existing
databases and restores in a single transaction. It prints a table count.
On failure the newly created database remains for inspection. The helper
never drops databases. Remove the drill database only after an operator
confirms its identity and approves removal.

A successful restore and table count do not establish application integrity.
Compare expected table and record counts, verify Black Vault custody chains
and test application reads against the isolated database. Recover required
roles and application encryption keys separately from approved secret storage.
Do not connect a production application to the drill database. Retention and
deletion require an operator policy and are not performed by these helpers.

## Retention review

The owner selected a 30-day target for technical logs and backup archives.
Review encrypted archive rotation without deleting files using
`python3 scripts/Rotate-PostgresBackups.py --directory /secure/backups --identity /secure/backup-identity.txt`.
The helper rejects incomplete or unsafe archive/manifest pairs in every mode.
It verifies the newest archive and every expired candidate before
proposing removal. It preserves the newest archive even when older than 30 days.
The operator may add `--apply` after reviewing the proposed removals.
This helper does not schedule itself or manage off-site copies. Verify actual
rotation, restore capability and retention at every storage location separately.

## Nginx log retention

The candidate configuration in `docs/nginx/astatradon-logrotate.conf` rotates
only the two AstatRadon Nginx logs daily, retaining up to 30 rotated files and
setting a maximum age of 30 days. Nginx is asked to reopen its logs after rotation.
This is a deployment template and is not installed automatically.

Before installation, inspect the existing system logrotate rules for overlapping
paths, confirm Nginx executable and permissions, and verify the host runs
logrotate daily. Run `logrotate --debug /path/to/astatradon-logrotate.conf`
to inspect the proposed actions without changing logs. Confirm effective
rotation and disk use after an authorized deployment. Age checks run during
rotation and do not guarantee deletion at an exact time. System journal,
hosting, application and backup retention require separate verification.

### Daily retention review on Linux

The example units in `docs/systemd/` run a daily, read-only review of the
30-day backup retention target. They are templates and are not installed by
the build. The service deliberately omits `--apply`. It validates encrypted
archives using the same verifier as manual review and reports candidates to
the system journal. A second read-only invocation reports expired archive
candidates after verification. Both invocations must succeed.

Before an authorized installation, confirm the dedicated service account,
paths, permissions and availability of Python, age and pg_restore. The
identity must be readable by the service account and kept outside the backup
directory. Adjust paths to match the host. Review the unit with
`systemd-analyze verify` and run the service manually in an isolated
environment. Review its journal and timer status after installation.

Deletion remains a separate operator action after reviewing candidates.
The newest archive is always retained. Off-site copies and journal retention
require separate configuration and verification.

The service also fails when no backup exists, the newest verified archive is
older than 48 hours, or its timestamp is in the future. This threshold assumes
daily backups. Adjust the script if the backup schedule differs. Health checks
cannot be combined with deletion.

## API journal retention template
The files in docs/systemd/astatradon-api.service.d and docs/systemd/journald@astatradon.conf.d configure a dedicated API journal namespace with persistent storage, daily rotation and a 30-day maximum retention target. Install the drop-ins and verify systemd namespace support before enabling on a server. Journal vacuuming operates on archived files and can remove data earlier under disk pressure. Nginx, PostgreSQL, mail and hosting logs require separate review. Database audit records have separate retention rules.

## Optional deletion service

The default retention service only reviews candidates. After operator approval, install the separate `astatradon-backup-retention-apply.service` and enable the supplied `astatradon-backup-retention-apply.timer` instead of the review timer. It checks the newest backup first, then verifies expired pairs before deletion. The backup service account needs write access to the backup directory and read access to the identity. Test permissions and restore procedures before enabling it. No service is installed automatically.
