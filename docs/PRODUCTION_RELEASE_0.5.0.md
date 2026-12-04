# AstatRadon 0.5.0 Beta candidate

## Production availability check · 2026-12-04

- Read-only HTTPS checks: `https://astatradon.online/` returned HTTP 200, `/download/release.json` returned HTTP 200, and `/api/health` returned HTTP 502. The static homepage is reachable, but API-backed sign-in and community flows are unavailable.
- The latest read-only VPS inspection found `astatradon-api` inactive and the root filesystem full (25 MiB free). Nginx and PostgreSQL were active. The r4 website package is about 148 MiB, so it cannot be staged safely on the current disk. No files, services, configuration, or data were changed during this check.
- Follow-up read-only check at 2026-12-04 14:33 UTC confirmed `astatradon-api.service` is `inactive/dead`, with systemd result `success` and exit status `0`; the root filesystem remains 100% used with 25 MiB available (9.8 GiB total). Inodes are 25% used. No service restart or filesystem cleanup was attempted. The zero exit status alone does not identify why the service stopped.
- A later read-only syslog review found repeated kernel OOM kills of the API on the 1 GiB VPS, including 2026-12-04 07:41:40 UTC (API memory peak 143.3 MiB), following earlier OOM events and core dumps. systemd restarted it 34 times by that point. At 07:42:44 UTC systemd began a separate stop; it started the service again at 07:42:48 and began stopping it at 07:43:19. Current systemd metadata reports inactive/dead with `Result=success`, `ExecMainStatus=0`, and no restarts after that. No matching `systemctl` entry was found in `/var/log/auth.log`, so the initiator of the final stop is unknown. A read-only memory snapshot showed 843 MiB total, no swap, and 156 MiB available; the root filesystem still had only 25 MiB free. No service, configuration, file, or data was changed.
- Read-only inventory of seven legacy staging directories (`release-0.4.83-20261130` and suffixes `b` through `g`) found 92 files in each, no symbolic links, and about 78.3 MB per directory (about 522 MiB total). A filename scan did not find `.env`, database, SQLite, PEM, or key files. Their targets are not the active API/site symlinks. No copy or deletion was performed; treat these as unreviewed deployment artifacts until individually checksummed and backed up. Their removal still requires explicit approval.
- Latest fingerprint-pinned, read-only SSH inspection at 2026-12-04 18:30 UTC found only 14 MiB free on `/` (9.8 GiB total), `astatradon-api.service` inactive since 07:43 UTC, and 132 MiB available RAM with no swap. API and website links still point to `api-20261130-0483g` and `site-20261203-workspace-locale-r1`; root page is HTTP 200, `/api/health` is HTTP 502, and `/releases/desktop/release.json` is HTTP 404. Disk usage is concentrated in `/srv/astatradon` (5.0 GiB: 3.0 GiB releases, 525 MiB staging, 1.5 GiB backups), `/var` (752 MiB), and `/root` (228 MiB). The seven November 30 staging trees each contain 92 files and about 78.3 MB; checksums show two duplicate groups (`a`–`c` and `d`–`g`), with no references from systemd or Nginx. Keeping `c` and `g` would preserve one copy of each content set; removing the other five could recover about 373 MiB. No production files or services were changed; cleanup still needs explicit approval.
- Production website/API publication is blocked until VPS storage is safely remediated and API health is restored. Do not remove historical releases, logs, caches, or database files without a fresh inventory and explicit approval.

## Current candidate artifacts

All candidate archives are local preparation artifacts. They have not been released or deployed to production.

- Desktop x64 (latest candidate): `AstatRadon-0.5.0-overhaul-20261204-r6-win-x64.zip` · 149,008,911 bytes · SHA-256 `0839B7F85F4DD225F9104C44D754C03F1674E6D3FF96233630D314A7AD913C5B`. The packaged launcher ProductVersion points to source commit `662c2565e119b6b7daa1e3cdef82e20472f57dc1`; 543 manifest entries were verified with zero mismatches and no PDB files.
- Website (latest candidate): `AstatRadon-Website-0.5.0-overhaul-20261204-r9-candidate.zip` · 148,455,141 bytes · SHA-256 `97B214BE1595113C4F2B1D69A75FEF27ACF3410F94FEF48820295847D6690D7C` · 12 Desktop download chunks reconstruct the r6 Desktop archive byte-for-byte (149,008,911 bytes, matching SHA-256).
- Previous r4/r7/r8 Desktop and Website archives are superseded candidates; do not stage them.
- Server preparation (latest candidate): `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r8-preparation.zip` · 208,155,449 bytes · SHA-256 `046CB22E37876EF5B713B32CA1F0E79E571F99AEBF4C8076F4FDDF07E58AB52A`. Built from a fresh Linux x64 API publish at current source commit `662c256`, Website r9 and Desktop r6. Verified 389 API and 70 Website file entries against the manifest and both embedded package hashes; no PDB, secret, key, environment, or database dump files were included. This is a local preparation artifact only.

