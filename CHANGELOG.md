## 0.5.0 — Audit log immutability regression guard

- ServerChecks now rejects ordinary API code that updates, deletes or truncates administrative audit events.
## 0.5.0 — Refreshed Website regression checks

- Brought the Website regression fixtures in line with the current reauthentication UI, asset cache key and page inventory; made the safe-text rendering assertion tolerate formatting whitespace.
- All 10 Website test scripts passed; all 31 Website JavaScript files passed syntax checks. Desktop Smoke passed.
## 0.5.0 — Transaction-locked support administration

- Support ticket updates now authorize the staff member and validate the assignee from transaction-locked role/account rows.
- Ticket changes, audit records and notifications commit together; added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked achievement grants

- Manual achievement grants now recheck the configured Owner and lock the confirmed target account inside the award/audit transaction.
- Duplicate awards return a conflict response; added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked official news

- Official news create/edit/delete now check `PublishNews` from the current locked role snapshot inside the mutation transaction.
- Password/MFA reauthentication and audit writes remain in that transaction; added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked Academy catalog

- Academy catalog updates now check `ManageAcademy` from locked current role data inside the catalog/audit transaction.
- Added a ServerChecks regression guard against authorization outside the transaction. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked release administration

- Release publish/edit/withdraw now verify the configured Owner from the locked account row inside the mutation transaction.
- Release catalog changes and audit records commit together; version-conflict handling remains intact. Added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked Roadmap administration

- Roadmap create/edit/delete now recheck the configured Owner from the locked account row inside the mutation transaction.
- Roadmap changes and audit records commit together; added ServerChecks regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked public status incidents

- Incident creation and resolution now recheck the configured Owner from the locked account row inside the mutation transaction.
- Public status changes and their audit records commit together; added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked community channel administration

- Channel membership grants/removals and posting-policy changes now check `ManageCommunitySettings` from locked current role data inside their database transaction.
- Channel changes and audit records commit together; channel/target rows are locked for coordinated updates.
- Added ServerChecks regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked private admin notes

- Private user-note creation now authorizes `ManageAccounts` from the current locked role snapshot within the same transaction as the target check, note and audit record.
- Added a ServerChecks regression guard against out-of-transaction permission reads. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked community moderation

- Forum and community report resolution now lock the current actor and authorize from role data read inside the mutation/audit transaction.
- Forum topic moderation locks the author and topic, blocks self/Owner actions, and enforces moderator/admin hierarchy from the locked role snapshot.
- Added regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; no live PostgreSQL concurrency test was performed.
# AstatRadon 0.5.0 — Platform Overhaul

## 0.5.0 — Transaction-locked professional-status permissions

- Custom status catalog create/edit/delete and user status assignment now authenticate and authorize against the actor's current role while role permissions are locked in the same transaction as the mutation/audit.
- User status assignment locks the target account before locking role rows, keeping the actor/target/role lock order consistent with account-role administration.
- Added ServerChecks coverage for all four mutation routes.
- ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. No live PostgreSQL concurrency test was performed.

## 0.5.0 — Transaction-locked moderation authorization

- Moderation actions now lock the current role catalog entries for the actor, target and Member role, then authorize permissions and hierarchy from that single transaction snapshot.
- Missing target/Member role definitions fail closed; an account with an Owner role label receives Owner authority only when its ID matches the configured Owner identity.
- Added ServerChecks coverage against out-of-transaction permission and priority lookups for moderation actions.
- ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. No live PostgreSQL concurrency test was performed.

## 0.5.0 — Release publisher signature verification

