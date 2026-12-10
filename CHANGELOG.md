# AstatRadon 0.5.0 — Platform Overhaul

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
