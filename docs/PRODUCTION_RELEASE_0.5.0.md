# Production release preparation · 0.5.0

This document tracks the 0.5.0 Beta candidate and previous server-preparation archives. As of 2026-12-02, the active static site is `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`, serving the localization-r1 Desktop archive in 12 parts, `/confirm.js`, and the fixed homepage demo script. The previous immutable release remains at `/srv/astatradon/releases/site-20261201-confirm-r1/root`. The 2026-12-02 hotfix changed only `demo.js` (SHA-256 `CB3749EF7744F768832CB91BC2515F6958EF26D949041C4B06D8A382963E4F9B`); public HTTPS returned 200 for `/`, `/demo.js`, `/health`, `/workspace/`, and `/control/`. Root-only snapshot `/root/astatradon/backups/site-demo-hotfix-20261201T224815Z` stores the pre-change site/API targets, Nginx and systemd configuration, and a verified PostgreSQL custom-format dump. The API binary, production environment, Nginx, and database were not changed. Earlier candidate details below are historical. The full 0.5.0 account/API compatibility and release audit remain open. Never overwrite the production environment file or restore/drop PostgreSQL as part of a routine code rollback.

- Refreshed static website: AstatRadon-Website-0.5.0-confirm-r1-candidate.zip · SHA-256 ACBC24CB50D8D1E251A59FDAB91552404F416E0E1695F2F7ED25BE3FE69A70FF (70 files; includes confirm.js).
## Candidate checksums

- Desktop: `AstatRadon-0.5.0-win-x64-localization-r1.zip` · SHA-256 `421B6D6092C665A8A38FACCEF9DC39447DFCBB81DA735DAAA8216ED3EDE3EBC7` (self-contained Windows x64; 149,006,415 bytes; 12 public chunks; launcher overhaul-20261201-r13; no PDB symbols).
- Website: `AstatRadon-Website-0.5.0-localization-r1-candidate.zip` · SHA-256 `AA9A88EF027B5ADB366B660951CF4BCC6869C00FD99E8E232D4F7F7A3A773ECC` (69 files; 12 Desktop chunks; localized Desktop candidate manifest).
- Server preparation: The current server preparation archive contains the Linux x64 API publish, verified 69-file Website candidate, this guide, and a per-file manifest; secrets and PDBs are excluded. Its refreshed outer SHA-256 is recorded in `CHANGELOG.md` and `PLATFORM_OVERHAUL_0.5.0.md` because this guide is included in the archive. Earlier preparation archives are retained.

## Verification state