- Added optional RSA-PSS/SHA-256 verification for release manifests. The signed payload is deterministic and covers version, channel, archive name, size, SHA-256, and ordered package parts.
- When a trusted publisher public key is configured, missing or invalid signatures reject the package before it is moved into the download folder. A signed manifest is rejected if the client has no trusted key configured.
- No publisher key is configured in this build and automatic installation remains disabled. Existing HTTPS/SHA-256 manual downloads remain available only for unsigned manifests until the trust key is provisioned.
- Added smoke coverage for valid signatures, modified signatures, missing signatures, absent trust configuration, public-key-only PEM configuration, and rejected-file cleanup.
- Website 61/61, ServerChecks, Desktop Smoke, API and Desktop Release win-x64 builds passed; build warnings/errors: 0. No live PostgreSQL integration test or production deployment.

## 0.5.0 — Step-up authentication for role administration

- Custom role creation, editing and deletion, plus user role assignment, now require the current password and fresh MFA proof when MFA is enabled. Verification shares the mutation transaction; role deletion uses a POST action route so credentials never appear in URLs.
- Permanent block/unblock actions and revoking a user’s sessions also require the same step-up verification; routine warnings and temporary sanctions retain their existing audited flow.
- Administrative password resets and account anonymization now require password and MFA proof, with account-management rights and target-role hierarchy checked inside the same transaction.
- Moderation appeal decisions now recheck the locked administrator role inside the transaction and require fresh password/MFA proof. The target role hierarchy is read from the same transactional snapshot.
- Website Control Center and native Desktop collect this proof. Website and API-served assets use refreshed cache keys and verified compressed variants. Website suite 61/61, ServerChecks, Desktop Smoke, API x64 Release, and Desktop x64 Release passed; both builds had 0 warnings and 0 errors. No live PostgreSQL integration test or database migration was performed.

## 0.5.0 — Step-up authentication for official administration

- Official platform settings and official news create/edit/delete now require the administrator's current password. If MFA is enabled, the operation also requires a fresh TOTP code or unused recovery code.
- Password and MFA proof are checked in the same database transaction as each critical change. TOTP steps and recovery codes are single-use; credential values are not written to the audit log.
- Website Control Center and native Desktop prompt for the required proof. Website and API-served dialog assets are kept in sync by the server build.

## 0.5.0 — Owner-only critical permissions

- Restricted official news publishing and critical platform controls to the verified Owner account. Other role definitions no longer expose these permissions, including stale grants.
- Removed the duplicate hardcoded server permission matrix; authorization now reads the shared database role catalog.
- Role assignment now rechecks management rights against the role rows locked by the assignment transaction, so a concurrent permission revocation cannot leave a stale authorization.
- Creating, editing and deleting custom roles now recheck the current administrator and locked role permissions in one transaction; deletion also enforces role hierarchy.

## 0.5.0 — Moderation appeals

- Added a password- and MFA-verified appeals portal for restricted users. It returns current sanction details and appeal decisions without issuing a general account session; requests are rate limited and credentials are cleared client-side.
- Added a server-authorized appeal queue and review flow to Website Control Center and native Desktop. Decisions are hierarchy-checked, audited, and an accepted appeal clears only the still-current sanction it references.
- Added structured storage for appeals and links from the public site and Desktop sign-in.

## 0.5.0 — Audit event details

- The Website Audit Center now opens an accessible details dialog for each event, including source category, actor, target, reason, before/after values and the successful server-recorded result. The existing permission gate, `no-store` responses, search, filters, pagination, and CSV/JSON export remain in place.
- Website and API-served Control Center assets are synchronized with verified gzip/Brotli copies and fresh cache keys. Focused checks and the complete 59-check Website suite pass.

## 0.5.0 — Audited custom professional status catalog

- Added backend-authorized create, edit, delete and history operations for `custom_` professional statuses. Built-in statuses cannot be changed; assigned statuses cannot be deleted. Catalog changes are recorded with before/after snapshots and appear in the central Audit Center.
- Website and native Desktop now manage the shared catalog, review status history and retain the existing audited assignment flow. Custom status labels remain separate from administrative permissions.
- All 59 Website checks, ServerChecks and Desktop Smoke passed. Server and x64 Desktop Release builds completed with zero warnings/errors. The Windows x64 package has 821 entries, no PDB files, size 149,611,696 bytes, SHA-256 `096B63F9C6D274BC3FF75CEBF3C6C8B4DD13A19D5745591729C23B2D8456BEA`.
- Source and API-served Control Center assets are synchronized. Public site release remains gated by the unapproved legal documents.

