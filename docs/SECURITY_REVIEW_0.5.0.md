# Targeted API ownership checks · 0.5.0

Date: 2026-12-01. This records specific regression coverage, not an exhaustive security review or production assessment.

## Current branch recheck · 2026-12-02

- The current GitHub-based feature branch has session inventory/revocation, refresh-token replay detection, account-scoped login history, TOTP MFA, and Device Trust. The full isolated `scripts/Test-CommunityApi.ps1` suite passed on 2026-12-02 against loopback PostgreSQL, including MFA replay/one-use recovery/disable, device proof and trust-token replay revocation, and the requirement for a fresh TOTP during trusted-device login when MFA is enabled. Support attachment/IDOR boundaries and existing community checks also passed. This is branch-local evidence; it does not demonstrate production deployment or runtime use of a hardware TPM.
- Production still lacks the server-only `Security__TotpEncryptionKey` (read-only verification on 2026-12-01). Production MFA remains fail-closed. No key was read or provisioned, and the Website MFA control must ship with a server release configured with a durable, backed-up key.
- The earlier 2026-12-02 achievement note records an initial incomplete run before the session/device endpoints were ported; it is superseded by this recheck for current-branch status. Achievement catalog and progress assertions also pass in the complete Community API suite.

## Verified in isolated integration tests

- Two separate Member sessions were created. Cross-account edit and delete attempts against a Nexus message returned HTTP 403; the owner's original message body remained unchanged.
- Both accounts subscribed to one forum topic. Removing the second account's subscription preserved the first account's subscription and cleared only the second account's view.
- A SupportAgent reply created a notification for the owner of the other account's ticket. The other account's attempt to mark that notification read returned 404 and left it unread; its owner marked it read with HTTP 204.
- A seeded login-history event was visible to its account. Another account's mark-read request returned 404 and left the event unread; the owner marked it read with HTTP 204.
- A test-only Dispatch announcement started unread for both accounts. After the first account marked it read, its API view was read while the second account still saw it unread.
- A device created for the second account could not be revoked by the first account, even with its own valid password. The request returned 404 and the owner's device list remained active.
- The full `scripts/Test-CommunityApi.ps1` integration suite passed against loopback PostgreSQL and API port 17043 on 2026-12-01. Test fixtures were cleaned. It used the local development credential from the separate AstatRadon-Recovery checkout; no production API or database was contacted.

The integration harness raises its general request budget for the larger suite and keeps its dedicated per-IP authentication throttle check enabled.

## Remaining scope

The named tests cover the specific ownership paths listed above, not every authenticated role boundary or object IDOR path. Full route-by-route authorization review, dependency assessment, penetration testing, TPM-backed runtime validation, and 0.5.0 acceptance remain open.

The Community API runner includes a source-derived Member-denial matrix for all 33 current administrative route shapes. On 2026-12-02, every case passed with HTTP 403 against the isolated loopback PostgreSQL service, and the complete Community API integration suite exited 0. The guard checks source coverage, while the tests cover Member access only; these results do not complete exhaustive authorization, IDOR, penetration, TPM, or release acceptance work.


## Production MFA configuration gate

- A read-only check on 2026-12-01 confirmed the active production API service does not have `Security__TotpEncryptionKey` configured. No key material was read or disclosed, and production configuration was not changed. MFA remains fail-closed until secure provisioning and backup/restore are verified.

## Profile privacy regression

- The isolated Community API suite now confirms that an authenticated account other than the profile owner cannot see XP or achievements when the owner disables achievement visibility. Anonymous and owner-view checks remain in place. The complete isolated API suite passed on 2026-12-01; this adds one focused case and does not complete the broader authorization review.

## Production static-site and API response headers

- On 2026-12-01, read-only inspection confirmed that Nginx serves static pages directly while ASP.NET security middleware covers API responses. Static HTML previously had no security response headers; the live API also did not emit the expected middleware headers. The TLS virtual host now sends one-year HSTS, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, a Permissions Policy disabling camera, microphone, and geolocation, and a restrictive CSP on static routes and all 28 proxied API locations. Source review confirms same-origin scripts/connections, inline styles, data/blob images, and blob workers used by local tools. The sole inline script on `/confirm` is allowed by its exact CSP SHA-256 hash (`sha256-/Olty64N9vBHYXYRmBRwCt2wPDDme38q9PddNr/ZDlM=`); a live-response verifier recomputed the hash from the returned HTML and confirmed CSP permits that exact script. Headless Chrome rendered `/confirm` without a CSP violation. No general `unsafe-inline` script permission is used. Nginx configuration test passed before reload; `/`, `/workspace/`, `/api/health`, `/health`, `/intel/providers`, and `/status/health` returned 200 with all six headers; API health returned ready. No API binary, environment, database, or certificate changes were made.
- Active Nginx site config SHA-256: `038496CCD70C8FDEC8394DB2313FC9D3B1598856DFF3070672411CA744909D84`; API routes snippet: `72C625294D5BCF781184D0633B1BF9B44CB20955237D5911438062366496FA16`; shared headers snippet: `736C17E21DA4B2B8DFDD64AABF3C93E540672AF8FEAFEFC77016C5FECA535AD4`. Root-only rollback copies of changed configs are retained.
- This closes the production proxy configuration spot-check, not a full TLS cipher review, proxy spoofing penetration test, exhaustive authorization review, or release acceptance.
