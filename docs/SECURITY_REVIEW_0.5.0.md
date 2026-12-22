# Targeted security review · 0.5.0 local candidate

## 2026-12-14 · Trusted-device strict IP checks

- Centralized IP comparison used by both Device Trust challenge issuance and login. Strict mode denies mismatches before issuing a challenge or session; IPv4-mapped IPv6 values compare consistently, and missing or malformed addresses fail closed.
- ServerChecks now asserts both endpoint guards and exercises matching, changed, mapped IPv4, IPv6, malformed, and missing address cases. The full Release ServerChecks suite passed. No public service or account data changed.

## 2026-12-14 · Windows Security audit cancellation

- Arsenal's Defender/Firewall read-only check now links the user's cancel action to the PowerShell child process, kills the process tree when cancelled, requires exit within two seconds, and clears cancelled output. Failure to stop the child is reported separately. The independent 10-second timeout remains fail-closed. The full Release solution build and Desktop Smoke passed; no system security configuration is changed.

## 2026-12-14 · Release-package origin allowlist

- The package downloader accepted any HTTPS `*.astatradon.online` subdomain even though release archives are served from the public apex. It now accepts only `https://astatradon.online/download/` or HTTPS loopback for local development; rejected subdomains are stopped before an HTTP request. Desktop release controls use the canonical public download origin, and server-provided download links are shown only for the official apex.
- Desktop API settings and the legacy `/api` normalizer now match the networking boundary (`astatradon.online`, `api.astatradon.online`, or loopback). Smoke checks reject API and unexpected subdomains as package origins; the full Release solution build completed with zero warnings/errors and Desktop Smoke passed. The 54 Website/Control Center regressions and full PostgreSQL CI passed for the preceding legal-gate change; CI for this source update is pending.
- No public Website asset, production service, or account data changed.

## 2026-12-14 · Shared public-legal approval gate

- Centralized Terms/Privacy release validation in `scripts/PublicLegalGate.psm1`. Website candidate generation, downloaded-bundle verification, and the live-site preflight now share the same checks for a non-draft registration version, absence of draft/non-operative markers, and an exact version match.
- Added fixture coverage for both documents and connected it to Windows Quality CI. The fixture accepts approved matching content and rejects draft markers, mismatched versions, and a draft registration version. Local PowerShell regression and all 54 Website/Control Center regressions passed; the bundle verifier rejected the current draft-bearing Website candidate.
- The live legal pages remain unapproved, so public Website publication is still blocked. No public assets or services were changed.

## 2026-12-14 · Unapproved legal pages block release bundles

- The site candidate builder copied draft Terms and Privacy pages into website bundles, while the paired release verifier did not inspect them. A candidate could therefore appear structurally valid while carrying documents explicitly marked as unapproved and non-operative.
- Candidate generation now stops before creating output unless both public legal pages match their account-registration versions and contain no draft/non-operative marker. The paired bundle verifier enforces the same checks against the actual Website archive. Local negative checks confirmed both paths reject the current draft pages; no public site or API was changed.
- GitHub Quality run #526 passed the project regression suites for the source commit containing these guards. The archive rejection itself was separately exercised locally against the draft-bearing bundle.

## 2026-12-14 · Desktop API origin allowlist

- Desktop authentication previously accepted any HTTPS subdomain under `astatradon.online` as an API origin. The Gateway sends credentials to that configured origin, so the broad suffix check trusted more hosts than the product uses. The client now accepts only `astatradon.online`, `api.astatradon.online`, or HTTPS loopback for local development; other subdomains, URL credentials, query strings, and fragments are rejected.
- Desktop Smoke passed with both approved production hosts and a rejected unexpected subdomain. The complete Release solution build completed with 0 warnings and 0 errors. This is a targeted configuration-hardening check, not a penetration test; no public service or account data changed.

## 2026-12-14 · Redirects disabled for Desktop public-feed lookups

- Desktop lookups for Certificate Transparency, CISA KEV, and NVD use fixed HTTPS provider URLs, but their default `HttpClientHandler` followed redirects. A provider response could therefore send the client to a different host. These read-only requests now disable automatic redirects and cookies, matching the existing redirect policy used by other provider clients.
- Verification: full Release build and Desktop Smoke checks passed; this change does not add a provider integration test, so live redirect behavior remains unverified. No production service, host, or user data was changed.

## 2026-12-14 · Correction to IPv6 SRv6 review note

- The preceding review incorrectly described `5f00::/16` as an accepted destination. `ToolPackageStore.IsPublicAddress` already allows only `2000::/3` IPv6 destinations, so `5f00::/16` was rejected before the redundant condition was added. The reported SSRF gap was not present.
- Removed the redundant condition and its non-regression test. No security defect or fix is claimed for this range. The previous commit remains in branch history; this correction supersedes its inaccurate description.
- Evidence: the existing `/3` prefix check in `ToolPackageStore.IsPublicAddress` rejects `5f00::/16` independently. No production service, host, or user data was changed.

## 2026-12-13 · IANA IPv4 special-purpose RDAP filtering

- The RDAP connection filter previously accepted most of `192.0.0.0/24`, including protocol-assignment addresses that are not globally reachable. It also rejected the entire `192.0.0.0/24`, including the two exceptions IANA marks globally reachable (`192.0.0.9` and `.10`).
- The filter now rejects that /24 except for those two globally reachable anycast addresses. The existing `192.0.2.0/24` documentation block remains denied.
- ServerChecks now cover `.1`, `.8`, `.170`, `.171`, `.255`, the `.9`/`.10` exceptions, and the documentation block. The full ServerChecks suite passed, and the complete Release solution built with 0 warnings and 0 errors.
- Registry basis: [IANA IPv4 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv4-special-registry), accessed 2026-12-13. This is a targeted address-filter review, not a penetration test. No production service, host, or user data was changed.

## 2026-12-09 · NuGet vulnerability feed recheck

