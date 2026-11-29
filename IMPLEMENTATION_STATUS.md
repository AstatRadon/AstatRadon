# ASTATRADON — INTELLIGENCE EVOLUTION

Updated: 2026-11-29

## Current checkpoint

### Desktop P0

- Added the native WinUI 3 project to `AstatRadon.sln` and built it with the current Core, Application, Infrastructure, and Server projects.
- Restored the existing Gateway login, registration, password recovery, API base URL, DPAPI session vault, and common account client.
- Nexus now reads and writes existing server channels/messages, supports the requested role filters, search, replies, edit/delete/pin/report, profile opening, periodic refresh, and older-history requests.
- Dispatch now reads shared backend news, shows category/search filters, pinned/unread state and image URLs, and provides Owner create/edit/delete controls. Server remains authoritative for Owner writes.
- Identity reads and edits currently supported profile fields, respects field visibility on public reads, shows/copies stable ASTAT ID, and never offers username or ID editing.
- Official contacts are read from current platform settings; Owner can update them through the existing protected API.
- Arsenal groups existing local ToolEngine operations into the specified categories. Unimplemented integrations are explicitly `API Required` or `Coming Soon`.
- Moderation displays reports for authorized roles; current API only exposes report listing, so report resolution actions are not added.
- `dotnet build AstatRadon.sln --no-restore`: succeeded, 0 errors. Existing/decompiled warnings remain (532).
- `dotnet run --project tests/AstatRadon.Smoke -c Release`: passed 5/5.
- `dotnet run --project tests/AstatRadon.ServerChecks -c Release`: passed 5/5.

### Still open in P0

- Run the app interactively with a real authorized test session and verify Gateway → native pages against the live test backend.
- Create a new x64 portable release from this source and update the user-facing desktop shortcut/taskbar only after that build is reviewed.
- Backend profile currently does not expose banner, level, or achievement fields; do not fabricate them. The new UI names these as unavailable.
- Extend native Arsenal to use all applicable pre-existing local operations and inspect any external-operation allowlists before enabling them.

### P1 Website and P2 integration

- Not started in this checkpoint. Continue using the existing website/backend repositories and schema; do not create duplicate services or user databases.
- No production VPS/site deployment has been made from this checkpoint. The new task's production gate requires verification and separate owner authorization.

## Resume point

Continue P0 validation and portable packaging from `C:\Users\_RoMaNtIk_\Desktop\AstatRadon-Recovery`. Then proceed to Website P1 routes in the supplied specification, keeping unimplemented items visibly planned and backing up before any production change.
