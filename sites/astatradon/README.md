# AstatRadon Public Website

## 0.5.0 Platform Overhaul — local candidate

The maintained source in `src/` contains the public Workspace, Academy/CTF, achievements, profiles, downloads, and Russian localization. Five Node regression suites cover the Evidence Vault, intelligence routing, investigations, localization, and local web-configuration audit. The 23 JavaScript source and tool files pass `node --check`.

Candidate assembled on 2026-12-03:

- Desktop archive: `AstatRadon-0.5.0-win-x64-leaderboard-r2.zip` · SHA-256 `681BF70C3FD6DB014E52B56B24CE1C1BC488D6A4D228C4B8E6BB0BA8FCaa4978`.
- Website archive: `AstatRadon-Website-0.5.0-achievement-localization-r1-candidate.zip` · SHA-256 `13C9A6F5CDC78BD396095C009D2553BD8C75E615F21CEEC5DF1CA21D823A400F`.
- The 12 published Desktop chunks reconstruct to the exact size and SHA-256 in `src/download/release.json`.

This is a local release candidate; the public VPS was not modified. The candidate tree needs about 149 MB, while the production filesystem currently has 113 MB free. Production backups/releases are preserved until capacity can be increased or their cleanup is separately authorized. Production API, database, Nginx, and environment remain unchanged.