- Desktop Release solution build: 0 warnings and 0 errors; the full smoke suite passed, including the diagnostic session-preservation guard. The portable Windows package contains the self-contained Desktop/launcher runtime and excludes the Server DLL.
- The latest Gateway change compiled with 0 warnings and 0 errors. Password show/hide is local UI state; the strength hint is local-only and does not alter the server's 8–256 character password validation. The public reset page now matches the same 8–256 rule, includes a local show/hide control, and is part of the deployed Website candidate.
- Website localization checks pass for Academy and CTF titles/difficulties and inventory static HTML labels across all 15 entry pages, including deferred reset-page localization. The latest candidate's 12 chunks reconstruct the Desktop ZIP with matching size and SHA-256; published chunk sizes and the public release manifest were independently checked after activation. Source homepage, release manifest, and existing `dist/` were preserved.
- The API returns structured HTTP 413 for a known `Content-Length` greater than 3 MiB. The latest API integration run passed against the loopback-only PostgreSQL test service: all 16 administrative read and 26 write routes returned 401 without a session and 403 for the Member role; all 20 non-admin `/account/*` routes returned 401 without a session. A source-count guard checks matrix coverage; authenticated ownership/IDOR behavior remains part of the broader open audit.
- The latest isolated Support checks also deny cross-account reply/upload, reject attachment IDs bound to another ticket, and confirm rejected writes do not alter the owner's thread. They cover these Support paths only; other authenticated ownership/IDOR boundaries remain open.
- Profile image API checks exercise PNG/JPEG/WebP decoding, avatar/banner persistence and visibility, malformed-image rejection, and excessive dimensions. The local Windows integration suite passes with SkiaSharp 4.158.0; the `linux-x64` framework-dependent publish carries the matching native library in the separately labelled server archive. This is package preparation only; production remains untouched.
- These checks do not close the full authorization/security audit, broad UI/DPI review, hardware TPM runtime coverage, or production secret-manager provisioning for `Security__TotpEncryptionKey`. A read-only check of the active production service process on 2026-12-01 confirmed that the variable is absent (no key bytes were read or disclosed). MFA enrollment and login therefore remain fail-closed in production. Do not enable MFA for production users until the key is securely provisioned and backed up.
- Workspace Evidence Vault locally encrypts user-selected files in `.arve` containers; filenames/MIME metadata are encrypted and the randomized download name reveals neither. Password and file contents are never sent to or persisted by the site.
- Workspace logout requests `/auth/logout` to revoke the server refresh session, closes the Nexus event stream, clears client tokens, and returns to sign-in. If the server does not confirm revocation, the local exit still occurs and the app reports that limitation.
- Workspace Entity Manager, Link Graph, and Timeline Builder store investigation records in a separate local browser key without network requests. Import merges new IDs and preserves existing ones. JSON backup downloads are unencrypted; the UI warns users to keep them in protected storage.
- Workspace Web Configuration Audit analyzes pasted headers/JSON locally with bounded parsing, common header and CSP checks, wildcard credentialed CORS, cookie flags, duplicate headers, and risky referrer policy. It performs no site fetch and states its limits. Regression tests pass; visual review remains open.
- Workspace domain RDAP lookup submits the domain in a JSON POST to the shared API. The browser does not place the queried domain in a third-party request URL; the server selects the registry through IANA bootstrap and caches redacted results.
- Public Certificate Intelligence submits its domain in a bounded JSON POST to the shared API; GET compatibility remains for older clients. The production API currently returns HTTP 405 for this POST. The deployed website retries against the same-origin API using GET only on 405; the API did not need to be switched for this compatibility update.

## Candidate contents

The ZIP contains `api/`, `site/`, `nginx/astatradon-api-routes.conf`, `release-manifest.json`, and this guide. The manifest lists per-file hashes. It excludes environment files, private keys, database dumps, and PDB symbols. Verify the outer archive hash, then verify every manifest entry before staging.

## Production gate and rollback outline

This section is a checklist for a future, separately approved deployment. The VPS layout and targets recorded in earlier release notes may be stale; inspect actual active service configuration and symlink targets immediately before any approved operation.

1. First install the exact candidate on an isolated server/database. Check additive migrations, current API routes, authorization, TLS routing, health, and account/community flows there.
2. Before any production change, capture the actual site/API symlink targets, Nginx vhost, systemd unit configuration, and a root-only PostgreSQL custom-format backup. Verify backup files are nonempty and checksummed. Do not proceed if any capture fails.
3. Upload the ZIP over SSH/SCP and verify its outer SHA-256. Extract to a new temporary directory, verify `release-manifest.json` and every listed file hash, then copy to new immutable versioned directories. Preserve the active release directories, Nginx configuration, database, and `/etc/astatradon/api.env`.
4. Review the active Nginx locations before merging the candidate route fragment; avoid duplicate locations. Run `nginx -t` before reload. Switch site/API targets atomically only after staged files verify. Restart the API, reload Nginx, and run unauthenticated and authenticated route checks plus health checks.
5. On failure, restore both captured symlink targets and the saved Nginx vhost, test/reload Nginx, and restart the API. Keep the candidate directories and backup for diagnosis. Routine code rollback must not drop additive tables or restore the database; database recovery is a separate reviewed action.

Never copy secrets into the candidate bundle or replace production environment values from it. Production publishing remains separately gated.

- Workspace Web Configuration Audit analyzes pasted headers/JSON locally with bounded parsing, common header and CSP checks, wildcard credentialed CORS, cookie flags, duplicate headers, and risky referrer policy. It performs no site fetch and states its limits. Regression tests pass; visual review remains open.



