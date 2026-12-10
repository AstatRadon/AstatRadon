# AstatRadon 0.5.0 QA — 2026-12-09

## Automated checks

- `dotnet build AstatRadon.sln -c Release --no-restore` — passed with 0 warnings and 0 errors.
- `tests/AstatRadon.ServerChecks` — passed.
- `tests/AstatRadon.Smoke` — passed.
- 36 Website and Control Center Node.js regression scripts — passed.
- GitHub Actions Windows run `48400970768` — passed Release build (0 warnings and 0 errors), ServerChecks, Desktop smoke checks, and all 36 Website/Control Center regression scripts.
- The Windows run exposed two line-ending assumptions in regression checks. Both were corrected while preserving source-parity and compressed-asset content checks; the complete Windows run then passed.

The checks cover authentication and MFA, Device Trust, authorization boundaries, release downloads, localization, keyboard focus, responsive layout, safe DOM rendering, local investigations, support, Nexus, Academy/CTF and bounded resource use.

## Manual UI review

- Opened the current 0.5.0 Desktop candidate on the official API, signed in with the designated test account, and confirmed the server-backed session and Overview loaded.
- Opened Profile, Academy and Nexus. Profile data and course/CTF content rendered; Nexus reported the selected channel and synchronized empty history.
- Signed out and confirmed Desktop returned to the Gateway sign-in screen.
- Opened the public website and Arsenal in a browser. The landing page and tool catalog rendered; the password generator produced a local result without sending input to a remote source.
- Reviewed screenshots of the open Desktop instances at their current window sizes. This was a spot check, not a complete Windows DPI, screen-reader or Member-role acceptance pass.

## Release status

This QA run made no production content, API, database or release-catalog changes. The current VPS capacity gate remains in effect; do not deploy or restart the API until a fresh capacity preflight passes. A separate Member-role account and independent MFA key-recovery validation are still required for full acceptance.

## Manual keyboard follow-up · 2026-12-10

- On the local 0.5.0 portable Desktop candidate, Tab moved the visible focus outline through the navigation buttons, including Arsenal, Investigations, and Nexus. The controls retain Russian accessible names in the accessibility tree.
- The captured application window did not include the full right edge of the display, so this pass does not establish a layout defect or full-screen monitor acceptance. Narrator/audio announcement and a complete multi-monitor DPI pass remain open.
- No account was signed in and no profile, preference, server, or production data was changed.
