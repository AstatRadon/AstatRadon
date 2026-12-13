# QA 0.5.0 — Desktop, release packages, and public site — 2026-12-13

## Interactive Desktop checks

- Confirmed both displays are active at 1920×1080. Moved the fresh Desktop test window to DISPLAY2 and verified its actual monitor/work-area placement through Windows; the ASTAT Gateway login screen rendered fully without clipping.
- Signed into the user-provided test account. The application reached the workspace, showed the server role, and loaded the dashboard. No admin controls, community posting, profile edits, lesson submissions, or other data-changing actions were performed.
- Signed out, closed the application, and launched it again. The new launch returned to the empty ASTAT Gateway form, confirming the default non-trusted-device flow does not restore the previous authenticated session.
- The visible login form was also inspected on DISPLAY1 before moving the window. No credentials were left populated after the second launch.

## Automated and public checks

- All 36 `tests/Website/test-*.cjs` regression scripts passed.
- Desktop Smoke and ServerChecks completed successfully.
- `tests/Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 NuGet packages, 40 Desktop license/notice files, 12 Website chunks reconstructing the Desktop package, 70 API files, 74 Website files, 8 server-preparation packages, 9 server notices, no PDBs, and no server secrets in the preparation archive.
- `scripts/Test-PublicSiteRelease.ps1` passed all 19 route/health/catalog checks. The two health endpoints reported `ready`; API and Website manifests matched at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.

## Boundaries and open gates

- This was a verification-only pass. No production website, API, database, release catalog, or account data was changed.
- TPM remains unavailable on this workstation (`TpmPresent=False`, `TpmReady=False`), so hardware-backed Device Trust acceptance cannot be performed here.
- The API rollout/restart remains gated on a fresh VPS capacity check and at least 352 MiB available RAM. This QA pass did not attempt a restart or deployment.
- Windows Narrator speech confirmation, independent MFA key recovery, and final owner acceptance remain open as recorded in `DEVELOPMENT_GOAL.md`.