## 0.5.0 — Expanded professional status catalog

- Added the requested OSINT, penetration testing, forensics, malware analysis, reverse engineering, network engineering, Red/Blue/Purple Team, bug bounty, instructor, and verified expert statuses to the shared catalog used by Website and Desktop. They remain professional labels and do not grant administrative permissions.
- Startup catalog synchronization updates built-in entries only and preserves custom status rows.
- Added catalog regression coverage; existing assignment and status history continue to use the dedicated `ManageProfessionalStatuses` permission.

## 0.5.0 — Searchable Audit Center

- The Website and native Desktop Audit Centers now search and filter server audit events with bounded server-side pagination. Role changes include their previous and new role values; private audit responses stay `no-store` and require `ViewAuditLogs`.
- Website exports the current authorized results page as CSV or JSON. CSV quoting and spreadsheet-formula prefixes are sanitized to prevent formulas from running when opened in spreadsheet software.
- Added Website, ServerChecks, and Desktop Smoke coverage. All 58 Website checks passed, ServerChecks and Desktop Smoke passed, and Release x64 built with zero warnings/errors.

## 0.5.0 — Permission-scoped user detail cards

- Desktop and Website admin directories now open a full account card with account identifiers, administrative and professional status, moderated state, authorized session summary, role/status/moderation history, and MFA state for account managers.
- Added private administrator notes visible only to `ManageAccounts`; notes are append-only and their creation is recorded in admin audit without copying the note text into the audit reason. Session credentials and IP addresses are never returned by the detail endpoint.
- Role changes now preserve old and new role keys through an additive PostgreSQL migration. Added Website, Smoke and ServerChecks regression coverage.

## 0.5.0 — Searchable admin user directory

- The admin user list now supports account-state and role filters, server-side sorting, bounded 50-row pagination and total/page metadata. Requests use the existing permission-checked API; private responses remain `no-store`.
- Website and API-served Control Center assets are synchronized with refreshed cache keys and validated gzip/Brotli variants. Added regression checks for the controls and pagination metadata.


## 0.5.0 — Permission-scoped Command Center

- Expanded the administrative dashboard with live open-report, support, moderation, warning, service-health and recent-audit summaries. Each private metric is returned only when the account has its matching server permission; dashboard responses are marked `no-store`.
- Desktop dashboard access now follows the server's `ManageUsers` gate, displays queue totals only to permitted moderators/support managers, and renders service and audit details only from their authorized sources.
- Added regression checks for server permissions, Desktop capability gating, Website/API asset parity and truthful service status rendering.

## 0.5.0 — Server-driven administration roles

- Desktop user moderation and Website Control Center now use the server role catalog and live role priorities instead of stale built-in role lists. Assignment options follow server assignability, and moderation controls follow explicit server capability flags.
- Added an authenticated, no-store role hierarchy endpoint for authorized account managers and moderators. Profile capabilities now expose `CanManageAccounts`; backend authorization remains authoritative for every change.
- Added Desktop, Website and ServerChecks regression coverage.

## 0.5.0 — Achievement icon rendering

- Desktop achievement progress and public web profiles now render the icon assigned by the verified server catalog instead of replacing it with a generic outline or initials.
- ServerChecks verifies that each catalog icon has a renderer in both clients and that both surfaces actually consume the icon value.

## 0.5.0 — Historical seasonal achievement claims

- Winter Learner and Launch Cohort eligibility now uses the verified completion/account history only. Eligible users can claim after the limited window closes, without extending the qualifying event period.
- Added a ServerChecks regression guard for post-window claimability. Full ServerChecks passed with 64 catalog entries and Russian title coverage.


