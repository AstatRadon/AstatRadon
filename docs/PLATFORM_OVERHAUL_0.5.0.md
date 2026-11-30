# AstatRadon 0.5.0 Platform Overhaul

Work branch: `codex/astatradon-0.5.0-overhaul`  
Baseline: parent repository `b84893e`; nested website repository preserved as found.

This is a tracked implementation checkpoint, not a release declaration. The supplied specification spans the native app, website, shared API/database, security, and packaging. Do not label a candidate 0.5.0 or publish it while required features or release gates remain open.

## Audit snapshot

- Desktop is a .NET 10 / WinUI 3 client with shared Core, Application, Infrastructure, SQLite, API client, DPAPI session vault, and server-backed account/community modules.
- The shared ASP.NET Core API uses PostgreSQL; the website has its own nested Git repository and includes the public site, workspace, and control center.
- The tree already contains substantial features, including Nexus, Forum, Dispatch, Identity, Academy/CTF, Support, moderation, releases, status, and audit logs. Their existence does not establish that every path is complete or production-ready.
- At the baseline, Desktop restored a saved refresh token automatically and both auth view models defaulted session persistence on. The startup behavior is fixed. The API now exposes account-scoped session inventory and revocation, but cryptographic Device Trust is not yet implemented.
- Parent repository starts at `b84893e`. The nested `sites/astatradon` repository had pre-existing modified `src`/`dist` release files and untracked build output. Those changes are preserved and excluded from this task's changes.
- Current source and website release labels are not yet aligned to 0.5.0. Existing production and local user data are out of scope for destructive changes.

## Completed

- [x] Created a dedicated Git work branch without staging or resetting the pre-existing nested website work.
- [x] Disabled automatic Desktop session restoration at process startup and clear any legacy saved session token. A fresh email/password sign-in is required each launch until cryptographic Device Trust is implemented.
- [x] Changed Desktop and Application auth defaults to avoid persisting a session unless an explicit future trust flow enables it.
- [x] Removed the Windows launcher Gateway's unconditional DPAPI session save and startup refresh; it now deletes its legacy session file and always presents sign-in. Added a launcher regression guard to the smoke suite.
- [x] Added a one-use Launcher-to-Desktop auth handoff protected by current-user DPAPI, atomically claimed by one Desktop process, consumed before validation, and rejected after two minutes. It is not loaded from the persistent session vault and legacy handoffs are cleared at the next launcher start.
- [x] Added a shared WinUI palette token set and upgraded the common card component with consistent surface, border, spacing, and rounded corners; Gateway explains the current sign-in policy.
- [x] Grouped the Desktop sidebar into the requested workspace, community, development, account, system, and admin sections, with Russian display labels while preserving internal route IDs.
- [x] Added Desktop Gateway password visibility and a registration-time local complexity indicator; the UI explains that the heuristic is advisory only.
- [x] Implemented shared API session listing, single-session revocation, and all-session revocation. Existing sessions receive additive family/device metadata; the install ID is stored as a hash, and IP is visible only through the authenticated account session list.
- [x] Extended isolated API integration coverage for cross-account denial, session metadata, single/all revocation, refresh rotation, and replay rejection.
- [x] Implemented account TOTP enrollment and sign-in with server-side AES-GCM secret protection, one-time recovery codes, TOTP/recovery replay prevention, password re-authentication to disable MFA, session revocation, Gateway code entry, and a Community security settings screen. The deployment key requirement is documented.
- [x] Added additive hashed refresh-token history and family revocation when a rotated refresh token is reused; old token hashes are pruned after 90 days. Existing sessions can rotate once after upgrade and are tracked from their next rotation.
- [x] Repaired a pre-existing malformed API error string in the Community workspace JavaScript that prevented the browser from parsing the entire script; `node --check` now passes.
- [x] Expanded the server-backed achievement catalog to 62 unique definitions with condition, category, rarity, icon key, eligibility progress, hidden-condition privacy, and seasonal/limited availability metadata. Progression grants eligible badges idempotently from account, course, CTF, forum-helpfulness, XP, and profile evidence; Desktop renders grouped progress by category.
- [x] Build the solution and run the existing smoke suite for this auth change.

## Remaining work and release gates

- [ ] Audit the full Desktop, website, API, PostgreSQL migration, session, permission, update, and tool flows against the attached sections.
- [ ] Implement Device Trust only with server-issued hashed trust credentials, device key proof, expiry/rotation/reuse detection, explicit revocation, and additive migration verification. Until then, keep auto-login disabled.
- [ ] Confirm production secret-manager provisioning/backup for `Security__TotpEncryptionKey` before enabling MFA for production accounts; the tested isolated API key is ephemeral.
- [ ] Reconcile P0 security issues and API authorization before visual feature expansion; retain user data and existing public contracts.
- [ ] Implement and verify applicable UI/navigation, Academy/CTF, profile, rank/achievement, community, support, settings, and localization requirements. Mark unavailable infrastructure honestly.
- [ ] Run requested smoke/integration checks on isolated data only; inspect build warnings and fix regressions.
- [ ] Prepare versioned website, API, and Desktop candidates, hashes, changelog, upgrade/rollback notes, and install path only after acceptance criteria pass.
- [ ] Production publishing and irreversible server/database actions remain separately gated.

## Current verification

- `dotnet build AstatRadon.sln -c Release`: succeeded, 0 errors; 556 warnings were emitted across the existing recovered solution. This is not a clean-warning build.
- After the card, navigation, and Gateway updates, `dotnet build src/AstatRadon.Desktop/AstatRadon.Desktop.csproj -c Release --no-restore -v:q`: succeeded, 0 errors and 553 warnings.
- `dotnet run --project tests/AstatRadon.Smoke -c Release`: passed 10 checks, including static guards for a DPAPI-protected, single-claim, expiring launcher-to-Desktop handoff.
- `dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release -v:q`: succeeded with 0 warnings and 0 errors.
- `pwsh -NoProfile -File scripts/Test-CommunityApi.ps1`: passed the isolated PostgreSQL/API suite, including MFA setup, RFC TOTP proof, password+MFA login, replay rejection, single-use recovery, MFA disable/session revocation, and session authorization/rotation. It uses a generated ephemeral encryption key and cleans temporary fixture accounts/sessions.
- The isolated PostgreSQL/API suite also verified at least 60 unique achievement entries, required metadata, hidden-condition redaction, progress for every catalog entry, actual XP/course/CTF milestone awards, and seasonal/limited availability metadata.
- Refresh-token replay test now verifies that reuse invalidates the affected session family while preserving other account sessions.
- Native visual review and resolution/scale checks are still pending; no GUI inspection was performed.
- Server additions include `/account/sessions`, MFA enrollment/status/disable routes, and session revocation routes, plus additive `sessions`, `account_mfa`, and `mfa_recovery_codes` schema/indexes. No production state changed.
- Server auth inspection confirmed refresh rotation updates the stored access/refresh digests and expiry in one SQL update, while auth and account actions use parameterized SQL. This narrow source review is not a complete security audit.