The packages exclude environment files, private keys, database dumps, and PDB symbols. Manifests provide per-file checksums. Verify the archive and every manifest entry before staging.

## Verification completed

- 2026-12-04: All nine `tests/Website/test-*.cjs` checks passed, including the six canonical/API-served outage-message clients and Russian localization guard for threat-map provider status. `AstatRadon.Smoke` passed. The r6/r9 candidate checksums and cross-archive reconstruction were verified. Production remains unchanged; full release gates are still open.
- 2026-12-04: Rebuilt API for Linux x64 from the current source, then verified the server-preparation archive contains 389 API and 70 Website files, matching per-file size/SHA-256 records and Desktop/Website archive hashes; no PDB, secret, key, environment, or database dump files were included.

- 2026-12-04: Added a forum vote ownership probe: a topic author attempted to remove a different account's helpful vote; the API returned 204 and the original voter's read still reported `myVote=true` and one helpful vote. The full Community API suite passed on isolated API port 17049, fresh UTF-8 PostgreSQL port 55437, and disposable Mailpit. Fixture counts were zero and all listeners were stopped. Production was not used.
- 2026-12-04: Extended forum authorization coverage with a same-account cross-parent post-edit probe. A reply created under a second topic was submitted to the first topic's edit route; the API returned 404 and the original reply stayed unchanged. The full Community API suite passed on loopback API port 17048 and a fresh UTF-8 PostgreSQL cluster on port 55436, with isolated Mailpit on port 11025. Post-run SQL counts for generated accounts, Dispatch fixtures, and custom roles were zero; all test processes were stopped. Production was not used.

- `dotnet build AstatRadon.sln -c Release`: 0 warnings, 0 errors on the main-based PR worktree.
- `AstatRadon.ServerChecks`: passed, including TOTP, role permissions, and fail-closed authentication and health behavior.
- `scripts/Test-CommunityApi.ps1`: rerun after strengthening the cross-account session-family revocation assertion; passed against a fresh UTF-8 PostgreSQL test cluster bound to `127.0.0.1:55435` and API port `17047`. Post-run fixture counts were zero; the test API and isolated database were stopped. Production was not used.
- `AstatRadon.Smoke`: passed, including local persistence, backup merge, DPAPI Device Trust fallback, and Desktop UI wiring guards.
- `node scripts/Test-IntelRouting.cjs`: passed.
- JavaScript syntax check for the Workspace script: passed.
- The source worktree also passed isolated Community API/PostgreSQL checks. Full visual and hardware TPM checks remain open.
- 2026-12-04 spot check at 1426×913 found the Investigations action row clipped its final button. Actions now wrap to two rows; all six buttons were visible in a second live Desktop check. Added a smoke source guard for the separate rows. After this fix, the Release solution build passed with 0 warnings/errors and all Desktop Smoke checks passed.
- The Windows review device reports `TpmPresent=False`; the DPAPI software Device Trust fallback passed the smoke suite. TPM-backed runtime verification still requires supported hardware.

## Release gates

This candidate is not yet accepted. Complete the cross-account authorization audit, broad visual review across display scales, TPM-backed runtime checks on supported hardware, and production MFA-key provisioning/backup review. Confirm the current API health and run the complete release flow in an isolated environment against a disposable database.

Before any production change, independently inspect current service configuration and active release targets. Capture and checksum a root-only database backup and configuration snapshot. Preserve the active site/API releases, server environment, and database. Stage immutable versioned directories and verify manifests before switching. Test the proxy configuration before reload and validate both public and authenticated flows afterward. Keep rollback paths and fresh backups available.

Production publishing is a separate action. Do not copy candidate environment files or secrets to the server, or restore/drop production database data as part of a routine rollback.
