# AstatRadon 0.5.0 Platform Overhaul

Work branch: `codex/astatradon-0.5.0-overhaul`  
Baseline: parent repository `b84893e`; nested website repository preserved as found.

This is a tracked implementation checkpoint, not a release declaration. The supplied specification spans the native app, website, shared API/database, security, and packaging. Do not label a candidate 0.5.0 or publish it while required features or release gates remain open.

## Audit snapshot

- Desktop is a .NET 10 / WinUI 3 client with shared Core, Application, Infrastructure, SQLite, API client, DPAPI session vault, and server-backed account/community modules.
- The shared ASP.NET Core API uses PostgreSQL; the website has its own nested Git repository and includes the public site, workspace, and control center.
- The tree already contains substantial features, including Nexus, Forum, Dispatch, Identity, Academy/CTF, Support, moderation, releases, status, and audit logs. Their existence does not establish that every path is complete or production-ready.
- At the baseline, Desktop restored a saved refresh token automatically and both auth view models defaulted session persistence on. Startup restoration is disabled by default. Opt-in trusted startup now uses the signed device API and DPAPI vault; key custody uses software P-256 plus DPAPI, while TPM-backed key storage is not implemented.
- Parent repository starts at `b84893e`. The nested `sites/astatradon` repository had pre-existing modified `src`/`dist` release files and untracked build output. Those changes are preserved and excluded from this task's changes.
- Current source and website release labels are not yet aligned to 0.5.0. Existing production and local user data are out of scope for destructive changes.

## Completed

- [x] Created a dedicated Git work branch without staging or resetting the pre-existing nested website work.
- [x] Disabled automatic Desktop session restoration from legacy saved sessions. Each launch requires fresh email/password unless the user separately opted into cryptographic Device Trust.
- [x] Changed Desktop and Application auth defaults to avoid persisting a session unless an explicit future trust flow enables it.
- [x] Removed the Windows launcher Gateway's unconditional DPAPI session save and startup refresh; it now deletes its legacy session file and always presents sign-in. Added a launcher regression guard to the smoke suite.
- [x] Added a one-use Launcher-to-Desktop auth handoff protected by current-user DPAPI, atomically claimed by one Desktop process, consumed before validation, and rejected after two minutes. It is not loaded from the persistent session vault and legacy handoffs are cleared at the next launcher start.
- [x] Added a shared WinUI palette token set and upgraded the common card component with consistent surface, border, spacing, and rounded corners; Gateway explains the current sign-in and Device Trust policy.
- [x] Grouped the Desktop sidebar into the requested workspace, community, development, account, system, and admin sections, with Russian display labels while preserving internal route IDs.
- [x] Made the Desktop navigation rail scroll for long menus and added a saved compact mode. Compact buttons retain Russian accessible names and tooltips; moderation permission visibility remains applied to the same rail.
- [x] Added a Desktop common search dialog that combines authorized Forum topics, Nexus messages, Dispatch posts, the bundled Academy course catalog, and local investigation notes; each result identifies its source and opens the relevant section. Nexus results retain the server-authorized channel in the response and reopen that channel's search.
- [x] Added Desktop Gateway password visibility and a registration-time local complexity indicator; the UI explains that the heuristic is advisory only.
- [x] Implemented shared API session listing, single-session revocation, and all-session revocation. Existing sessions receive additive family/device metadata; the install ID is stored as a hash, and IP is visible only through the authenticated account session list.
- [x] Extended isolated API integration coverage for cross-account denial, session metadata, single/all revocation, refresh rotation, and replay rejection.
- [x] Implemented account TOTP enrollment and sign-in with server-side AES-GCM secret protection, one-time recovery codes, TOTP/recovery replay prevention, password re-authentication to disable MFA, session revocation, Gateway code entry, and a Community security settings screen. The deployment key requirement is documented.
- [x] Added additive hashed refresh-token history and family revocation when a rotated refresh token is reused; old token hashes are pruned after 90 days. Existing sessions can rotate once after upgrade and are tracked from their next rotation.
- [x] Repaired a pre-existing malformed API error string in the Community workspace JavaScript that prevented the browser from parsing the entire script; `node --check` now passes.
- [x] Expanded the server-backed achievement catalog to 62 unique definitions with condition, category, rarity, icon key, eligibility progress, hidden-condition privacy, and seasonal/limited availability metadata. Progression grants eligible badges idempotently from account, course, CTF, forum-helpfulness, XP, and profile evidence; Desktop renders grouped progress by category.
- [x] Added additive PostgreSQL tables and endpoints for short-lived P-256 enrollment/login challenges, password re-authentication, server-hashed rotating trust tokens, refresh-token session issuance, token replay-triggered device/session revocation, ordinary and strict-IP modes, installation-ID hash and pseudonymized SID checks, MFA TOTP/recovery proof, device inventory, and password-confirmed individual/all-device revocation. DPAPI CurrentUser protects the private key/token on Windows; raw SID and private key never reach the server.
- [x] Added the Desktop Device Trust controls, explicit enrollment and opt-in startup, device inventory/revocation, and an ordinary/strict-IP choice. Legacy stored sessions remain ignored and the general session vault is not used for trust credentials.
- [x] Build the solution and run the existing smoke suite for this auth change.

