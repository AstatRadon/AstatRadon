# Production release procedure · 0.4.75

**Superseded. Do not use this bundle.** The 0.4.75 portable archive packaged an older prebuilt Gateway launcher. Use `docs/PRODUCTION_RELEASE_0.4.76.md` and its matching artifacts instead.

This is a preparation document only. Do not run it until isolated API/database verification passes and the owner explicitly approves the production switch. Never replace the server's environment file or restore/drop PostgreSQL as part of a routine code rollback.

## Read-only VPS snapshot

On 2026-11-30, a read-only SSH inspection found the API service active as `astatradon-api.service` (user `astatradon`) with `WorkingDirectory=/opt/astatradon/current`, resolving at that time to `/opt/astatradon/releases/api-20261129-community`. Nginx and PostgreSQL were active. The configured website root is `/srv/astatradon/current`, resolving at that time to `/srv/astatradon/releases/site-20261129-017`; Nginx proxies the API to `127.0.0.1:7043`.

On 2026-11-30 23:14 UTC, a fresh root-only snapshot was created at `/srv/astatradon/backups/release-prep-0.4.57-20261129T231432Z`. It contains compressed copies of the actual current website and API release directories, the Nginx vhost, the PostgreSQL custom-format account database dump, and the exact active symlink targets. The directory is mode `700`; its files are mode `600`. `sha256sum -c SHA256SUMS` returned `OK` for all six files. Re-read all targets immediately before any approved deployment because production may change after the snapshot.

## Candidate checksums

- Desktop/API archive: `AstatRadon-0.4.75-win-x64.zip` · SHA-256 `B1602CF8C75C5E305F84FA7B3C16F0A5D9C3196477A3FC2D4DDFE1717014B6C3`.
- Website archive: `AstatRadon-Website-0.4.75-candidate.zip` · SHA-256 `0B03E72A1CDAFBA3C8FEC0B94285CB6D12F6961CFAD3A7A7DDE0C8E8103C0183`.
- Server-preparation archive: `AstatRadon-Server-Release-0.4.75-preparation.zip` · SHA-256 `BFC1A033B665DC127F19F651FFB3E19F67F437DF9B4524C4BBEDB48E3890AF32`.
- Server preparation archive checksum is recorded in `docs/SITE_DEPLOYMENT.md`; a bundle cannot contain its own checksum.
- Active scheduled `Maintenance` now overlays the corresponding component status in public health snapshots. An actual `Outage` remains authoritative and is never hidden by the schedule. Public System Status separates future `Maintenance` entries into a planned-work list; Owner cancellation remains audited through the existing resolution endpoint.
- No tests or authenticated API/database verification were run. The RDAP endpoint and consent flow remain unverified. Do not deploy until the specified verification passes, the backup is refreshed immediately before switching, and the owner approves.
## Candidate inputs

- Bundle: `artifacts/AstatRadon-Server-Release-0.4.75-preparation.zip`
- Verify the bundle SHA-256 against the value in the accompanying `docs/SITE_DEPLOYMENT.md` release record. The bundle cannot include its own checksum.
- Website: `site/`
- API publish output: `api/`
- Nginx candidate: `nginx/astatradon-api-routes.conf`

## Backup gate (run as root on the VPS only after approval)

Capture the actual current targets immediately before changing anything. Do not use release directory names copied from older notes.

```sh
set -euo pipefail
stamp=$(date -u +%Y%m%dT%H%M%SZ)
backup="/srv/astatradon/backups/release-$stamp"
mkdir -m 700 -p "$backup/nginx"
site_target=$(readlink -f /srv/astatradon/current)
api_target=$(readlink -f /opt/astatradon/current)
test -d "$site_target"
test -d "$api_target"
printf '%s\n' "$site_target" > "$backup/site-target"
printf '%s\n' "$api_target" > "$backup/api-target"
cp -a /etc/nginx/sites-available/astatradon.online "$backup/nginx/astatradon.online"
sudo -u postgres pg_dump --format=custom astatradon_accounts > "$backup/astatradon_accounts.dump"
chmod 600 "$backup/site-target" "$backup/api-target" "$backup/nginx/astatradon.online" "$backup/astatradon_accounts.dump"
test -s "$backup/astatradon_accounts.dump"
sha256sum "$backup/astatradon_accounts.dump" > "$backup/astatradon_accounts.dump.sha256"
```

Do not proceed if either target, Nginx backup or database dump is missing/empty. Keep the backup directory root-only.

## Stage and switch

1. Upload the preparation ZIP over SSH/SCP and verify the outer SHA-256 against the candidate value above before extracting.
2. Extract under a new versioned temporary directory. Verify `release-manifest.json`, every listed API and site file checksum, and `nginxRoutesSha256` before copying any files.
3. Review active Nginx locations before merging the candidate routes. Do not add duplicate `location` blocks. Run `nginx -t` before reload.
4. Copy site and API into new immutable release directories. Preserve the current directories, `/etc/astatradon/api.env`, systemd unit and database.
5. Switch `/opt/astatradon/current` and `/srv/astatradon/current` atomically only after staged files match their checksums. Restart `astatradon-api.service`, reload Nginx, then perform the release's authenticated/unauthenticated route and health checks.
6. If any check fails, immediately use the rollback below. Keep the new directories and backup for diagnosis.

## Roll back code/configuration

Replace `$backup` with the exact root-only directory created above. Restore both targets from the captured files, restore the saved Nginx vhost, test and reload Nginx, then restart the API. Do not guess a release name from earlier notes.

```sh
set -euo pipefail
backup=/srv/astatradon/backups/release-REPLACE_WITH_CAPTURED_TIMESTAMP
site_target=$(cat "$backup/site-target")
api_target=$(cat "$backup/api-target")
test -d "$site_target"
test -d "$api_target"
ln -sfn "$site_target" /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
ln -sfn "$api_target" /opt/astatradon/current.rollback
mv -Tf /opt/astatradon/current.rollback /opt/astatradon/current
cp -a "$backup/nginx/astatradon.online" /etc/nginx/sites-available/astatradon.online
nginx -t
systemctl restart astatradon-api.service
systemctl reload nginx
```

The release adds no new destructive migration. Routine rollback retains additive tables and user data. Restore the database dump only under a separately reviewed recovery decision.





## Candidate checksums

See docs/SITE_DEPLOYMENT.md for the outer package hashes. Desktop and site are candidates only; the server has not been contacted.
