- Queried the configured NuGet vulnerability source during the current candidate review with transitive dependencies enabled. All eight solution projects reported no known vulnerable packages.
- This result is limited to NuGet advisories visible from `https://api.nuget.org/v3/index.json` at check time; it does not cover non-NuGet tools, runtime images, or undisclosed vulnerabilities.

## 2026-12-09 · TOTP plaintext length validation

- TOTP protection previously authenticated arbitrary plaintext lengths even though `CreateSecret()` emits exactly 20 bytes and RFC 6238 provisioning uses that fixed secret length. A malformed but AEAD-valid database value could therefore pass decryption with an unsupported secret size.
- `Protect` now rejects non-20-byte secrets and `Unprotect` rejects an authenticated plaintext of any other size, clearing the buffer before throwing. ServerChecks exercises both a rejected short input and a valid AES-GCM envelope containing a 19-byte plaintext; the complete ServerChecks program passed.
- This is narrow input-shape hardening, not a penetration test. The MFA encryption key remains a deployment secret with independent recovery unverified. No production service or data changed.

## 2026-12-07 · Production Owner route and Control Center checks

- After the tested Owner release-edit API/UI delta was deployed, an unauthenticated PUT to `/api/account/admin/releases/1` returned HTTP 401. The deployed Control Center JavaScript hash matched the candidate, and the static page response retained HSTS, CSP, `nosniff`, frame denial, and `no-referrer` headers.
- API health returned `ready` with build hash `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`. The database schema and account data were not modified by the deployment. This verifies anonymous denial and response headers for this route/page, not every authenticated owner/role boundary or a full penetration test.

## 2026-12-07 · Rank filter injection regression

- Extended the isolated Community API/PostgreSQL suite with SQL-like `period` and `direction` inputs for `/rank/leaderboard`; both are rejected with HTTP 400. Existing overall, seasonal, and per-direction XP assertions passed in the same run.
- The complete suite exited 0 against a fresh loopback-only PostgreSQL 16 clone. The test API exited and clone was stopped; production and the source test cluster were not used.

## 2026-12-07 · Packaged public-copy coverage

- Extended the development/recovery disclosure regression to scan Startup sources in addition to the Website and Desktop sources.
- The release-bundle verifier now checks the generated portable Desktop `README-START.txt` as well as source copy, preventing internal development/recovery history from entering the downloadable package. The 161-source text scan and Desktop/Website/server bundle verification passed.

## 2026-12-07 · SQL interpolation guard and dependency advisories

- The SQL source guard now proves it catches interpolated strings passed directly to `NpgsqlCommand`/`CreateCommand`, assigned to `CommandText`, or first assigned to an `sql` variable, while allowing a constant SQL string. No interpolated SQL command text remains in the API source.
- The API moderation and Rank leaderboard use static SQL statements with bound parameters. Full isolated Community API/PostgreSQL integration passed after the leaderboard refactor, including seasonal and per-direction rankings; ServerChecks passed after the guard fixture was added.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` queried NuGet and found no vulnerable packages in all eight solution projects. This is current-source dependency evidence, not a penetration test or complete security audit.

## 2026-12-06 · Achievement catalog integrity guard

- ServerChecks now verifies the runtime catalog contains at least 60 distinct achievement definitions and that each definition has a title, description, category, condition, icon, and supported rarity. The current runtime catalog contains 64.
- Release ServerChecks completed successfully. This confirms catalog metadata and count; it does not independently validate every award condition against database fixtures.

## 2026-12-06 · Moderator audit-log boundary

- Added a direct negative authorization test for a Moderator reading `/account/admin/audit`. The scenario asserts HTTP 403 and complements the existing server-derived capability assertion (`canViewAuditLogs=false`) and positive Admin audit read.
- The Moderator audit-read denial was verified in the full isolated Community API/PostgreSQL suite on 2026-12-06: the request returned HTTP 403.

Date: 2026-12-01. This records a source-level spot check, not a complete security audit or production assessment.

## 2026-12-06 · Custom-role priority escalation regression

- Added an isolated integration assertion that an administrator cannot raise an existing custom role's priority after creating it. The API rejected the increase with HTTP 400; the role remains at its lower stored priority.
- The complete Community API/PostgreSQL suite passed against the retained PostgreSQL 18.6 cluster on loopback. Generated fixtures were cleaned, and API, PostgreSQL, and Mailpit listeners were stopped. Production was not used.
- This adds a regression guard for one role-hierarchy boundary; it does not replace the broader authenticated permission and object-ownership review.

## 2026-12-06 · Dependency and browser-rendering spot checks

- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` queried the configured NuGet source and reported no vulnerable packages in all eight solution projects.
- Reviewed Website `innerHTML` sinks in the source tree. Dynamic entity/profile and error content is placed using text nodes or `textContent`; remaining markup assignments are fixed literals. This is a targeted source review, not a complete XSS assessment of all sinks, templates, or third-party code.

## 2026-12-06 · Community route inventory and anonymous denial

- Added 33 unauthenticated probes for authenticated Community feature routes and a one-to-one method/path classification assertion covering all 68 declarations in `CommunityEndpoints.cs`.
- The full isolated Community API/PostgreSQL suite passed, including all 33 new 401 checks and the 68-route inventory assertion. Generated fixtures were cleaned, and the loopback test services were stopped. Production was not used.
- This verifies anonymous denial and route classification. It does not prove each route's authenticated role, ownership, or object-level authorization behavior.

## 2026-12-06 · Program route inventory and trusted-device denial

- Extended the integration guard to map all 67 method/path combinations declared in `Program.cs` one-to-one to explicit authorization/public probes, in addition to the 68 `CommunityEndpoints.cs` routes. `MapMethods` declarations are expanded per HTTP verb (including GET/POST variants for DNS, RIPE, RDAP, and certificate lookups). Added runtime anonymous 401 probes for `/auth/device/challenge` and `/auth/device/login` using empty JSON requests.
- The complete isolated API/PostgreSQL suite passed after the change: both route inventories matched exactly, both trusted-device probes returned 401, and the remaining integration cases completed successfully. Test services were loopback-only and stopped afterward; production was not used.
- The one-to-one inventory proves every method/path route declared in those two endpoint source files has a corresponding classified probe. It does not prove exhaustive authenticated permission, ownership, or object-level behavior for all 135 mapped routes; the overall security review remains targeted and incomplete.

