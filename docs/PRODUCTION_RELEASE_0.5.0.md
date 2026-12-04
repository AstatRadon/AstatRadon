# AstatRadon 0.5.0 Beta candidate

## Current candidate artifacts

All candidate archives are local preparation artifacts. They have not been released or deployed to production.

- Desktop x64: `AstatRadon-0.5.0-overhaul-20261204-r2-win-x64.zip` · SHA-256 `2A425D36A6D932D6BB761750C0606ED60E7EDBCDD76DC8DADEDC85E96C8ABAD8`.
- Website: `AstatRadon-Website-0.5.0-overhaul-20261204-r2-candidate.zip` · SHA-256 `95445AD7499E0C61FE798521ABD882F0C88999B7DB7F0A00AE2EEBA8A96A2DEE` · 12 Desktop download chunks.
- Server preparation: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r2-preparation.zip` · SHA-256 `708BEA6E0E7D8A7FB4100F3A7548D07E6FBE32A7D5699DFFF8064526AF198463` · 389 API files and 70 Website files.

The packages exclude environment files, private keys, database dumps, and PDB symbols. Manifests provide per-file checksums. Verify the archive and every manifest entry before staging.

## Verification completed

- `dotnet build AstatRadon.sln -c Release`: 0 warnings, 0 errors on the main-based PR worktree.
- `AstatRadon.ServerChecks`: passed, including TOTP, role permissions, and fail-closed authentication and health behavior.
- `AstatRadon.Smoke`: passed, including local persistence, backup merge, DPAPI Device Trust fallback, and Desktop UI wiring guards.
- `node scripts/Test-IntelRouting.cjs`: passed.
- JavaScript syntax check for the Workspace script: passed.
- The source worktree also passed isolated Community API/PostgreSQL checks. Full visual and hardware TPM checks remain open.

## Release gates

This candidate is not yet accepted. Complete the cross-account authorization audit, broad visual review across display scales, TPM-backed runtime checks on supported hardware, and production MFA-key provisioning/backup review. Confirm the current API health and run the complete release flow in an isolated environment against a disposable database.

Before any production change, independently inspect current service configuration and active release targets. Capture and checksum a root-only database backup and configuration snapshot. Preserve the active site/API releases, server environment, and database. Stage immutable versioned directories and verify manifests before switching. Test the proxy configuration before reload and validate both public and authenticated flows afterward. Keep rollback paths and fresh backups available.

Production publishing is a separate action. Do not copy candidate environment files or secrets to the server, or restore/drop production database data as part of a routine rollback.