## 0.5.0 — Forum interactions and private-state caching

- Added per-account forum bookmarks, saved-topic filtering, unique-account topic view totals, and validated emoji reactions across Desktop, Website, and the shared API.
- Explicitly mark personalized topic and post lists `no-store`; PostgreSQL integration checks verify the response policy and existing account-specific behavior.

## 0.5.0 — Trusted-device strict IP checks

- Centralized strict trusted-device IP comparison and added regression coverage for challenge issuance and login. IPv4-mapped IPv6 addresses normalize to IPv4, while invalid or missing addresses fail closed. The full ServerChecks suite passed.

## 0.5.0 — Arsenal cancellation reaches Windows Security audit

- The Windows Defender and Firewall read-only audit now receives the Arsenal run cancellation token. Cancelling the tool terminates its PowerShell child process, verifies exit within two seconds, and clears cancelled output; if the child does not exit, the UI reports that failure. The independent 10-second timeout remains.

## 0.5.0 — Russian Settings labels

- Localized the URLhaus and ThreatFox API key field names in Settings so Russian users see the same language in the form and its screen-reader labels.

## 0.5.0 — CTF подсказка без раскрытия ответа

- Подсказка к упражнению по классификации попыток входа направляет ученика сравнить отпечатки и аккаунты, не подсказывая готовую классификацию. Каталог Desktop и Website остаётся синхронным.
- Добавлена проверка, запрещающая возвращать ответ в тексте подсказки; все 54 Website/Control Center регрессионные проверки, ServerChecks, Desktop Smoke и Release-сборка прошли.
- Исправленный каталог опубликован на основном сайте отдельным статическим обновлением с резервной копией и проверенным откатом; API и база данных не менялись.

## 0.5.0 — Dedicated account security page

- Added a standalone, sign-in-gated Security page in the account navigation. It brings login history, trusted-device management, active sessions, and security-notification controls together; actions keep the user on the Security page.

## 0.5.0 — Dedicated user leaderboard navigation

- Added a standalone, sign-in-gated Desktop page for user rankings. Period, current-season, and direction filters, personal rank progress, and XP history remain available; the achievements page now focuses on achievement progress.
- Desktop Release build completed with zero warnings and errors; the Desktop Smoke suite passed.

## 0.5.0 — Direct message authorship

- Corrected the `own` marker in private-message history so each participant sees authorship relative to their own account.

## 0.5.0 — Verified support attachments

- Desktop now limits support attachment downloads to 128 KiB and checks the response SHA-256 before saving. Oversized, empty, or altered attachments are rejected; temporary content buffers are cleared after use.

## 0.5.0 — Bounded protected local files

- Device Trust credentials, remembered sessions, and one-use login handoffs are now read with a strict 1 MiB ceiling before decryption. Oversized or invalid stored credentials are discarded; handoffs remain one-use and are removed after a failed read.
- Installation identifiers are read with a 64-byte ceiling and regenerated if the local file is oversized or invalid.
- Windows Desktop Smoke passed, including oversized Device Trust/session file regressions. Website code was not affected.

## 0.5.0 — Bounded local file analysis

- Desktop file hashing and signature inspection stream SHA-256 without loading whole files into memory; signature checks read only the file prefix. EXIF rejects files over 20 MiB before allocation, and selected-file/log reads enforce their limits throughout streaming to handle files that change after selection. Log summaries avoid allocating arrays of lines or all regex matches.
- Workspace forensic tools validate file count and total/per-file size before reading; selected files remain local.
- Release verification now rejects Linux API bundles that omit the self-contained .NET runtime.

## 0.5.0 — Closed Nexus channels