## 2026-12-05 · Email lifecycle integration coverage

- The isolated email integration now exercises the real registration, email confirmation, login/logout, password reset and post-reset session revocation routes using a randomly named QA account and loopback Mailpit. Invalid/replayed confirmation and reset tokens are denied; the old password is denied and the newly set password succeeds.
- Cleanup is scoped to the exact generated fixture email. The complete integration run passed against the local isolated PostgreSQL cluster; the cluster and API were stopped. Production data and configuration were not used.
- This is functional lifecycle coverage, not a review of SMTP provider security, reset throttling under load, or a full auth penetration test.

## Reviewed

- `src/AstatRadon.Server/Program.cs`: session issuance stores SHA-256 digests of access and refresh tokens; refresh rotation uses the digest; `SignedInAccountId`, `ReadAdminActor`, and `ReadLockedActor` authenticate against active, unexpired sessions. Admin actor queries require confirmed, non-deleted accounts and reject blocked or currently suspended accounts.
- `src/AstatRadon.Server/Security/RolePermissions.cs`: asynchronous permission decisions load the server-side role catalog; the `Owner` role receives permissions only when its account ID matches the configured owner ID. Account-supplied role claims are not the authorization source in these helpers.
- API response middleware sets `nosniff`, frame denial, `no-referrer`, a restrictive Permissions Policy and CSP. HSTS is emitted for non-development, non-loopback HTTPS requests. On 2026-12-01, the production TLS virtual host and forwarding configuration were inspected read-only. Nginx proxies API traffic to loopback and forwards Host, client address, forwarded address, and scheme. The application enables only X-Forwarded-For and X-Forwarded-Proto processing with framework defaults (one-hop limit and loopback proxy trust); the configured upstream is 127.0.0.1. Static routes previously bypassed the API middleware and lacked response security headers. A location-scoped policy was deployed on static routes and included from all 28 proxied API locations: one-year HSTS, nosniff, DENY framing, no-referrer, camera/microphone/geolocation disabled, and CSP. The CSP was reviewed against static source use: scripts and network requests are same-origin, styles allow inline style attributes, images allow local/data/blob, and blob workers are permitted for the local regex checker. Nginx configuration test passed before reload; API health remained ready. This is a focused proxy/header check, not TLS cipher scoring or a full proxy spoofing penetration test.
- A source search across Website JavaScript found `innerHTML` assignments only for fixed markup strings; no `eval`, `new Function`, `document.write`, or `insertAdjacentHTML` call was found. This is a source-pattern scan, not runtime XSS testing.
- The isolated Community API suite now checks every enumerated administrative route: 16 read routes and 26 write routes return 401 without a session, and all 42 return 403 for a Member session. A source-count guard fails when the API adds an admin route without expanding the matrix. Other cases exercise selected Admin/Owner and target-object boundaries. This does not establish that every authenticated role boundary or target-object authorization is correct.
- The isolated suite separately verifies that a Moderator cannot start an administrative password reset or anonymize an account without `ManageAccounts`; both denial probes use a nonexistent target so a missing guard cannot mutate a fixture account. This is a focused role boundary, not coverage of every permission/target pair.
- The same suite enumerates all 20 non-admin `/account/*` routes and confirms each returns 401 without an active session; a source-count guard detects a newly declared account route missing from the matrix. This verifies anonymous denial only and does not prove authenticated ownership or IDOR behavior for every route.
- `CommunityEndpoints.cs` support routes bind each attachment to both its ticket and attachment ID and filter ticket reads/writes by owner or server-computed `ManageSupport`. The isolated suite now verifies that another account cannot read, reply to, or upload to a private ticket; an attachment ID from a different ticket cannot be rebound through a valid ticket URL; denied writes leave the ticket unchanged; and attachment hashes are checked before download. This is support-specific coverage, not proof of every API ownership boundary.
- Profile image validation checks PNG/JPEG/WebP dimension headers, enforces 4096 px per side and 8,388,608 pixels total, and fully decodes with SkiaSharp before storage. Isolated API checks verify successful decoding for all three formats, valid avatar/banner upload, public visibility, owner access to hidden images, malformed-image rejection, and oversized-dimension rejection. Decoding validates image structure but is not malware scanning; decoder security still depends on keeping SkiaSharp and native Skia assets patched.
- Public intelligence lookups use a dedicated cache with a 64 MiB payload-estimated capacity and a 4 MiB per-entry ceiling; unusually large values are returned uncached. Cache hit and oversize-skip behavior are covered by Desktop smoke checks. This is an application-level payload estimate, not a hard process-memory quota.

## Not covered

This review did not exhaustively enumerate and exercise every API route, test every role/IDOR boundary, run a penetration test, or evaluate third-party dependencies. Production proxy/header configuration received a focused spot-check documented below. The isolated API suite remains the stronger automated evidence for the specific cases it covers; full authorization/security review remains an open release gate.

## Production MFA configuration timeline

- An earlier read-only check on 2026-12-05 found `Security__TotpEncryptionKey` absent from the active API process and both MFA tables absent. That observation was superseded later the same day after production provisioning/migration; it must not be used as the current readiness state.
- Latest fingerprint-pinned read-only check on 2026-12-05 confirmed the active API process has `Security__TotpEncryptionKey` and PostgreSQL database `astatradon_accounts` contains `astatradon.account_mfa` and `astatradon.mfa_recovery_codes`. The key value was not read or printed; API, PostgreSQL, and Nginx are active. No production settings, services, or account data changed during this check. Independent recovery outside the current Windows profile remains unverified, so the MFA recovery gate stays open.

## Latest isolated integration run

