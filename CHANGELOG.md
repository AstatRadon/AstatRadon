# AstatRadon 0.5.0 — Platform Overhaul

AstatRadon 0.5.0 Beta brings the desktop application and website together around one account and shared platform services.

- Sign in with an AstatRadon account, confirm an email address, recover access, and use optional two-factor authentication.
- Work across the shared community, official announcements, public identity profiles, learning courses, achievements, and support.
- Use Arsenal tools for local analysis and supported public lookups, with source and data-sharing information shown where relevant.
- Keep investigations and sensitive evidence on the device; manage profile and community information through the shared account.
- Use account-scoped moderation and administration controls, with server-side permissions and audit records for privileged actions.
- Navigate the Windows application with Russian labels, keyboard access, scalable layouts, and reduced-motion settings.

A current portable Windows x64 package and its verified SHA-256 are listed on the AstatRadon download page. Unsigned packages require manual installation.
- Choose Stable, Beta, or Alpha updates in Desktop Settings. Release history uses the selected channel, and channel names are shown in Russian.

## 0.5.0 — Desktop release downloads

- Match the selected update channel to the public package before enabling a download. Verify channel, version, size, and SHA-256 across the API catalog and Website manifest.

## 0.5.0 — Security and release candidate updates · 2026-12-09

- MFA enrollment, confirmation, and disable endpoints now use the stricter authentication request limit. ServerChecks verifies the configured routes and exercises an actual HTTP 429 response in the test host.
- Authentication rate-limit paths are normalized so percent-encoded, mixed-case, and trailing-slash variants share the same source-IP bucket.
- Prepared a verified paired server candidate against the current Desktop dns-pinned r1 and Website dns-pinned r2 artifacts. The latest server preparation ZIP SHA-256 is `BC381DDFB7F483C1F9EC58212D28AC37FEA65210086899CB1253EB0D8C5D4ACA`.
- This candidate has not been deployed to the production API. Production publishing remains gated by VPS memory recovery and the outstanding 0.5.0 acceptance checks.