- Added additive PostgreSQL state for closed channels and explicit member grants. Server authorization now checks membership for channel discovery, history, live events, message mutations, and search; revoking membership takes effect on the next request/event check.
- Added permission-checked, audited Control Center controls for closing channels and adding or removing members by ASTAT ID. Administrative channel and member lists use `no-store` responses. Desktop and Workspace label closed channels.
- Message sends and edits, deletes, pins, reactions, and reports recheck channel access under a channel-row lock. Membership revocation takes the same lock so it cannot race those operations.
- Existing channels remain open after migration.
## 0.5.0 — Russian investigation labels

- Local investigation record prefixes, types, statuses, and priorities now use Russian display labels in the Desktop list, relationship graph, overview, search results, delete confirmations, and exported text reports. Existing SQLite keys and titles remain unchanged.

## 0.5.0 — Safer RDAP IPv6 routing

- Block the deprecated `2001:10::/28` ORCHIDv1 IPv6 range as an outbound RDAP destination. Server checks cover addresses at both ends of the prefix.

## 0.5.0 — Accessible Website Arsenal search

- The Workspace Arsenal search field has a descriptive Russian accessible name for screen readers.
## 0.5.0 — Arsenal accessibility and responsive shell

- Arsenal category, tool, and view filters expose descriptive Russian screen-reader names. Responsive context layout updates when the window is resized. Desktop Smoke verifies the accessibility names and resize handler.
## 0.5.0 — Server-verified featured achievements

- The profile API now allows users to feature only achievements already earned by their own account. Unknown, null, and unearned achievement codes are rejected without overwriting existing profile selections.

## 0.5.0 — Trusted-device recovery

- If a trusted-device login succeeds on the server but the rotated local credential cannot be saved, clear local trust material and the in-memory session, then best-effort revoke the newly issued refresh token.
- Add a Windows integration regression that forces credential-storage failure after server token rotation and verifies session cleanup and the logout request.

AstatRadon 0.5.0 Beta brings the desktop application and website together around one account and shared platform services.

- Sign in with an AstatRadon account, confirm an email address, recover access, and use optional two-factor authentication.
- Work across the shared community, official announcements, public identity profiles, learning courses, achievements, and support.
- Use Arsenal tools for local analysis and supported public lookups, with source and data-sharing information shown where relevant.
- Keep investigations and sensitive evidence on the device; manage profile and community information through the shared account.
- Use account-scoped moderation and administration controls, with server-side permissions and audit records for privileged actions.
- Navigate the Windows application with Russian labels, keyboard access, scalable layouts, and reduced-motion settings.
- Keep all Russian Arsenal category labels readable across compact and maximized windows.

A current portable Windows x64 package and its verified SHA-256 are listed on the AstatRadon download page. Unsigned packages require manual installation.
- Choose Stable, Beta, or Alpha updates in Desktop Settings. Release history uses the selected channel, and channel names are shown in Russian.

## 0.5.0 — Public status load reduction

- Cache the public health snapshot for 30 seconds so repeated status-page visits share database and external-service checks and do not write duplicate history samples on every request.
- Keep the check timestamp tied to the cached snapshot so the status page shows when those checks actually ran.
- Add an isolated server check proving repeat requests reuse the same snapshot and upstream calls.

## 0.5.0 — Desktop release downloads

- Match the selected update channel to the public package before enabling a download. Verify channel, version, size, and SHA-256 across the API catalog and Website manifest.

## 0.5.0 — Account security

- Strengthened rate limits for multi-factor authentication setup and management to reduce repeated verification attempts.
## 0.5.0 — Device Trust challenge throttling

- Apply the stricter authentication rate limit to trusted-device enrollment challenge creation as well as device enrollment, reducing unauthenticated challenge probing and temporary challenge-record churn.
- Add source-level and isolated PostgreSQL/API regressions for the rate-limit configuration and HTTP 429 behavior.

## 0.5.0 — Community search bounds

- Limit Forum and Nexus search terms to the API-supported maximum of 100 characters across Desktop and Website; Workspace also keeps the two-character minimum.
- Reject overlong Website queries before sending a request and refresh the Forum/Workspace script cache keys so clients load the updated validation.