- On 2026-12-01, `scripts/Test-CommunityApi.ps1` completed with exit code 0 against the loopback development PostgreSQL service (`127.0.0.1:55432`) and isolated API port `17043`. It exercised all 42 enumerated admin routes for anonymous and Member denial, all 20 private-account routes for anonymous denial, plus MFA, Device Trust, role/capability boundaries, support IDOR, forum/community, profile privacy and image decoding, Academy/CTF progression, DNS/RDAP inputs, and rate limiting. A separate post-run query confirmed zero generated `nexustest_`/`nexusother_` accounts and zero Dispatch fixture announcements remain. This improves coverage but is still not an exhaustive authorization review or production assessment.

## Additional regression cases added

- The isolated suite now creates two independent member sessions and probes edit/delete attempts against the first account's Nexus message using the second account. Both requests must return 403, and the original message body must remain unchanged.
- The forum subscription check now subscribes both accounts to the same topic, removes only the second account's subscription, then reads the topic as both accounts and asserts the resulting per-account `subscribed` flags.
- The support-notification check creates a real staff reply on the second account's ticket, verifies the notification is visible only to that owner, rejects a cross-account mark-read with 404, and confirms the owner can mark it read with 204.
- The login-history check seeds an event for the second account, rejects the first account's mark-read request with 404, verifies the event remains unread, and confirms the owner can mark it read with 204.
- The Dispatch check seeds a test-only announcement and confirms that marking it read for one account does not change the unread state seen by the other account.
- The Device Trust check seeds a device for the second account, rejects the first account's password-confirmed revoke request with 404, and confirms the device remains active in its owner's inventory.
- All six ownership areas passed on 2026-12-01 in the full API integration run against loopback development PostgreSQL and API test port 17043. The harness uses the `local-pg.xml` credential from the separate `AstatRadon-Recovery` checkout; the isolated overhaul checkout does not contain that local secret. The general test request budget is raised while the separate authentication throttle probe remains active. Generated fixtures were cleaned by the script. Production was not used.
- The forum suite now also creates two topics and a reply owned by the same test account, then tries to edit that reply through the other topic's URL. The API returns 404 and a subsequent read confirms the reply body and edit timestamp are unchanged. This checks the route's parent/child binding independently of the author check. The full isolated Community API suite passed on 2026-12-04 against a fresh loopback-only PostgreSQL cluster and disposable Mailpit process; fixture counts were zero and all test listeners were stopped. This is a focused forum binding regression, not a substitute for the remaining full authorization review.
- The suite then verifies vote removal is scoped to the requesting account: a topic author attempts to remove a different member's helpful vote, receives the route's normal 204 response, and the original voter's read still reports the vote and count. The full isolated suite passed on 2026-12-04 with zero residual fixtures. This guards the non-mutation property for another account's vote, but broader route/role audit remains open.


## Production static-site and API response headers

- On 2026-12-01, read-only inspection confirmed that Nginx serves static pages directly while ASP.NET security middleware covers API responses. Static HTML previously had no security response headers; the live API also did not emit the expected middleware headers. The TLS virtual host now sends one-year HSTS, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, a Permissions Policy disabling camera, microphone, and geolocation, and a restrictive CSP on static routes and all 28 proxied API locations. Source review confirms same-origin scripts/connections, inline styles, data/blob images, and blob workers used by local tools. The sole inline script on `/confirm` is allowed by its exact CSP SHA-256 hash (`sha256-/Olty64N9vBHYXYRmBRwCt2wPDDme38q9PddNr/ZDlM=`); a live-response verifier recomputed the hash from the returned HTML and confirmed CSP permits that exact script. Headless Chrome rendered `/confirm` without a CSP violation. No general `unsafe-inline` script permission is used. Nginx configuration test passed before reload; `/`, `/workspace/`, `/api/health`, `/health`, `/intel/providers`, and `/status/health` returned 200 with all six headers; API health returned ready. No API binary, environment, database, or certificate changes were made.
- Active Nginx site config SHA-256: `038496CCD70C8FDEC8394DB2313FC9D3B1598856DFF3070672411CA744909D84`; API routes snippet: `72C625294D5BCF781184D0633B1BF9B44CB20955237D5911438062366496FA16`; shared headers snippet: `736C17E21DA4B2B8DFDD64AABF3C93E540672AF8FEAFEFC77016C5FECA535AD4`. Root-only rollback copies of all modified configs are retained.
- This closes the production proxy configuration spot-check, not a full TLS cipher review, proxy spoofing penetration test, exhaustive authorization review, or release acceptance.

## Latest isolated verification · 2026-12-03

- The full Release solution rebuild completed with 0 warnings and 0 errors. Desktop smoke checks, ServerChecks, and the five website Node suites (evidence vault, intelligence routing, investigations, localization entry points, and web configuration audit) passed.
- `scripts/Test-CommunityApi.ps1` completed with exit code 0 against a fresh loopback-only PostgreSQL instance on port 55433 and isolated API port 17044. The run covered the enumerated admin/private route matrices, selected ownership and role boundaries, MFA/device trust/session revocation, community/forum/support flows, profile image decoding/privacy, Academy/CTF progression, and bounded DNS/RDAP behavior. The test database was separate from the recovery checkout's running database; the isolated PostgreSQL instance was stopped after the run.
- The API catalog contains 62 unique achievements, including secret and limited-time metadata; the integration suite checks these catalog properties.
- Production API, database, services, and configuration were not used or changed. This evidence does not close the exhaustive authorization review, TPM hardware validation, production MFA-key provisioning/restore, or release acceptance gates.
- Subsequent focused hardening requires fresh password proof for `POST /account/admin/reset` and `/account/admin/delete`, after authenticating the actor and checking `ManageAccounts` but before resolving the target or mutating state. The complete integration suite passed against a separately initialized loopback-only PostgreSQL cluster (port 55433), API port 17045, and local Mailpit: Moderator still received 403; incorrect admin proof received 401; correct proof reached target lookup and returned 404 for a nonexistent target. The fixtures were absent after cleanup. This verifies the new reauthentication boundary for these two actions, not every critical administrative operation.



