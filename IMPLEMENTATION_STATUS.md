# ASTATRADON — INTELLIGENCE EVOLUTION

Updated: 2026-11-29

## Current checkpoint

### Desktop P0

- Added the native WinUI 3 project to `AstatRadon.sln` and built it with the current Core, Application, Infrastructure, and Server projects.
- Restored the existing Gateway login, registration, password recovery, API base URL, DPAPI session vault, and common account client.
- Added the missing public `POST /auth/forgot` route that queues a one-time password reset to the confirmed account email while returning the same response for unknown addresses; the Gateway now exposes HTTPS API base configuration before login so a stale route can be corrected.
- Nexus now reads and writes existing server channels/messages, supports the requested role filters, search, replies, edit/delete/pin/report, profile opening, periodic refresh, and older-history requests.
- Dispatch now reads shared backend news, shows category/search filters, pinned/unread state and image URLs, and provides Owner create/edit/delete controls. Server remains authoritative for Owner writes.
- Identity reads and edits currently supported profile fields, respects field visibility on public reads, shows/copies stable ASTAT ID, and never offers username or ID editing.
- Added a privacy-aware profile banner field through an additive schema migration, with native image-file selection and guarded PNG/JPEG/WebP validation; public website and desktop display the banner only when visibility permits. Existing level/achievement fields remain API-unavailable and are not fabricated.
- Official contacts are read from current platform settings; Owner can update them through the existing protected API.
- Arsenal groups existing local ToolEngine operations into the specified categories. Unimplemented integrations are explicitly `API Required` or `Coming Soon`.
- Moderation displays reports for authorized roles; current API only exposes report listing, so report resolution actions are not added.
- Added a local guest route for Arsenal and a case/research-notes manager backed by the existing SQLite `notes` table.
- Added persistent favorites/recent filtering for Arsenal via the existing SQLite settings store.
- Built local win-x64 draft `artifacts/AstatRadon-0.2.2-win-x64.zip` from the source WinUI project. The desktop shortcut and taskbar now point to this new build; prior release folders were preserved.
- Interactive packaged launch restored the existing session. Dispatch and Identity loaded from the live backend; local Investigations and Arsenal controls loaded in the same EXE.
- Live Nexus channel enumeration fails with HTTP 500 on production. Do not work around by changing the production database; inspect isolated test backend/server logs and fix source first.
- `dotnet build AstatRadon.sln --no-restore -c Release`: succeeded after banner/Gateway/recovery API changes, 0 errors (532 existing/decompiled warnings). Smoke: 5/5. ServerChecks: 6/6 including the Gateway password-reset route. JavaScript `node --check`: passed for website pages and utilities.
- Ran the additive banner migration on the isolated local PostgreSQL test database only; no production schema was touched.
- The launcher inspection reports missing PostgreSQL 18/local server scripts in this portable draft. This does not block the cloud-backed app login, but the splash currently shows those optional local services as unavailable.

### Still open in P0

- Repair the server-side HTTP 500 affecting Nexus on the isolated test backend, then verify channel/message operations.
- Verify Owner news CRUD on a test server without writing sample content to production.
- Backend profile currently does not expose banner, level, or achievement fields; do not fabricate them. The new UI names these as unavailable.
- Extend native Arsenal to use all applicable pre-existing local operations and inspect any external-operation allowlists before enabling them.

### P1 Website and P2 integration

- Expanded the ASTAT Intelligence Network source landing page with a procedural 78-node canvas network, reduced-motion support, native-app mock preview, tool categories, an honest unconnected intelligence-map state, Academy entry and download status. The published 0.1.7 remains the only advertised stable release.
- Added source-only `/academy/` with eight substantive introductory courses, safe isolated CTF reading exercise, quizzes, accessible feedback and browser-local course progress. XP/account sync is explicitly unavailable until backend work is completed.
- Added source drafts for `/tools/`, `/status/`, `/roadmap/`, `/profile/`, and `/support/`; profiles respect current server visibility, status does not infer unknown component health, and support falls back to official contact settings.
- Browser Arsenal implements local password generation, SHA-256/SHA-512, Base64, JSON, bounded regex, URL parsing, UUID, timestamps, and basic local image metadata. DNS/IP/CVE and EXIF extraction are clearly unavailable.
- System Status probes public API health and release manifest; it reports other components as Unknown when no safe health endpoint exists. Roadmap explicitly marks draft features Planned. Support clearly says ticketing is not connected.
- Local preview at `http://127.0.0.1:8098/` returned HTTP 200 for homepage and all six routes. Verified all website JavaScript parses, homepage section markers, eight Academy courses, and traversal attempt returns 404. No browser screenshot/layout review has been made yet.
- Remaining: isolated backend diagnosis/fix for Nexus HTTP 500, Owner news CRUD verification, complete profile fields/privacy editor, server-backed Academy/CTF, levels/achievements, Intelligence Map feeds, Forum, tickets, release metadata/admin, managed Roadmap, System Status history, and expanded Control Center. No duplicate account database or backend was added.
- P2 remains open: sync added functions only through existing backend/schema, test additive migrations/integration, prepare backup+rollback, then wait for explicit production approval.
- No production VPS/site deployment has been made from this checkpoint. The new task's production gate requires verification and separate owner authorization.

## Resume point

Continue from `C:\Users\_RoMaNtIk_\Desktop\AstatRadon-Recovery`. Website source milestone is drafted and locally served only. Next: inspect the isolated test backend logs and diagnose Nexus HTTP 500; then build shared-backend features in additive migrations and verify them on the isolated DB before integrating site/desktop controls. Current local desktop release is 0.2.2; stable website download stays 0.1.7. Production has not been modified.