## Remaining work and release gates

- [ ] Audit the full Desktop, website, API, PostgreSQL migration, session, permission, update, and tool flows against the attached sections.
- [ ] Complete Device Trust by adding Windows Credential Locker or TPM-backed non-exportable key support and runtime UI testing. Trusted startup now prompts for fresh TOTP or a one-time recovery code; the code is passed only to the signed login request and is not persisted. Software P-256 key material is DPAPI-protected at rest.
- [x] Record successful password/TOTP and trusted-device sign-ins transactionally with session creation; expose account-scoped history/read endpoints; show unread login notifications in Desktop and allow review/acknowledgement from the header and Settings. Server retention removes events older than 180 days.
- [x] Populate the Desktop Workspace overview with live rank/XP, recent achievements, news, forum topics, local investigation count, and navigation shortcuts; unavailable sources show explicit empty/error states.
- [x] Expose local SQLite backup export and validated import in Settings. Import merges in one transaction, keeps existing notes/settings on conflicts, and never deletes current user data; the legacy restore entry point now uses the same merge behavior.
- [x] Runtime-inspect the Desktop Gateway and guest Arsenal at the current Windows display scale. Gateway presents the sign-in requirement and Device Trust policy in Russian; guest mode opens only local tools; Arsenal category choices and installed tool labels are Russian and explicitly identify external/API-only sources. Sidebar context and account labels were also localized.
- [x] Add server-computed account capabilities to the shared profile response. Desktop uses those capability fields to show moderation and role controls and fails closed when older servers omit them; API handlers remain authoritative. Isolated integration verifies Member, Moderator, and Admin capability boundaries.
- [x] Add Desktop administrative overview, user search, role assignment, moderation entry, audit history, and platform settings navigation. Overview, user, role, and audit screens call existing authorized backend endpoints; navigation visibility follows each matching server capability, and role changes remain validated by the server.
- [x] Open a compact public profile card when selecting a user's name. It uses the existing profile endpoint and shows only server-returned public fields, including role color and up to three earned badges, with a direct action to open the full profile.
- [x] Let profile owners select up to three earned badges for compact cards. The selection is additive in PostgreSQL and API JSON, old clients preserve it when omitted, public responses intersect the selection with actually earned badges, and owners can manage their selection while public achievement visibility is off.
- [ ] Confirm production secret-manager provisioning/backup for `Security__TotpEncryptionKey` before enabling MFA for production accounts; the tested isolated API key is ephemeral.
- [ ] Reconcile remaining P0 security issues and API authorization before visual feature expansion; retain user data and existing public contracts.
- [ ] Implement and verify remaining UI/navigation, Academy/CTF, profile, rank/achievement, community, support, settings, and localization requirements. Runtime inspection confirms the main shell, Gateway, guest state, and Arsenal labels; it does not establish complete translation or usability coverage across all screens.
- [ ] Run requested smoke/integration checks on isolated data only; inspect build warnings and fix regressions.
- [ ] Prepare versioned website, API, and Desktop candidates, hashes, changelog, upgrade/rollback notes, and install path only after acceptance criteria pass.
- [ ] Production publishing and irreversible server/database actions remain separately gated.

## Current verification