## 2026-12-04 · Built-in role capability integration matrix

- Extended `scripts/Test-CommunityApi.ps1` to iterate all 19 seeded administrative/account roles, change only its generated fixture account, and compare each `/account/profile` capability flag against the permissions returned by the authenticated role catalog. The test explicitly treats a fixture assigned the `Owner` key as untrusted unless its UUID is the configured Owner identity.
- The complete isolated Community API/PostgreSQL suite passed on loopback API port 17046 and PostgreSQL port 55434. The test script completed successfully; a post-run SQL query confirmed zero generated fixture accounts, Dispatch announcements, or custom test roles. API, PostgreSQL, and SMTP test listeners were stopped. Production was not used.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive --no-restore` reported no vulnerable packages in any of the eight projects for the configured NuGet source. This is a package-advisory snapshot, not a penetration test or exhaustive dependency audit.
- This closes the missing live role-catalog-to-profile projection check. Authorization coverage remains bounded to the enumerated routes and tested roles; exhaustive review, TPM hardware validation, production MFA-key provisioning/restore, visual/DPI review, and final release acceptance remain open.

## 2026-12-04 · Cross-account session-family revocation

- Strengthened `scripts/Test-CommunityApi.ps1` so the cross-account `POST /account/revoke-session` probe immediately verifies the denied action leaves both the actor's own session families and the target account's foreign family intact.
- The complete Community API/PostgreSQL suite passed on a fresh UTF-8 test cluster bound only to `127.0.0.1:55435` and isolated API port `17047`. A post-run SQL check found zero generated fixture accounts, Dispatch announcements, or custom test roles; the API exited and the database cluster was stopped. Production was not used.
- This adds a direct non-mutation assertion for this session-family boundary. It does not complete an exhaustive audit of every API role and object-ownership path; broader authorization review and the other documented release gates remain open.

## 2026-12-05 · MFA key loss and restoration test coverage

- The isolated Community API harness now restarts the test API without `Security__TotpEncryptionKey` after MFA enrollment. It expects enrollment and TOTP login to fail with HTTP 503, verifies no pending MFA record or login session was persisted, restores the exact original test key, restarts again, and checks the existing encrypted TOTP secret can authenticate.
- PowerShell syntax parsing and `git diff --check` passed. The full Community API integration suite completed with exit code 0 on isolated API port 17050 and loopback PostgreSQL port 55436, with Mailpit bound to loopback. Missing-key enrollment and TOTP login returned 503; SQL confirmed no pending enrollment or session was persisted; after restoring the original key, TOTP login succeeded against the encrypted secret after API restart. Post-run SQL found zero generated fixture accounts, Dispatch announcements, or custom roles, and PostgreSQL and Mailpit were stopped. This is local test evidence only; production configuration and data were untouched.

## 2026-12-05 · Administrative route/probe identity guard

- Replaced the count-only administrative route coverage guard with a one-to-one match on HTTP method and route template. Dynamic `long`, `guid`, and unconstrained route segments are matched against test probe paths, and duplicate or extra probes fail the integration check.
- PowerShell parser validation passed; an offline extraction against current server source matched all 42 administrative endpoints to exactly one probe (16 reads and 26 writes). The database-backed suite has not been rerun from this checkout because its isolated PostgreSQL binaries and test credential are absent. This is stronger route-matrix completeness evidence, not proof that every role/IDOR case is secure.

## 2026-12-05 · Support rating authorization and Linux candidate integrity

- The support rating endpoint uses the authenticated session identity, locks the ticket row with its owner constraint, requires `Resolved` or `Closed`, validates 1–5, and returns no ticket data on foreign-owner requests. The full isolated integration suite passed these owner/status/range cases, including no-database fail-closed behavior; it also reran existing admin and account route matrices plus MFA and Device Trust flows. This is support-specific authorization evidence and does not close the broad role/IDOR audit.
- A freshly initialized PostgreSQL 16.16 cluster was bound to `127.0.0.1:55432`; SMTP test configuration remained loopback-only. The downloaded EDB archive matched its published SHA-256. The API/test process exited, generated fixtures were cleaned by the integration harness, and PostgreSQL was stopped. Production data/configuration were not used.
- The Linux x64 server preparation contains 60 API and 70 Website file records with verified sizes and SHA-256 hashes, declares `secretsIncluded=false`, and contains no PDB, credential, token, or key file. This package integrity check does not validate production deployment or replace a penetration test.

## 2026-12-05 · RDAP connection-time SSRF boundary

- The RDAP registry HTTP client now disables proxies, cookies, and redirects, requires HTTPS port 443, resolves hostnames before connecting, filters every candidate to globally routable IP addresses, and opens the socket directly to a vetted address. TLS hostname validation remains tied to the original HTTPS URI. The bootstrap URL parser also rejects non-standard ports.
- ServerChecks covers private, loopback, link-local, documentation, and IPv4-mapped loopback rejection; known public IPv4/IPv6 acceptance; loopback DNS resolution denial; and non-443 denial before resolver invocation.
- Full solution Release build passed with 0 warnings/errors. ServerChecks and Desktop Smoke passed. The full isolated Community API/PostgreSQL suite also passed on API port 17043 and loopback PostgreSQL port 55432, including live IANA-bootstrap RDAP lookup. This is connection-time egress hardening and focused regression evidence, not an exhaustive audit of every outbound HTTP client or all SSRF classes.
- The prepared Linux x64 API/site bundle contains 389 API and 70 Website file records, declares `secretsIncluded=false`, and contains no PDBs. SHA-256: `9FC70B3573897764771A3778DDA6AC51D41E104EEE909EB7ACCEFA69041239A1`. Production API/configuration/database were not changed; the disposable PostgreSQL cluster was stopped after verification.

## 2026-12-05 · Access and refresh token expiration

- The isolated API suite seeds one session with an expired access credential and a still-valid refresh credential, plus a separate fully expired session. It asserts the expired access token receives 401, the active refresh can rotate it and the resulting access token succeeds, and the expired refresh credential receives 401. The temporary sessions are deleted before subsequent session-list assertions.
- The full Community API/PostgreSQL suite passed after adding these cases. The suite uses its loopback-only disposable PostgreSQL cluster and generated account fixtures; production was not used.

## 2026-12-05 · Production MFA readiness recheck

- A read-only check over fingerprint-pinned SSH found the TOTP encryption setting present in the active API process and both MFA tables present in PostgreSQL database `astatradon_accounts`. This supersedes earlier same-day “missing key/table” observations, which preceded provisioning and migration. The secret value and MFA row contents were not read; no production state was changed.
- The DPAPI-encrypted backup file exists on the local A: backup volume; the prior same-profile round-trip is documented in the production release record. Since that backup is bound to the current Windows profile, independent recovery remains unverified. Keep the production MFA recovery gate open until an independent protected recovery path is confirmed.

## 2026-12-05 · Full isolated Community API/PostgreSQL suite

- The full `scripts/Test-CommunityApi.ps1` run passed with exit code 0 on a fresh PostgreSQL 18.6 cluster and Mailpit instance bound only to loopback; the API also listened only on loopback. Coverage included 42 administrative routes, private-route denials, 19 built-in role projections, custom-role permission/hierarchy checks, ownership and IDOR boundaries, MFA/Device Trust/session lifecycle, support/forum/community, profile privacy and media validation, Academy/CTF/rank, rate limits, and bounded public intelligence endpoints.
- Generated-account, Dispatch-fixture, and custom-role counts were zero afterward. API, PostgreSQL, and Mailpit were stopped. Production state was not used or changed. This closes the isolated integration-test availability gap, not the broader manual authorization audit or a penetration test.

## TOTP temporary-buffer minimization · 2026-12-06

- Zeroed transient AES-GCM key, nonce, ciphertext, and tag buffers after serialization; cleared candidate OTP bytes after matching; cleared HMAC key/counter/hash buffers and generated recovery-code bytes after use. Returned ciphertext and plaintext remain caller-owned.
- Expanded `AstatRadon.ServerChecks` to cover RFC 6238, recovery-code format, missing/short/wrong encryption keys, ciphertext round-trip, truncated payload, and modifications to nonce, tag, or ciphertext. `dotnet build tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --no-restore` passed with 0 warnings/errors; running the built checks passed all cases.
- This reduces transient secret material in process memory; managed runtime copies and crash dumps are outside this guarantee. Production MFA-key provisioning and independent restore remain open.

## 2026-12-06 · Delegated News and Academy permissions

- News create/update/delete now checks `PublishNews`; Academy catalog read/save checks `ManageAcademy`. `/account/profile` projects `canManageAcademy` from the server role catalog. Website controls use those server-computed capabilities and `canModerateCommunity`, removing hardcoded Owner/role-name gating for these operations.
- Full isolated Community API/PostgreSQL integration passed the positive and negative ContentManager/AcademyManager cases and capability projection. All 21 Website regression scripts, Release API build, Desktop Smoke, and ServerChecks passed. The updated API/site pair is live; HTTPS checks returned 200 and health returned `ready`.
- Scope is limited to the specified role-capability mismatch. It does not constitute a complete authorization/IDOR audit or production penetration test. TPM runtime, independent MFA key recovery, and paired release acceptance remain open.

## 2026-12-06 · Academy progress lookup remains Owner-only

- The Control Center hides cross-account learning-progress lookup unless `isOwner` is true. Delegated AcademyManager/Instructor users retain course-catalog management but do not see a form that would invoke the Owner-only progress endpoint.
- The full isolated Community API/PostgreSQL suite passed the AcademyManager catalog (200) and progress (403) cases; 22 Website checks passed. The r2 site is live, with the r1 site kept for rollback. No additional backend permission was granted.

## 2026-12-06 · Device Trust hardware availability

- The current Windows host reports `TpmPresent=False` and `TpmReady=False`, so the TPM-backed signing path cannot be exercised on this machine. The existing Desktop Smoke suite passed its DPAPI software-key fallback, protected credential round-trip, signing, revoke, and TPM-key metadata checks. The code path for a real platform TPM remains unverified until run on TPM-equipped Windows hardware.
- `AstatRadon.ServerChecks` also passed its current suite. No device credentials were created on the host, and no production services or data were changed.

## 2026-12-06 · Login email length bound

- `/auth/login` now rejects email values longer than 254 characters before performing an account lookup, matching the bound already enforced by registration, password recovery, and platform support settings. The response remains generic HTTP 401.
- A 255-character login email returned HTTP 401 in the full isolated Community API/PostgreSQL suite. The Release API build completed with zero warnings/errors; no production API or account data was used or changed.
# 2026-12-06 · Website DOM XSS sink review

- Scanned the maintained `sites/astatradon/src/**/*.js` tree (23 files) for `innerHTML`, `outerHTML`, `insertAdjacentHTML`, and `document.write`. Six `innerHTML` assignments exist; each currently uses a fixed string literal. In inspected dynamic views, API/user-provided values are inserted through `textContent`, DOM node properties, or text nodes.
- Added `tests/Website/test-no-dynamic-html-sinks.cjs` to fail when a future `innerHTML` assignment is dynamic or non-literal. It passed, as did all 23 Website regression checks.
- This is a targeted static-source check. It does not prove absence of all XSS across server-rendered HTML, URL sinks, third-party code, or runtime payload combinations; broader security review remains open.

# 2026-12-06 · Forwarded-header proxy trust boundary

- API now explicitly trusts `X-Forwarded-For` and `X-Forwarded-Proto` from a maximum of one IPv4/IPv6 loopback proxy only; known network ranges are cleared. This matches the checked-in Nginx API upstream (`127.0.0.1`). No CORS middleware is registered; browser clients use bearer Authorization headers from session storage, not ambient auth cookies.
- ServerChecks exercises the actual ASP.NET forwarded-header middleware in TestServer: a loopback proxy can supply one client IP/proto, extra spoofed chain entries are ignored, and forwarded headers from an untrusted external peer are ignored. Release build and checks passed with zero warnings/errors.
- Rebuilt Linux x64 preparation bundle `artifacts/AstatRadon-Server-Release-0.5.0-r36-proxy-trust-preparation.zip` · 208,397,497 bytes · SHA-256 `B0CF4157A31C9930AC9A84F92137EEB87FED56AB1738FAF2F33FD50703171647`. All 468 API/site payload entries match their hashes, paired r34 archives match, and `secretsIncluded=false`.
- Full Community API/PostgreSQL integration was not rerun because this checkout has no `.tools/services` local test cluster. Production database was not used.
- Production API/site were not contacted for deployment. This configuration review does not replace a full CSRF/CORS penetration test.

# 2026-12-07 · Nexus account blocking

- Added account-scoped block records with foreign keys, a composite primary key, self-block constraint, and reverse lookup index. All management endpoints require an authenticated account and return 503 when database access is unavailable.
- Channel history and search suppress content when either participant has blocked the other. The target public ASTAT ID is resolved server-side; user input is not interpolated into SQL. Duplicate blocks are idempotent and self-blocking returns 400.
- Added regression checks for authentication, fail-closed behavior, reciprocal filtering, search, and unblock restoration. This focused review does not replace a broader authorization, privacy, or penetration review.
- Published as API build `F4C2D415397D6F212DEAF386A29404F07414CB6BF3A3EB14A2433D3BF10B4CD7`. The additive table exists and is empty; a public unauthenticated GET returned 401. API health returned `ready`; rollback links and a verified pre-migration PostgreSQL dump are retained. The API was not exercised using a production account.

## 2026-12-07 · Nexus blocked-account live events

- Source review found that account blocking filtered message history and search, but the channel event stream still forwarded a blocked message's numeric ID to connected peers. The payload contained no message text, but exposed activity timing and could trigger a client refresh.
- The live stream now revalidates the current session and channel access for each message event, then suppresses that event if either account has blocked the other. The message row remains available for visible edits/deletions to trigger a refresh.
- Full Release solution build succeeded with 0 warnings and 0 errors; `AstatRadon.ServerChecks` and all 25 Website regressions passed. The isolated Community API/PostgreSQL suite completed with exit code 0 on PostgreSQL 18.6 at `127.0.0.1:55436` and API `127.0.0.1:17046`, producing 483 PASS assertions including a live SSE test proving a blocked message ID is withheld. Five public DNS/RDAP provider probes returned HTTP 504 and were recorded as degraded rather than successful lookups. Post-run fixture account/block counts were zero and the test cluster was stopped. Production was not used or changed.
- This does not close the overall authorization review or prove all authenticated live-event paths. The API delta is deployed with a retained rollback target; anonymous access and health checks passed after restart.
## 2026-12-09 · Imported tool download DNS rebinding

- The Desktop imported-tool URL flow previously resolved a host and rejected private/local IPs before `HttpClient` made its own DNS lookup. A DNS-rebinding host could return a public address for the check and a private address for the later connection.
- Downloads now use `SocketsHttpHandler.ConnectCallback` to resolve, validate, and connect directly to the same public IP address. Automatic redirects and system proxies remain disabled; each HTTPS redirect is still validated by the request loop, and normal TLS hostname/certificate verification remains enabled by `HttpClient`.
- The address policy also rejects special-use IPv4, IPv4 documentation, IPv6 documentation, 6to4, and non-global IPv6 ranges while allowing tested public IPv4/IPv6 examples. Added Desktop Smoke coverage for public, private, loopback, link-local, CGNAT, reserved, and documentation ranges. Full Desktop Smoke passed. The shared-output build initially encountered Desktop PID 9516, so an isolated A: checkout was used; the full Release build passed with 0 warnings/errors, all 27 canonical Website and 8 Website-tool regression scripts passed, and ServerChecks passed.
- Refreshed and cross-verified local candidates: Desktop 149,552,717 bytes (SHA-256 `40C0A1EE3BF13E0C32E272695A8FC323CCA6BC6C07B6B6F3485C2376C6F19265`); Website 148,865,759 bytes (SHA-256 `C2EA8CA770575AD5C2EC6E839AC00C2735538DA92268522035D77DFBB49DB4E7`); server prep 158,905,512 bytes (SHA-256 `AE76D8998F7552C8C4E6A745D9B24634640012559968F032109CDFA1FB8B6B58`). Bundle verifier passed with 821 Desktop entries, exact 12-chunk Desktop reconstruction, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- No static Website source change was needed for this Desktop-only fix. The refreshed Website archive includes the current canonical Website files and its matching Desktop download chunks. Production Website/API/catalog/package remain unchanged until release acceptance gates pass.
- Scope is limited to Desktop ZIP URL downloads. This is not a general SSRF penetration test or a complete review of every address range and network stack behavior.

## 2026-12-09 · Control Center capability-gate timing

- The signed-in Control Center shell was visible before the `/account/profile` capability projection completed, briefly exposing navigation entries that should be role-filtered. The API still enforced permissions, so this was a UI information/authorization affordance leak rather than a backend privilege bypass.
- Navigation and page capabilities are now applied before revealing the protected shell. Newsroom, Academy, and Support visibility require strict boolean `true`; failed profile retrieval leaves privileged entries hidden. Server-side checks remain authoritative.
- Added a regression assertion that the app reveal occurs only after the capability fetch and role filtering. All 35 Website and Website-tool checks passed, including canonical API mirror and gzip/Brotli consistency. Production static publish is recorded separately; this does not close the broader signed-in UI review.

## 2026-12-09 · Control Center session expiry and binary downloads

- Control Center API 401s now coalesce refresh attempts, validate the rotated token pair, and clear tokens, login fields, account identity, and protected views after refresh failure or a second 401. The signed-in shell remains hidden if its initial capability request expires the session.
- Follow-up review found the Support attachment download used direct `fetch` and bypassed that policy. It now uses shared `apiResponse()` handling, which supports both JSON and binary responses. Runtime regressions cover expiry cleanup, parallel 401 refresh coalescing, and a binary attachment request that refreshes and retries.
- All 28 Website and 8 Website-tool checks passed. Static root r2 is active with a root-only six-file backup and rollback target to r1. No API/database change occurred; API health remains unstable under critically low VPS memory. This is focused client-session coverage, not an exhaustive authorization or penetration test; signed-in non-admin review remains open.
- A later read-only public check returned HTTP 200 for Website, Control Center, API health/catalog, and the download manifest. The API did not require a manual restart; VPS memory remains low with no swap, so deployment risk and non-admin UI acceptance remain open.
- Added a second-401 regression: even when refresh returns a valid rotated token pair, a protected request that remains unauthorized clears the renewed tokens, prior identity, and admin shell. All 28 Website and 8 Website-tool checks pass.

## Device Trust MFA enrollment re-authentication · 2026-12-09

- Device Trust enrollment now requires password re-authentication and, when MFA is enabled, a fresh TOTP factor or one unused recovery code. TOTP replay is rejected and factor consumption shares the device-creation transaction. MFA values are bounded to 64 characters and the enrollment path uses the stricter authentication rate limit.
- ServerChecks asserts the required ordering and protections; Release build and Desktop Smoke passed. The isolated API/PostgreSQL integration harness is unavailable in this checkout (`.tools/services` is absent), so endpoint-level positive/negative MFA cases remain to be exercised on an isolated fixture database. No production API or account data changed.

## 2026-12-10 · Device Trust enrollment challenge throttling

- `/account/device-trust/challenges/enroll` now uses the stricter authentication rate limit, matching the corresponding enrollment action. This caps short-lived challenge-row creation on that route in addition to the general per-IP limit.
- Release build, `AstatRadon.ServerChecks`, Desktop Smoke, PowerShell syntax parsing, and the full isolated Community API/PostgreSQL suite passed. Runtime integration verified the configured per-IP budget returns HTTP 429; the cloned database had zero residual test accounts, custom roles, or fixture news after cleanup, and test listeners were stopped.
- This closes the missing rate-limit classification for this endpoint only. Broader authorization review and production penetration testing remain separate open items. No production state changed.
## 2026-12-14 · MFA enrollment and recovery login in PostgreSQL CI

- `scripts/Test-ClosedChannelsApi.ps1` now covers MFA through a live isolated PostgreSQL-backed API: password reauthentication, invalid enrollment proof, TOTP enrollment/confirmation, invalid second factor, one-use TOTP step, replay rejection, one-use recovery code, replay rejection, and remaining recovery-code count.
- GitHub Actions Quality run #458 passed the PostgreSQL integration job and the full Windows Release/security/desktop/site regression job. The test-only encryption key is a valid Base64 encoding of exactly 32 bytes; no production key was used or inspected.
- This adds a repeatable CI gate for the listed MFA flows. It does not verify backup/restore of the production encryption key, all MFA disable/recovery branches, or exhaustive cross-component security requirements.

## 2026-12-14 · Intelligence Map storage integrity

Found that oversized imported maps could be saved beyond the app's load-time bounds. After reload, the app displayed an empty fallback, and a subsequent edit could overwrite the visible map. Added 500-entity, 1,500-link, and 1 MB serialized limits at the shared storage boundary. Failed/invalid loads preserve the raw stored value and block ordinary writes; confirmed restore/clear can recover. UI writes now construct candidates and commit them only after the browser storage write succeeds. Regression suite covers count/byte overflow, corrupted stored state, explicit recovery, and quota failure with prior-data preservation.

## 2026-12-14 · Intelligence Map storage integrity publication

- The static Website change is live with a fresh cache key; the served HTML, storage module, and map UI script match the tested hashes. A root-only backup and rollback target were verified, and the complete public route, security-header, health, and release-parity preflight passed.
- This verifies the deployed static recovery safeguard and existing browser-storage regressions. It is not a production penetration test, does not verify every browser storage implementation, and does not close the wider 0.5.0 security or release review.

## 2026-12-14 · Bounded Desktop crash diagnostics

- Crash logs previously appended indefinitely. They now rotate at 128,000 bytes under a process-wide lock, retaining at most two bounded segments. Exception messages and formatted user input remain excluded.
- Desktop Smoke verifies the rotation and retention bounds. This limits local diagnostic-file growth; it is not a broader review of all local data stores or crash-dump behavior.
## Desktop diagnostic log byte bounds · 2026-12-14

- Unified startup breadcrumbs, Gateway failures, and general warning/error events on a bounded rotating writer shared from Core. Gateway and crash segments are at most 128,000 bytes; each event-log segment is at most 1,000,000 bytes; categories are truncated to 160 characters; rendered state and exception messages remain excluded.
- Desktop Smoke passed rotation, byte-ceiling, category-truncation, and sensitive-content checks. This closes the reviewed local log-growth paths, not all possible disk use by the application.
## Shared bounded diagnostic writers · CI verification · 2026-12-14

- All persistent application diagnostic append paths now use the shared byte-bounded writer. Source search found no remaining append path outside that helper. GitHub Quality run #503 passed the Windows Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL authorization integration.
- This closes the reviewed diagnostic log-growth paths; it is not a claim that all application storage or total disk use is bounded.
## Workspace browser preference storage · 2026-12-14

- Favorites and recent-tool history now use a bounded parser/writer. Invalid and oversized values are left unchanged; storage access and quota exceptions fail without breaking Workspace page initialization. Favorite list count, recent history, labels, and serialized bytes are capped.
- Targeted Website regressions pass locally and verify the API-served mirror. This protects only these two preference keys; other browser storage features have their own bounds and are reviewed separately.
- GitHub Quality run #505 passed Windows Release/regression and PostgreSQL authorization integration. Static Workspace assets were deployed after backup and preflight; live hashes, all 17 routes, and ready health endpoints were verified. API restart count stayed 0. Deployment evidence is in `docs/SITE_DEPLOYMENT.md`.