- `dotnet build AstatRadon.sln -c Release --no-restore -v:q`: latest build succeeded, 0 errors and 530 warnings across the existing solution. This is not a clean-warning build.
- `dotnet build src/AstatRadon.Desktop/AstatRadon.Desktop.csproj -c Release --no-restore -v:q`: latest build succeeded with 0 errors and 265 existing warnings.
- `dotnet run --project tests/AstatRadon.Smoke -c Release --no-restore`: latest run passed 24 checks, including selectable earned profile badges, compact public profile cards, authorized admin overview/users/roles/audit screens, server-computed capability gating, explicit Device Trust opt-in, DPAPI vault, one-use launcher handoff, compact navigation, common search, live workspace sources, notification/history guards, and local backup merge preservation.
- `dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release --no-restore`: succeeded with 0 warnings and 0 errors.
- `pwsh -NoProfile -File scripts/Test-CommunityApi.ps1`: latest isolated PostgreSQL/API suite passed, including server-computed Member/Moderator/Admin capability boundaries, MFA setup/login, refresh rotation/replay, Device Trust lifecycle, authorization, forum/support, Academy/CTF, RIPEstat/RDAP, and Nexus search returning channel metadata for both channel-scoped and all-accessible-channel queries. It uses a generated ephemeral encryption key and cleans temporary fixture accounts/sessions.
- Latest isolated API suite passes the complete trust lifecycle: forged signature rejection; changed SID pseudonym/installation rejection; missing-factor response is explicitly `totp_required` and leaves the challenge available; signed login with one-time TOTP recovery proof and trust-token rotation; replay detection revokes the device and its session; strict-IP mismatch rejection; password required for single/all-device revocation. All API checks including RIPEstat/RDAP passed on retry after one transient RIPEstat 504. The test fixture's isolated rate limit is 300/minute; production limits were not changed.
- Login-history API integration additionally verifies password/TOTP metadata, trusted-device metadata, unread count, read persistence, and account scoping for both retrieval and acknowledgement. The full suite encountered a transient external RIPEstat 503 once and passed on retry.
- Desktop startup now prompts for TOTP or a one-time recovery code when the signed device login returns `totp_required`. The code is passed only to that login call; cancel or invalid code leaves the trusted credential in place and does not create a signed-in session. The UI itself has been compile- and source-guard-checked; runtime dialog interaction remains pending.
- The isolated PostgreSQL/API suite also verified at least 60 unique achievement entries, required metadata, hidden-condition redaction, progress for every catalog entry, actual XP/course/CTF milestone awards, and seasonal/limited availability metadata.
- Refresh-token replay test now verifies that reuse invalidates the affected session family while preserving other account sessions.
- Native visual review: Gateway and guest Arsenal were inspected at the active Windows display scale. The gateway displays Russian labels for sign-in, device trust, API endpoint, email, and local guest tools; Arsenal category/tool choices are Russian. This is a focused UI pass, not the requested multi-resolution/DPI or all-pages verification.
- `pwsh -NoProfile -File scripts/Test-CommunityApi.ps1`: latest isolated PostgreSQL/API suite passed with featured badge selection, stale-client preservation, public earned-only filtering, owner editing while privacy is off, and existing privacy assertions.
- Latest smoke run after featured profile badge selection: all 24 checks passed.
- Login history integration coverage verifies trusted-device metadata, unread count, read persistence, and cross-account access denial. Desktop compiles with 0 errors (latest measured rebuild: 547 warnings); full isolated Community API integration passes with the history checks. Runtime UI interaction remains pending.
- Workspace now requests real progression, news, and forum data and reports local notes without synchronizing them. Local backup integration smoke checks confirm unique notes merge, same-ID local records survive, and existing settings win over copied values. The prior overwrite-style restore method now delegates to non-destructive import. Runtime visual checks remain pending.
- Server additions include `/account/sessions`, MFA/session routes, `/account/device-trust` and `/auth/device` routes, plus additive session/MFA/device-trust schema/indexes. Migrations/tests used isolated local PostgreSQL only. No production state changed.
- Trusted sign-in routes are `/auth/device/challenge` and `/auth/device/login`; enrollment uses `/account/device-trust/challenges/enroll` and `/account/device-trust/enroll`. Server stores hashes of rotating trust tokens, installation IDs, and SID pseudonyms. Strict-IP mode uses the server-observed IP; proxy behavior still depends on correctly configured trusted forwarded-header proxies.
- Server auth inspection confirmed refresh rotation updates the stored access/refresh digests and expiry in one SQL update, while auth and account actions use parameterized SQL. This narrow source review is not a complete security audit.

