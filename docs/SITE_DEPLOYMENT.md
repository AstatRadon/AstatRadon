## Intelligence graph mobile fit · 2026-12-14

- Published immutable Website root `/srv/astatradon/releases/site-20261214-intelligence-graph-responsive-r1/root`; `/srv/astatradon/current` points to it. Rollback `/srv/astatradon/current.rollback-intelligence-graph-responsive-20261214r1` preserves `/srv/astatradon/releases/site-20261214-academy-progress-preserve-20261214r1/root`.
- Root-only mode-700 backup `/srv/astatradon/backups/site-intelligence-graph-responsive-20261214r1` contains the exact previous Intelligence HTML/CSS and previous root pointer; all entries pass `sha256sum -c SHA256SUMS`. Recursive comparison confirms exactly two changed files: `intelligence/index.html` and `intelligence/map.css`.
- Live SHA-256 matches source: HTML `E3550559EF7F9644EA1C09F8B4628F9B354818E3AA646763C638478D31FC5510`, CSS `CCBCC62140BB10C1EF615CCA9073A4F58BEFBF5909D0503759C6EAF3823BC994`. Headless Chrome at 375/500/768 CSS px shows no overflowing elements or document width growth. All Website/Website-tool regressions passed locally; GitHub Quality run #655 (`49388334996`) passed all Windows Release/regression and PostgreSQL integration checks.
- `nginx -t` passed before/after the atomic switch. Live Intelligence page and cache-versioned stylesheet return 200 and match source hashes; CSP/HSTS remain present. API health is `ready`; Nginx/API/PostgreSQL are active and API restart count is 0. No API, PostgreSQL, account data, release catalog, or Desktop package changed; full 0.5.0 acceptance remains open.

## Roadmap Control Center localization · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-control-roadmap-localization-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-control-roadmap-localization-20261214r1` targets `/srv/astatradon/releases/site-20261214-forum-profile-preview-localization-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/control-roadmap-localization-20261214r1` has mode 700; all six prior Control Center asset hashes and the saved active-root target pass its SHA-256 manifest. The immutable root differs from its predecessor in exactly the six Control Center HTML/JavaScript plain, gzip, and Brotli files.
- Live HTML SHA-256 `148520D00E857463B1508D6FEEE95673E6C0C4C764863770763EB765316E526C`; JavaScript `861AB0B0C2F928D56B21AF56CF836EEA64ABFE0123EE920925F36DF2CB89F779`. Gzip/Brotli variants match the canonical Website source and API-served copies. Roadmap list and edit form now display Russian category/status/priority labels while retaining canonical API values.
- All 46 Website regressions, role-capability test, JavaScript syntax, compression/source parity, and `git diff --check` passed. GitHub Quality run #638 (`49364509237`) passed for commit `20e788DE790F8BAE47D95A2B7A91B5C30A572C2A`. Live control page/script hashes match; Nginx syntax passed, Nginx/API/PostgreSQL are active, both health routes report `ready`, and HSTS/CSP remain present.
- Read-only public preflight passed all 17 nonlegal routes and exact API release-catalog/Website download-manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` remain HTTP 404 because owner-approved text is still pending. No API binary, PostgreSQL, account data, Nginx configuration, or release catalog changed.
- The deployment helper's final output line had a CRLF parsing error after its switch and initial checks had succeeded. Independent read-only verification then confirmed the active root, six-file-only delta, live checksums, backup manifest, rollback target, health, and Nginx syntax; no rollback was needed.

## Forum profile-preview achievement localization · 2026-12-14

- Published immutable Website root `/srv/astatradon/releases/site-20261214-forum-profile-preview-localization-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-forum-profile-preview-localization-20261214r1` targets `/srv/astatradon/releases/site-20261214-evidence-vault-buffer-wipe-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-forum-profile-preview-localization-20261214r1` preserves the old Forum HTML, JavaScript, and current-root pointer. The mode-700 snapshot manifest verified before and after the atomic switch. The immutable root differs from its predecessor only in `forum/index.html` and `forum/forum.js`.
- Local and live SHA-256 values match: Forum HTML `61832808015B241553382558DF90725976511F3C2B1DF06E52FD17B3C8FEFD30`; Forum script `C722E1875991A4EA1155389DCCD95835C0B591849B002C72DA6153A9457BD6E1`. The compact profile preview now localizes featured achievement titles and rarities with the shared Website map, and its script URL has a new cache key.
- All Website and Control Center regression scripts passed locally. GitHub Quality run #632 (`49357705431`) passed the Windows Release/regression and isolated PostgreSQL authorization integration jobs. `nginx -t` passed after the switch; `/forum/` and the versioned script return HTTP 200 with matching hashes, CSP/HSTS are present, `/health` and `/api/health` report `ready`, and API restart count remains 0. The public preflight passed all other routes and release-catalog parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`); `/terms/` and `/privacy/` remain HTTP 404 pending approved content.
- This static-only update did not change the API binary, PostgreSQL, account data, Nginx configuration, release catalog, or Desktop package. Full 0.5.0 acceptance remains open.

## Evidence Vault hardening · 2026-12-14

- Published immutable static root `/srv/astatradon/releases/site-20261214-evidence-vault-buffer-wipe-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-evidence-vault-buffer-wipe-20261214r1` targets `/srv/astatradon/releases/site-20261214-support-login-guard-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-evidence-vault-buffer-wipe-20261214r1` contains the exact previous `workspace/index.html`, `workspace/evidence-vault.js`, `workspace/evidence-vault-ui.js`, and root pointer; all entries passed `sha256sum -c SHA256SUMS` before and after activation. Candidate/live SHA-256: HTML `B01171ED769C81899AACA2F349BF49B9CB9D5BCC1F7BF63A183E55010712535B`, JavaScript `F8B64D991EDE1C716990A4BCF3773DA659C5E3EDAF437E2BD40E57802F084023`, UI `8A4722295F934C40FC81FB4AF4FB1BC6ABB032FE54F0CBBD233A33C4EC777B19`. Recursive comparison confirmed only these three paths changed.
- GitHub Quality run #596 (`49313770767`) passed both Windows Release/regressions and PostgreSQL authorization integration. Nginx syntax passed before the atomic symlink switch; `/workspace/` returned HTTP 200 with CSP/HSTS, and both health endpoints reported `ready`. Nginx/API/PostgreSQL remained active; API restart count is 0. The public preflight passed 17 nonlegal routes and the release catalog still matches at 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` remain HTTP 404 pending owner-approved legal copy. No API, database, account data, or release metadata changed.

# Academy rank and CTF difficulty localization · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-academy-rank-labels-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-academy-rank-labels-20261214r1` targets `/srv/astatradon/releases/site-20261214-academy-levels-ru-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-academy-rank-labels-20261214r1` preserves the old Academy HTML/script and current-root pointer; all entries passed `sha256sum -c SHA256SUMS`. The immutable release differs from its predecessor only in `academy/index.html` and `academy/academy.js`.
- Local and live checksums match: Academy script `ECECF9B47CD13C113A6F383FBE877DDDE9DE61C8C555844BDE105499CDE09761`, HTML `102AD3CF179E04191F8D682DE4A03609E5B4570DACE9A2B02923BC94C418DE1E`. All 45 Website regression scripts passed; Quality CI #568 passed both Windows Release/regression and PostgreSQL community integration. Nginx syntax passed before/after; `/health` remained `ready`, CSP/HSTS remained present, and API restart count stayed 0.
- Academy now uses shared Russian rank labels in progression, leaderboard and CTF feedback; CTF difficulty uses its context-specific label (for example `Easy` → `Лёгкий`). Server/API values are unchanged. Full overhaul and 0.5.0 acceptance remain open.

## Production preflight and TPM capability check · 2026-12-14

- After the Academy publication, `scripts/Test-PublicSiteRelease.ps1` returned HTTP 200 for the 13 public site pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health checks were `ready`. The API release catalog still matches the Website manifest at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The preflight reported only the already-known Terms and Privacy gates: `/terms/` and `/privacy/` both return HTTP 404. No legal route was created or approved.
- Windows `Get-Tpm` reports `TpmPresent=False` and `TpmReady=False` on this machine. Source review confirms Device Trust attempts a non-exportable Platform Crypto Provider key and uses DPAPI CurrentUser only when that provider is unavailable; the settings page discloses which protection was used. Automated fallback coverage passed, but hardware TPM runtime acceptance cannot be performed on this machine.

# Academy course-level localization · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-academy-levels-ru-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-academy-levels-ru-20261214r1` targets `/srv/astatradon/releases/site-20261214-workspace-role-localization-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-academy-levels-ru-20261214r1` preserves the old Academy HTML/script and current-root pointer; all entries passed `sha256sum -c SHA256SUMS`. The immutable release differs from the previous site root only in `academy/index.html` and `academy/academy.js`.
- Local checksums match live responses: Academy script `A012CC7C0B53065A81D9E572DC3F47979F0688C298BC48962D5C979105AD1A4D`, HTML `B9CEE84CA73B14771AB492CA52DEC45DEE8C05DB0F8E0B41AA9314015049ED6F`. All 45 Website regression scripts passed; GitHub Quality run #566 passed Windows Release/regressions and PostgreSQL community integration. `nginx -t` passed before and after the atomic switch; `/health` stayed `ready`. No API restart or account/database/release-catalog change occurred.
- Academy now renders `INTRO` and `SANDBOX` as Russian display labels while preserving stored course values. Broader overhaul, legal publication, and visual/end-to-end acceptance remain open.

# Workspace role localization · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-workspace-role-localization-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-workspace-role-localization-20261214r1` targets `/srv/astatradon/releases/site-20261214-ctf-hint-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-workspace-role-localization-20261214r1` has mode 700 and its SHA-256 manifest verified before and after the switch. Live Workspace HTML SHA-256 is `368DA6D5DE3DC522DDA85B013F8AE5DF1132AB902F044618F174AB3EEEE27D41`; the script SHA-256 is `970C9B7B6039E03DFA2F0D7459FA77B17098EB22DE666A46922A1B11626B3A44`.
- The shared Russian role map now labels the signed-in identity, message badges and search results while retaining original role values for API requests and checks. All 45 Website regressions passed locally; Quality run #564 (`49272277692`) passed the Windows Release/regression and isolated PostgreSQL authorization integration jobs.
- `nginx -t` passed before and after the atomic switch. All 17 configured non-legal public routes returned HTTP 200; Workspace HSTS/CSP headers and exact live script hash passed, both health endpoints reported `ready`, and API restart count remained 0. `/terms/` and `/privacy/` remain unpublished drafts; this static-only update did not change the API binary, PostgreSQL, account data, Nginx configuration, release catalog, or Desktop package. Full 0.5.0 acceptance remains open.

# Direct messages Workspace deployment · 2026-12-14

- Published the API at `/opt/astatradon/releases/api-20261214-direct-messages-r1` and static Workspace at `/srv/astatradon/releases/site-20261214-direct-messages-r1/root`. Rollback targets remain `/opt/astatradon/releases/api-0.5.0-cve-count-robustness-20261209r1` and `/srv/astatradon/releases/site-20261213-community-search-bounds-r1/root`.
- The production migration followed a verified root-only backup (`/srv/astatradon/backups/api-direct-messages-20261214/astatradon_accounts.dump`, SHA-256 `7bfc69ab3aa8807f9813629ca611378b29e8ad94f4f71e6a841cec88f7285bec`) and a successful migration dry run on a restored clone. Account/course/XP aggregate counts were unchanged; the direct-message schema belongs to `astatradon_app`.
- Live Workspace HTML, `direct-messages.js`, and `direct-messages.css` match the candidate hashes. `/workspace/` and both assets return HTTP 200; anonymous `/community/dialogs` returns 401. API health is `ready` at build hash `07149999dba334ccaa0a120662f0a627b72bbd818d1b9051bf9ef182b9b80498`.
- `nginx -t` and the public preflight passed. All 17 public routes returned HTTP 200, both health routes were ready, and the existing 149,011,451-byte Beta package remained matched between the API catalog and Website manifest.
- GitHub Quality run #448 (`49181724329`) passed. The full Desktop/Website/Server 0.5.0 acceptance and release gates remain open.
# Support attachment-only replies · 2026-12-12

- Published Website Support fix to `/srv/astatradon/releases/site-20261212-support-file-only-r1/root`; `/srv/astatradon/current` resolves to this root. Rollback link `/srv/astatradon/current.rollback-support-file-only-20261212r1` targets `/srv/astatradon/releases/site-20261212-profile-status-clear-r1/root`.
- Root-only recovery backup: `/srv/astatradon/backups/site-support-file-only-20261212r1`. Its `SHA256SUMS` manifest hash is `151e0a2757dbf1ba9ccdf6f0512f9f1576a2dce5e8871bcd4508b8cf726c7cbb`; backup files passed `sha256sum -c` before publication.
- The Support reply form accepts an allowed attachment without text. Before sending, the browser checks the selected extension and 128 KiB limit so an invalid file cannot leave a partial text-only reply. Live `support/index.html` SHA-256: `a6f2ff337d6199936f0fb0443f5501a125aae03643baa914d1d062e283b1ef3b`; `support/support.js`: `ad6b358f19ed202a325fb82e5aa020ec1731466e2bfeb2eda3d6ef17cc505d39`.
- Nginx syntax passed before and after the atomic root switch. Public preflight passed all 19 checks, including 13 website routes, ready health endpoints, release API and download manifest; the Beta package manifest remained unchanged at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. API restart count remained 0; post-switch `MemAvailable` was 184620 kB.
- GitHub Actions Quality run #344 passed for commit `39480f648d56b5e851e75c0aeb0f4b0c9aff0553` (workflow run `48917873193`). The published Support page and script were checked in a browser with no console errors or warnings.
- This was a static Website-only update. API, PostgreSQL, accounts, tickets, and release catalog were not changed.

# System Status chart accessibility r2 · 2026-12-10

## Academy CTF evidence clarity · 2026-12-11

- Published the static Academy catalog update to `/srv/astatradon/releases/site-20261211-ctf-evidence-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-ctf-evidence-20261211r1` targets `/srv/astatradon/releases/site-20261211-arsenal-search-a11y-r1/root`.
- A root-only backup at `/srv/astatradon/backups/site-ctf-evidence-20261211r1` preserves the old `academy/ctf.json` and previous active root; its SHA-256 was verified before the switch. Published catalog SHA-256: `25a313ace48e8a78603dfc300505a9e15111c5923773bc241a486be4d02b0885`.
- The Hard CTF challenge now labels the repeated credential marker as synthetic and provides the same marker on five distinct failed account attempts. Its hint explains why this evidence supports password-spray. No real password or IOC is used.
- GitHub Actions Quality run #221 passed for commit `29226549c48e3f6b178fb830f5e80ec4bf5cf438`. The live Academy card and its five evidence lines were verified in the browser. Nginx syntax passed before/after; public preflight passed all 17 routes, health endpoints reported `ready`, Beta 0.5.0 package metadata stayed matched, and API restart count remained 0.
- Browser review confirmed healthy titles/headings on all 13 HTML routes, no console errors or warnings, and no horizontal overflow on Arsenal or Academy at 320, 375, 501, 768, 1280, and 1920 px.
- Only static website content was switched; API, PostgreSQL, account data, and release metadata were unchanged.

- At publication time, static root `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root` was active. It has since been superseded. Rollback `/srv/astatradon/current.rollback-health-history-a11y-20261210r2` targets r1; r1's own rollback link still preserves the previous outage-banner root.
- After the first browser check showed that a polite live region could announce the full 30-day history, r2 moved announcements into one concise status message and marked the detailed list `aria-live="off"`. Screen-reader users can still navigate each labeled day without receiving the entire history as a live update.
- Root-only snapshot `/srv/astatradon/backups/site-health-history-a11y-20261210r2` preserves the prior HTML, JavaScript, and root pointer; its SHA-256 manifest passed before the switch. Live HTML SHA-256 `00EBBB2775DF4B3CFEC0126BA08DA097091852A8645318B487E5884DAE57EDD5`; JavaScript `917AA043C40BFF0B9C695942A34EA43F87BEF42543EBF75CBFE6F89500EB21B8`.
- All 13 website routes, `/health`, `/api/health`, `/api/releases`, `/download/release.json`, and public health history returned HTTP 200 after publication. The 0.5.0 Beta API catalog and Website manifest stayed byte-identical. Nginx syntax passed; API restart count stayed at 0.

## Arsenal responsive layout · 2026-12-11

- Published the first static-only Arsenal layout update to `/srv/astatradon/releases/site-20261210-arsenal-wrap-r1/root`; previous root `/srv/astatradon/releases/site-20261210-workspace-results-r1/root` is preserved by `/srv/astatradon/current.rollback-arsenal-wrap-20261210r1`. Root-only snapshot `/srv/astatradon/backups/site-arsenal-wrap-20261210r1` contains the exact prior Workspace HTML/CSS and a verified SHA-256 manifest.
- Nginx syntax passed before/after the atomic switch. Public preflight passed all 13 Website routes plus health/release endpoints; API stayed `ready`, the Beta catalog and Website manifest still match, and API restart count is 0.
- Post-publish 501 px browser viewport testing exposed shell-level horizontal overflow (557 px intrinsic grid track). r2 corrects it with a shrinkable grid track and constrained sidebar/navigation. GitHub Actions Quality run 168 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Published `/srv/astatradon/releases/site-20261210-arsenal-wrap-r2/root`; rollback `/srv/astatradon/current.rollback-arsenal-wrap-20261210r2` targets r1. Snapshot `/srv/astatradon/backups/site-arsenal-wrap-20261210r2` preserves the old Workspace HTML/CSS and its previous-root pointer; all recorded hashes verified.
- Live browser viewport checks: at 320, 375, 501, 768, 800, and 801 px Arsenal displays one column without document overflow; at 1280 px it displays two. At every width all buttons stay inside their cards. Authenticated test session was revoked after the check.
- All 13 public routes and API health/catalog/download manifest returned HTTP 200; API health remains `ready`, release catalog and Website manifest are unchanged. Nginx syntax passed and API restart count remains 0. Temporary deployment files were removed from `/tmp`.

# System Status chart accessibility r1 · 2026-12-10

- Superseded by r2 after the accessibility-tree review identified that the detailed 30-day list should not be announced as one large live update. The r1 root and snapshot remain available as rollback history.

- Published the static-only update at `/srv/astatradon/releases/site-20261210-health-history-a11y-r1/root`. Active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-health-history-a11y-20261210r1` targets `/srv/astatradon/releases/site-20261210-api-outage-banner-r2/root`.
- Root-only snapshot `/srv/astatradon/backups/site-health-history-a11y-20261210r1` preserves the old status HTML and JavaScript plus the prior root pointer. Its SHA-256 manifest passed before the switch. New status HTML SHA-256 `AE01AB9F33838631CE2C13CF7515DC74CC19BC4718B4CA17841BBFE1F4B7C22D`; JavaScript `AF6AA18D5A09E7DE42E1E03CF3534CF7226B9EEE1C76377503C02418C86503C5`.
- Nginx syntax passed before and after the atomic symlink switch. The API, Nginx, and PostgreSQL remained active; the API restart counter stayed at 0. Public route smoke returned HTTP 200 for all 13 website routes, `/health`, `/api/health`, `/api/releases`, `/download/release.json`, and status history. The 0.5.0 Beta API catalog and Website manifest remain aligned at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Visual and accessibility-tree review on both displays confirmed healthy status cards and accessible date/state/count labels for all daily samples. No API/package/manifest or database change was made.

# Control Center role gate timing r2 · 2026-12-09

- Superseded the first role-gate root after post-publish review found stale precompressed `control/index.html.gz` and `.br` files. Published immutable root `/srv/astatradon/releases/site-20261209-role-gate-r2/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-role-gate-20261209r2` targets the known-good prior `/srv/astatradon/releases/site-20261209-safe-map-dom-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-role-gate-20261209r2` contains the exact prior six Control Center HTML/JavaScript plain, gzip, and Brotli files; all six hashes verified and directory mode is 700. New static candidate/live SHA-256: HTML `FA815DA2E05E30C677AB4A01B22BF074726DDFD0086B1456B8BC6D09DD138932`; HTML gzip `DD3729269F47202F5270EE775AE690021548A661B8666611D38E59B907E398A0`; HTML Brotli `A4B361AC91E4900C169DE23F5C65F0A0418B705327797CB5B7248F923477CBC1`; JavaScript `49826363A36ABB053897A5B2DC30E6425CB6B1FBEE5200A968CF4281EB1901FD`; JavaScript gzip `727AEE4A32E77A5FD52C77BBCEDE596CCB2CF74F03BD6FE736AED668D9197B84`; JavaScript Brotli `44EADB579B06D058549916329EE5EB5964B7666F2FAD7790260BD4F124770DBB`.
- Nginx syntax passed before/after; Nginx, API, and PostgreSQL are active; API health returned `ready`. `/control/` with negotiated gzip decoded byte-for-byte to the candidate HTML; the versioned script matched the candidate hash. `/api/releases` and `/download/release.json` returned HTTP 200 and retained their prior hashes. A recursive comparison of r1 and r2 found only the two refreshed compressed HTML files changed. The previous rollback target remains intact.
- The first deployment's helper emitted a CRLF syntax error in a trailing summary after the root switch; read-only checks passed, and r2 used an LF-normalized script with `bash -n` passing before activation. The r1 root is retained but no longer active. Desktop package/release metadata remain unchanged.

# Control Center role gate timing · 2026-12-09

- This first static root was superseded by `site-20261209-role-gate-r2` after review detected stale precompressed HTML files; see the r2 entry above. The root-only snapshot and rollback target remain preserved.

- Published immutable Website root `/srv/astatradon/releases/site-20261209-role-gate-r1/root`; active `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-role-gate-20261209` targets the previous `/srv/astatradon/releases/site-20261209-safe-map-dom-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-role-gate-20261209r1` contains the exact previous Control Center HTML, JavaScript, gzip, and Brotli files; all four hashes verified. Candidate/live SHA-256: HTML `FA815DA2E05E30C677AB4A01B22BF074726DDFD0086B1456B8BC6D09DD138932`; JavaScript `49826363A36ABB053897A5B2DC30E6425CB6B1FBEE5200A968CF4281EB1901FD`; gzip `727AEE4A32E77A5FD52C77BBCEDE596CCB2CF74F03BD6FE736AED668D9197B84`; Brotli `44EADB579B06D058549916329EE5EB5964B7666F2FAD7790260BD4F124770DBB`.
- The atomic static root switch completed and Nginx syntax passed. The deployment script's trailing summary encountered a CRLF parse error after the switch; independent read-only follow-up verified the active root, rollback target, all four live file hashes, root-only backup manifest, and HTTP 200 for `/control/`, its versioned JavaScript, API health, API catalog, and download manifest. API health is `ready`; Nginx/API/PostgreSQL are active.
- Website release manifest SHA-256 remains `A14B51620B54C2A2C6CD8C250485292797433C803E576470C0B70BB059271CAE`; API release-catalog SHA-256 remains `F44B30992BB471E4EADB4F09C80BD0F8C8AFFB96DBFC8FD7DCF3EA5A38D174A6`. Desktop package and download metadata were not changed. All 27 Website and 8 Website-tool checks passed before publication. Source commit `cbc9c12` was pushed to the working branch.

# Server-side release URL validation · 2026-12-07

- Active Website root remains `/srv/astatradon/releases/site-20261207-intel-safe-ref-r1/root`. Active API is `/opt/astatradon/releases/api-20261207-release-url-policy-r1`; `/opt/astatradon/current.rollback-release-url-policy-20261207` points to `/opt/astatradon/releases/api-20261207-owner-release-edit-r1`.
- The API validates Owner-supplied download URLs before persistence. Integration coverage rejects literal/encoded traversal, ambiguous local paths, backslashes, and credential-masked HTTPS authorities. The complete isolated Community API/PostgreSQL harness passed; fixture cleanup was verified and the cloned test database stopped.
- API DLL SHA-256: `C0F05C077E7708CBDA6C679465FDDD76D031B417BE1D4EC771B60FF3A6B3E68E`. A root-only backup at `/opt/astatradon/backups/release-url-policy-20261207-r1` passed SHA-256 verification before switching. The API service is active and reports `ready`; Nginx syntax is valid, and `/`, `/workspace/`, `/control/`, `/api/releases`, and `/download/release.json` returned HTTP 200 after the switch.
- API release catalog and Website download manifest stayed byte-identical (SHA-256 `f44b30992bb471e4eadb4f09c80bd0f8c8affb96dbfc8fd7dcf3ea5a38d174a6` and `a14b51620b54c2a2c6cd8c250485292797433c803e576470c0b70bb059271cae`). No database migration or site asset change was made. Source commit `5ff986d` contains the API fix; documentation of the deployment follows in the next GitHub commit.

# Intelligence map reference URL hardening · 2026-12-07

- Active immutable Website root: `/srv/astatradon/releases/site-20261207-intel-safe-ref-r1/root`; active API remains `/opt/astatradon/releases/api-20261207-owner-release-edit-r1` (`ready`, build hash `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`). Rollback: `/srv/astatradon/current.rollback-intel-safe-references-r1` → `/srv/astatradon/releases/site-20261207-control-release-url-r1/root`.
- The Intelligence Map now parses public RDAP/threat-feed reference URLs and accepts only HTTPS URLs with a hostname and no embedded credentials or control/whitespace characters. Invalid map references are omitted; the map script cache key was advanced.
- Root-only snapshot `/srv/astatradon/backups/intel-safe-references-20261207-r1` captured the previous map HTML and script and passed SHA-256 verification. The immutable release was hard-link cloned and only those two files replaced; `nginx -t` passed before and after the atomic switch.
- All 24 Website regression scripts and the map JavaScript syntax check passed. Live `/intelligence/` HTML and the cache-versioned script returned HTTP 200 with SHA-256 matching local source. API health remains `ready`; homepage security headers remain enabled. API binaries, PostgreSQL, account data, Nginx config, release catalog, and Desktop downloads were unchanged.
- GUI review remains deferred while the user has asked not to use the screen. GitHub commit: `11b04eb`.

# Control Center release URL hardening · 2026-12-07

- Active immutable Website root: `/srv/astatradon/releases/site-20261207-control-release-url-r1/root`; active API remains `/opt/astatradon/releases/api-20261207-owner-release-edit-r1` (health reports `ready`, build hash `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`). Rollback: `/srv/astatradon/current.rollback-control-release-url-r1` → `/srv/astatradon/releases/site-20261207-owner-release-edit-r1/root`.
- The Control Center validates stored release download URLs before assigning `href`: same-origin `/download/` paths and credential-free HTTPS URLs are allowed; malformed, escaped traversal, non-HTTPS, and other schemes render as disabled text. Source/API-served JavaScript and gzip/Brotli files were synchronized and SHA-256 verified.
- Before switching, root-only backup `/srv/astatradon/backups/control-release-url-20261207-r1` captured the three prior Control Center JS variants and passed its SHA-256 manifest. The new immutable root was hard-link cloned from the previous root; only `control/control.js` and its `.gz`/`.br` variants were replaced. `nginx -t` passed before and after the atomic switch.
- All 24 Website regression scripts passed, including URL sanitizer cases for `javascript:`, `data:`, plain HTTP, protocol-relative URLs, credentialed HTTPS, encoded traversal, local downloads, and HTTPS downloads. Live `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; API health is `ready`; served JavaScript SHA-256 matches the candidate. HSTS, CSP, `nosniff`, frame denial, and referrer policy remain present.
- API binaries, PostgreSQL, account data, Nginx configuration, public release catalog, and downloadable packages were unchanged. GUI acceptance remains pending until the user returns and allows screen use.

# Owner release editor · 2026-12-07

- Active immutable site release: `/srv/astatradon/releases/site-20261207-owner-release-edit-r1/root`; active API release: `/opt/astatradon/releases/api-20261207-owner-release-edit-r1` (build hash `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`).
- Site rollback link `/srv/astatradon/current.rollback-owner-release-edit-20261207` points to `/srv/astatradon/releases/site-20261207-release-copy-clean-r1/root`; API rollback link `/opt/astatradon/current.rollback-owner-release-edit-20261207` points to `/opt/astatradon/releases/api-20261207-sql-hardening-r1`.
- Root-only PostgreSQL backup and verified checksum manifest are in `/srv/astatradon/backups/owner-release-edit-20261207/`. The public release catalog and Desktop download manifest remained byte-identical across the switch. Post-switch homepage, Control Center, API health/catalog, and download-manifest checks passed; the compressed Control Center HTML response decompressed to the deployed source.
- The deployment changed the six Control Center page/script files in the Nginx root and synchronized the API with the tested Owner release editor and compressed static assets. No desktop package, download chunk, database schema, Nginx configuration, or account record was changed.

## Mobile workspace navigation · 2026-12-05

- Fixed the landing-page workspace demo at narrow widths: its seven navigation buttons now remain visible in a two-column grid. Added a version query to `style.css` so browsers do not keep applying the previously cached mobile rule.
- Published immutable release `/srv/astatradon/releases/site-20261205-mobile-workspace-nav-r2/root`; `/srv/astatradon/current` resolves there. Rollback links preserve both the prior r1 release and the original `case-manager-r2` release.
- Root-only recovery snapshots: CSS before r1 at `/srv/astatradon/backups/site-mobile-workspace-nav-r1-20261205`; HTML before r2 at `/srv/astatradon/backups/site-mobile-workspace-nav-index-r1-20261205`. Both `SHA256SUMS` manifests verified before switching.
- The new stylesheet SHA-256 is `3ad9ecb28fabb8f1e37bcbddcc554843000773eaca7cf44a15441bc72be171c0`; the published CSS URL returned the same hash. Homepage returned 200, `/api/health` returned `ready`, and `nginx -t` passed.
- At 375 CSS pixels, visual verification showed all seven demo buttons with nonzero bounds and no horizontal document overflow (`scrollWidth = 375`). The full Website script suite passed (19 scripts).

## Локальный кандидат 0.4.82 · 2026-11-30

- Запросы DNS, RIPE IP/ASN и RDAP из Desktop, Website Tools и браузерного Workspace переведены на JSON POST без значений поиска в URL. Backend ограничивает тело поиска 4 КиБ, сохраняет проверку и кеш; GET оставлен для старых клиентов. Встроенный `/auth/` и `/account/` route candidate остаётся только в локальной подготовке.
- Desktop/API SHA-256: `FC66C7F8440089D0D59E01058B404058BD054FF395DD3960FE3105AC5827066D`.
- Website SHA-256: `F583C93679B9A102581479E64A2B960658554E04BDEFBA8BA7CA8FC24D5C2A73`.
- Server preparation ZIP SHA-256: `65DD1A36DE260C127928605CA341CB04CD82286D1E851EC7C5A635D1728B558E`.
- Сборки завершены, функциональные проверки не выполнялись. Ярлык указывает на 0.4.82; закрепление на панели задач требует ручного действия. Production не изменён.
## Локальный кандидат 0.4.81 · 2026-11-30

- В нативном ASTAT Arsenal выбранная категория теперь отображается заданным цветовым акцентом; при выборе инструмента показывается описание назначения, источника и ограничений. Существующие поиск, избранное, недавние, статусы и проверки разрешений сохранены.
- Desktop/API SHA-256: `9B3C820AC65376D509BC9F4B1ADD9EFD5AC4AA09180C7C81217E11CD5787F285`.
- Website SHA-256: `4E9B1136945159750A86000667507562129882AC33F5CC9D57BBF9243C52AB0E`.
- Server preparation ZIP SHA-256: `8063BEEFCDF9274B6259C43DE7388281C4C407EFC3B5FA6B51875F74BCEB9DE3`.
- Сборка и упаковка завершены. Ярлык указывает на 0.4.81; закрепление на панели задач требует ручного действия Windows. Функциональные проверки не запускались, production не изменён.
## Локальный кандидат 0.4.80 · 2026-11-30

- Общий DNS API поддерживает A, AAAA, CNAME, MX, NS и TXT; типы проверяются по allowlist, ограничены шестью значениями и включены в ключ кеша. Desktop, Website Tools и Workspace запрашивают один и тот же набор записей.
- Desktop/API SHA-256: `0DCC3F78963FDB5EAAA1EC14577EA24839FAF2A776981CA21E39BA3C4CF1E155`.
- Website SHA-256: `ABA0EFA1227743602FDD474A817F1A6594A51215AC11C9A8B0285A502E363EAA`.
- Server preparation ZIP SHA-256: `A129E94169FCFD9A43429E94BE0A48BDF29A0894F23600C2811A5EA50AF6ADFC`.
- Сборка и упаковка завершены. Ярлык обновлён; закрепление на панели задач требует ручного действия Windows. Проверки функций не запускались; production не изменён, release gates открыты.
## Локальный кандидат 0.4.79 · 2026-11-30

- Desktop и Website переведены на единые backend-маршруты для DNS, RIPEstat IP/ASN и доменного RDAP. Запросы валидируются, кешируются; применяется общий серверный лимит запросов. Доменные записи RDAP берутся из IANA bootstrap, персональные контактные поля не возвращаются.
- Desktop/API SHA-256: `05A7CC0429491A5BA41F685E7D72450D8FB2AC473C5085D07F0AF68FBF07052E`.
- Website SHA-256: `456D0EF4C196E52332340B0C91C5D82D7893E443F5246C16106C436DB46EAD80`.
- Server preparation ZIP SHA-256: `9418617EB53800790ACC4AB2265A1918428E8701E6164205E573249CC0180E99`.
- Desktop shortcut обновлён; закрепление на панели задач осталось ручным действием Windows. Сборка прошла; функциональные проверки не запускались. Production не изменялся. Изолированная интеграционная проверка и согласование перед публикацией остаются обязательными.
# Публикация основного сайта

## Workspace profile feedback retry reset · 2026-12-12

- A new profile submit clears the previous save error before processing the retry. The Workspace client cache key is now `20261212-profile-status-clear-r1`; canonical and API-served Workspace HTML/JavaScript remain byte-identical.
- Deployed static root `/srv/astatradon/releases/site-20261212-profile-status-clear-r1/root`; `/srv/astatradon/current` resolves there. Rollback symlink `/srv/astatradon/current.rollback-profile-status-clear-r1` points to `/srv/astatradon/releases/site-20261212-profile-status-a11y-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-profile-status-clear-r1-20261212` contains the exact previous Workspace HTML, client script, and previous root path; both file checksums verified before switch.
- Live HTML SHA-256: `AC279A0939134C3E61B2E2DC72BF9CFD94279E0F954D245EC22765707139B808`; its negotiated gzip body decodes to the same bytes. The cache-versioned Workspace JavaScript returns SHA-256 `E9DC6255193449FF4D6E2D0E4C1A0764634E48DD3BAEB439575058045F8FC67B`. All 17 public route checks passed, API health is `ready`, and API/Nginx/PostgreSQL are active.
- GitHub Actions Quality run #330 passed for source commit `b8c61195f9716ae71e77610e00e8b332c21be6c8`. The refreshed candidate packages are recorded in `DEVELOPMENT_GOAL.md` and the production release record; the public release catalog and API were not changed.

## Workspace profile status accessibility · 2026-12-12

- Added polite atomic status semantics to the Workspace profile feedback paragraph so assistive technology announces save success and errors. Updated the canonical Website page and the API-served mirror; source parity and semantics are covered by `test-status-history-accessibility.cjs`.
- Deployed static root `/srv/astatradon/releases/site-20261212-profile-status-a11y-r1/root`; `/srv/astatradon/current` resolves there. Rollback symlink `/srv/astatradon/current.rollback-profile-status-a11y-r1` targets `/srv/astatradon/releases/site-20261211-ctf-support-session-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-profile-status-a11y-r1-20261212` contains the exact previous Workspace HTML and previous root path; its SHA-256 manifest verified before switch.
- Published HTML SHA-256: `AB45E883CEC36E1C23B6878AAA354448D9053B9A2D6B5DBBD358DB672A512526`. The public gzip response decodes byte-for-byte to this HTML. All 17 public route checks passed; `/health` and `/api/health` report `ready`; the API release catalog still matches the Website manifest. API, Nginx, and PostgreSQL remain active; no service restart occurred.
- Source commit `170b2d0c4b66bb019df217a91f50382a200a5f58` is pushed to the working branch; GitHub Actions Quality run #327 passed all checks.

## Support status localization r18 · 2026-12-05

- Published `/srv/astatradon/releases/site-20261205-support-status-l10n-r18/root`; active `/srv/astatradon/current` resolves there. Rollback target is preserved at `/srv/astatradon/current.rollback-support-status-l10n-r18` and `/srv/astatradon/releases/site-20261205-arsenal-guidance-r1/root`.
- Updated only `control/index.html`, `control/control.js`, and `localization/ru-RU.js`. The previous release's download parts and `/download/release.json` were preserved byte-for-byte; the manifest still points to Desktop r10e. No API binary, PostgreSQL, account data, Nginx config, or release metadata changed.
- Before switching, a mode-700 root-only recovery directory was created at `/srv/astatradon/backups/site-support-status-l10n-r18-20261205`; its full-site `site-root.tar.gz` SHA-256 is `e62e37569a6643edb250fd61d7b8a5856948ad1ff178fc47e3164fba0730c565`. `sha256sum -c SHA256SUMS`, `tar -tzf`, and `nginx -t` passed.
- The pinned SSH session verified the deployed files against the local patch SHA-256 values. Public checks passed for `/`, `/control/`, the cache-versioned Control Center script and locale, `/download/release.json`, and `/api/health`; every route returned 200, the API reports `ready`, and HSTS/CSP remain present.
- Website r18 candidate ZIP: 148,490,515 bytes, SHA-256 `176DACC46DCBAED02960CAEBD8502645D4E9F6AD235FB5F352782A0936E95875`; its 12 download parts reconstruct Desktop r16 with SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`. The public manifest intentionally remains on its previous r10e artifact pending full release acceptance. VPS free space after this site-only deployment was about 165 MB.

## Reduced motion · 2026-12-05

- Published immutable site release `/srv/astatradon/releases/site-20261205-reduced-motion-r1/root`; active symlink points there. Previous release `/srv/astatradon/releases/site-20261205-release-gate-r11/root` remains intact for rollback.
- Root-only snapshot: `/srv/astatradon/backups/site-reduced-motion-20261205T0240Z/`, containing the three previous CSS assets, SHA-256 manifest, and prior target. The manifest verified `OK` before deployment.
- Candidate archive: `AstatRadon-Website-0.5.0-20261205-motion1-candidate.zip`, 148,471,523 bytes, SHA-256 `11D40A02580D1E1A87760396AEE8283987D5FBAF255F1FEE5153B1E3991CD761`.
- Nginx config test passed before switch. Live checks passed for `/`, `/control/`, `/workspace/`, all three CSS assets (each serves `prefers-reduced-motion`), and `/api/health` (`ready`). API, database, release catalog, and user data were not changed.

## Локальный кандидат 0.4.78 · 2026-11-30

- Password Generator использует равномерную выборку символов, строгий диапазон длины 8–128 и локальный Web Crypto.
- Desktop/API SHA-256: `F4FB69FD3F19BD6756DF69812723FE0F32B9E21845A46E9D0583F3873652B843`.
- Website SHA-256: `9F58E298851636C1826A9401458778EE690EB30F7CB0CFC9DE61AE3C0226EE1F`.
- Server preparation ZIP SHA-256: `591F98D49DECEDA8C03770B6EC8285609C682D5B582F01A719E9A4E2E3A47BC1`.
- Локальная сборка завершена; functional/runtime-проверки и production-публикация не выполнялись. Ярлык обновлён; закрепление на панели задач требует ручного действия.

## Локальный кандидат 0.4.77 · 2026-11-30

- Website Arsenal Base64 добавил двустороннее преобразование UTF-8; файл и текст не передаются на backend.
- Desktop/API SHA-256: `0119299E21193B1C103010BCEF29EFD40D514310D6A2F74526FB77AE3A647673`.
- Website SHA-256: `E03F8586964D18038C841BD50945D27B3FDE5E09B8EA6A7F6BB341A34D3698C6`.
- Server preparation ZIP SHA-256: `28AADF7B01CB60926151AFF8BF0ABBBF8274940E9039E8D7823A123802E88738`.
- Локальная сборка завершена; runtime-проверки и production-публикация не выполнялись. Ярлык обновлён; закрепление на панели задач требует ручного действия.

## Локальный кандидат 0.4.76 · 2026-11-30

- Исправлен путь сборки Gateway: новый launcher компилируется из обновлённого исходника и входит в portable ZIP. 0.4.75 помечен superseded и использоваться не должен.
- Desktop/API SHA-256: `6A116FE39EF6EA9274AD9557A30A6F9C743C24E0844FD48F02201AD566BBC901`.
- Website SHA-256: `5F66F706BECDFF854BF00F6D010DFF00B1C4DA908D8B1226A48419EE6EDAE43E`.
- Server preparation ZIP SHA-256: `71EA160B2E92FA229E10B5890E6787A86B60B581C3B89936F3D5F177587A1FC3`.
- Сборка и локальная подготовка завершены; функциональные проверки и production-публикация не выполнялись. Ярлык обновлён; закрепление на панели задач остаётся ручным.


## Superseded · 0.4.75

- Не публиковать: portable-архив включил предыдущий launcher, поэтому изменение Gateway в нём отсутствует. Использовать полный согласованный набор артефактов 0.4.76.
- Desktop/API SHA-256: `B1602CF8C75C5E305F84FA7B3C16F0A5D9C3196477A3FC2D4DDFE1717014B6C3`.
- Website SHA-256: `0B03E72A1CDAFBA3C8FEC0B94285CB6D12F6961CFAD3A7A7DDE0C8E8103C0183`.
- Server preparation ZIP SHA-256: `BFC1A033B665DC127F19F651FFB3E19F67F437DF9B4524C4BBEDB48E3890AF32`.
- Локальная сборка и подготовка пакета завершены. Проверки и production-публикация не выполнялись; задача закрепить ярлык на панели задач вручную.

## Локальный кандидат 0.4.63 · 2026-11-30

- System Status выделяет будущие незакрытые записи `Maintenance` в список плановых работ; Owner может отменить план через аудируемое разрешение записи. Миграция схемы не требуется.
- Desktop/API SHA-256: `EE7EA7CCF782F34B4782FB6DB356EE5B3694D16F18EDC95F90BC9AD60C5E2E59`.
- Website SHA-256: `A205C2BA193F33C05C79DA92868733AA263557DD002297906E83BF2A4B45A386`.
- Server preparation ZIP SHA-256: `D104BB4DC44F6554868604E4A79F20126314876CADA6AEFC69F6E02C2E74B48B`.
- Локальный кандидат; проверки и публикация не выполнялись.

## Локальный кандидат 0.4.62 · 2026-11-30

- В Desktop и RDAP выровнена классификация публичных адресов: глобальный IPv6 unicast без scope ID, исключение специальных диапазонов IANA и IPv4 `192.88.99.0/24`.
- Desktop/API SHA-256: `BA49707331072501C9040C5BC627D940913F17AAB9850B84056A5B074FCFCA8D`.
- Website SHA-256: `C2309DBBA8A8A1D879B3B9A537710E8E4BDC444581753220CF43E87264BF549C`.
- Server preparation ZIP SHA-256: `23F6F47F54645B65CFAAD77936ACAF7AA4E8443AF7E977D7FC63E8024A2DD67A`.
- Кандидат локальный. Проверки и публикация не выполнялись.

## Локальный кандидат 0.4.61 · 2026-11-30

- В веб-инструменте RIPEstat IPv6 literal парсится, а не проходит по первому символу: исключены non-global, documentation, benchmarking, Teredo, 6to4 и special-purpose ranges. API RDAP дополнительно запрещает `3fff::/20`.
- Desktop/API SHA-256: `4DA6BCADB387856ECC648C404954A522CABB75A456D070E4F210DB94D07E2F47`.
- Website SHA-256: `B4770F8130C231A39E2B7884477E57EF3AE7F65C653F4CDED0BA1F90FA7F6829`.
- Server preparation ZIP SHA-256: `FDE11E46C38FAF03D2CDFCCF89EC7C18A54DCAB3B8A59D60B272594A0CF04F6B`.
- Кандидаты локальные; функциональные тесты, runtime проверка и публикация не выполнялись.

## Локальный кандидат 0.4.60 · 2026-11-30

- Ужесточена проверка HTTPS URL IANA RDAP bootstrap и перенаправлений: запрещены userinfo, query и fragment; redirect разрешён только к HTTPS-хостам, перечисленным в выбранном IANA bootstrap.
- Desktop/API SHA-256: `F549877F1F0F1FFAC82879D17D2BF4709173ABF7002DD7CBE199593E5B4D9235`.
- Website SHA-256: `701C1A0CD50B476D41E0D23115C0306CF2705E425CD71F29B5F78DAD60C9F8EC`.
- Server preparation ZIP SHA-256: `855912C26B5BE8A53F5CA086447BEE1E8979500E2BEB467AC75A3CA39BCFA30D`.
- Локальные кандидаты подготовлены; integration/runtime проверки и публикация не выполнялись. Перед VPS обновлением нужны изолированная проверка, свежая резервная копия и отдельное согласование.

## Локальный кандидат 0.4.59 · 2026-11-29

- Добавлен явный consent-gated запрос страны регистрации публичного IP через IANA bootstrap и authoritative RIR RDAP. Карта использует точку Natural Earth для кода страны и сообщает, что это страна регистрации, а не точное место сервера или оператора угроз.
- Desktop/API SHA-256: `607929F17181BAEBB41338CD6D5E406F57BD7E3DC165E9249375A56F6FF3B0C1`.
- Website SHA-256: `BC8368DF160715DF84E5322E7FD6B4292DE9522D5316E3F30ED98B86D39AA76E`.
- Server preparation ZIP SHA-256: `5773F29573BBA717063E577B387122D04243871EAD867C5107A3BCC855D3686F`.
- Локальный кандидат; API runtime и consent flow не проверялись, production не изменялся.

## Локальный кандидат 0.4.58 · 2026-11-29

- Добавлены Natural Earth basemap, controls масштаба и доступная панель геонаблюдений; координаты отображаются только при наличии bounded lat/lon и HTTPS provenance от источника. Текущие CISA KEV, NIST NVD, URLhaus и ThreatFox геоданные не возвращают, поэтому маркеры не выдумываются.
- Desktop/API SHA-256: `7393F78A38FF614DAAB6846659744C367CAE7FE1C3EFEFE44FDBDB90C7B5D82E`.
- Website SHA-256: `1AEB51472083D6BBB8E6C55958D648DCED705AEA4979230BAADB41B34332F090`.
- Server preparation ZIP SHA-256: `2241F2F9C1C6699D58B3A4666EC2036B1F1FA559C0D24B6B6492C02985B6DCBA`.
- Локальный кандидат; тесты/экран не использовались. Production не изменялся.

## Локальный кандидат 0.4.57 · 2026-11-29

- Статичный homepage preview заменён интерактивными демонстрационными разделами; локальный Arsenal пример выполняет JSON, SHA-256, Base64 и разбор URL без сетевой передачи.
- Desktop/API SHA-256: `906AB624A8EDC15E3072653769F1DDD2A59FD98636A8F43C3D7891795C85DC72`.
- Website SHA-256: `A0A59202B21944C88BF2C51D9883C746927AB5BEC030675CA10975C6FA70D26D`.
- Server preparation ZIP SHA-256: `85D60A191F9CC0C763ED96A2F405BA3FAC927F0B01F9AB3A3C45379BAA608D50`.
- Local-only release candidate; tests/screens and production deployment were not performed.

## Локальный кандидат 0.4.56 · 2026-11-29

- В каталоге Achievements созданы отдельные технологические SVG-значки для каждой из десяти наград серверного каталога; сохранены форма шестиугольника, цвет редкости и доступные подписи.
- Desktop/API SHA-256: `F7BD1ADA0A6F59DFAA7E1C934861778BD9B5FAE57C33682AA7FF1E41C45D89B8`.
- Website SHA-256: `C1FC6893EA3FF9F64DD01BC6C1ABC72C1FB88A19F565C4FF77ABB0F1409888B2`.
- Server preparation ZIP SHA-256: `D65C678D8E0C5AC6764CEBD9F1D717F51B7CEEED9E237D2BF0F70950B9061149`.
- Кандидаты локальные; production не изменялся, тесты/экран не использовались.

## Локальный кандидат 0.4.55 · 2026-11-29

- Редактор ASTAT Identity в Desktop переведён на одно нативное окно с отдельными настройками видимости полей; username и ASTAT ID остаются неизменяемыми.
- Desktop/API SHA-256: `C203ABBABEF172B910E6981D5E121713AF59C89B3FF64B981561FE0C4CF4E5F9`.
- Website SHA-256: `141226BAE79D7BE119EE8F9A5CA317F156E4E168EEE58625F17F9FBDE4DAD9D5`.
- Server preparation ZIP SHA-256: `859FC7A36CB8B57EDA85FFE331E2487D9800DBA5B6F7BE4003E2715809A10252`.
- Локальные кандидаты; GUI/тесты не запускались, VPS не менялся. Перед публикацией требуются отдельные проверки и согласование.

## Локальный кандидат 0.4.54 · 2026-11-29

- В нативном Forum автора темы и каждого ответа можно открыть в ASTAT Identity по нажатию username; ASTAT ID виден рядом с именем.
- Desktop/API SHA-256: `53C45450F6E496ADEB2F5849429BE84C3675A2C0C3E8CFDD9D9D27D529C2406C`.
- Website SHA-256: `76487DB2728F9FC9BAAC41EF93F977F0823CB9E42AEC9A9D51B440D293ED8EE8`.
- Server preparation ZIP SHA-256: `11DE26F95ED004D93A2C5582AEF6EC988A41A9BDF3C154E9C7150EC4F5A0E651`.
- Пакет подготовки локальный. Тесты/GUI не выполнялись; VPS только осмотрен по SSH, без изменений. Требуются изолированная интеграция, свежий проверенный backup и отдельное согласование.

## Локальный кандидат 0.4.53 · 2026-11-29

- Website Releases проверяет локальный выбранный файл по опубликованным размеру и SHA-256; файл не загружается. Браузерная проверка ограничена 256 МиБ и не подтверждает подпись издателя.
- Desktop/API SHA-256: `D95C93742D49458DF6E461A7C92CF293E7A699EFD18BF05C63BFFEB678C8AC66`.
- Website SHA-256: `816951522AEC0A1636D288C07B05C1AD030D2142804983A01128276220B41479`.
- Server preparation ZIP SHA-256: `BA99EDB81FDF1DF91407851A034E80D24A0DFB6B4DE4A731FDF6BCC809BB69A3`.
- Read-only SSH snapshot и состояние исторических backup-каталогов записаны в `docs/PRODUCTION_RELEASE_0.4.53.md`. Production не менялся. Перед развертыванием обязательны свежая проверенная резервная копия, изолированная интеграционная проверка и отдельное подтверждение владельца.

Владелец разрешил выкладывать изменения главного сайта на VPS после проверки и создания точки отката. Секреты и PPK-файл не хранить в репозитории.

## Текущая схема

- Домен: `astatradon.online` и `www.astatradon.online`.
- Nginx serving root: `/srv/astatradon/current`.
- Каждый релиз хранится отдельно в `/srv/astatradon/releases/`.
- Текущий сайт: `/srv/astatradon/releases/site-20261129-control`.
- Предыдущий сайт: `/srv/astatradon/releases/site-20261128-231322`.
- Резервная копия конфигурации до переключения на стабильный root: `/srv/astatradon/backups/astatradon.online.nginx-before-download-update`.
- Backup перед Control Center: `/srv/astatradon/backups/control-before-20261129/` (старый Nginx config и target симлинка).
- Защищённый backup PostgreSQL: `/srv/astatradon/backups/control-before-20261129/astatradon_accounts.dump` (root-only).
- Текущий API: `/opt/astatradon/releases/api-20261129-control`, стабильная ссылка `/opt/astatradon/current`.
- PostgreSQL 18 работает локально на VPS; API запускается как `astatradon-api.service` на `127.0.0.1:7043`.
- Секреты хранятся только в `/etc/astatradon/api.env` с правами root-only.
- База `astatradon_accounts` содержит аккаунт `_RoMaNtIk_` с ролью Owner и ASTAT ID `1`; сессии с компьютера разработчика не переносились.

## Проверка сайта перед выкладкой

1. Собрать `sites/astatradon/src` в отдельный новый каталог `sites/astatradon/dist`.
2. Для ZIP-пакета пересчитать SHA-256 и размер, затем проверить последовательную сборку частей. Не подменять контрольную сумму ожидаемым значением без проверки.
3. Перед публикацией проверить главную, CSS, JavaScript, логотип, манифест и каждый chunk через HTTPS.
4. На VPS создать новый неизменяемый каталог релиза, загрузить его и проверить SHA-256 всех частей.
5. До переключения сохранить каталог текущего релиза и конфигурацию Nginx.
6. Переключать только символьную ссылку `/srv/astatradon/current` через `current.next` и атомарный `mv -T`.
7. Проверить внешние HTTPS URL и начать откат, если любая проверка не прошла.

## Откат сайта

```bash
ln -s /srv/astatradon/releases/site-20261128-231322 /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
curl -fsS https://astatradon.online/ -o /dev/null
```

## Проверка опубликованной панели

- `https://astatradon.online/control/` отдаёт страницу панели.
- `/api/health` возвращает `status: ready` от API и PostgreSQL.
- `/account/admin/overview` без авторизации возвращает HTTP 401.
- Сервис и логи: `systemctl status astatradon-api`, `journalctl -u astatradon-api`.
- PostgreSQL слушает только локально; API не опубликован отдельным внешним портом.

Владелец изменил UpCloud Public Firewall: входящее правило по умолчанию теперь Accept, исходящее правило по умолчанию Accept, специальная блокировка TCP/25 сохранена. UFW на VPS остаётся включён с default deny для входящих и разрешениями только 22/80/443. Gmail TLS/auth успешно проверены на 587 и 465; публичная health-проверка API отвечает `ready`. Сквозная регистрация тестового пользователя на уникальный plus-alias Gmail вернула HTTP 202 после успешной отправки письма сервером. Временная запись теста удалена из PostgreSQL; получение письма в почтовом ящике независимо не проверялось. SMTP-секрет хранится только в `/etc/astatradon/api.env` и не выводится/не коммитится.

## Откат API и панели

Вернуть старый статический сайт, который не содержит Control Center:

```bash
cp -a /srv/astatradon/backups/control-before-20261129/nginx-site.conf /etc/nginx/sites-available/astatradon.online
nginx -t && systemctl reload nginx
ln -sfn /srv/astatradon/releases/site-20261129-download /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
```

API можно остановить командой `systemctl disable --now astatradon-api`. Секретный env-файл и базу не удалять при откате сайта.

## Local intelligence release candidate

- Portable Beta candidate: `artifacts/AstatRadon-0.4.30-win-x64.zip`.
- Preserved static release candidate: `artifacts/AstatRadon-Website-0.4.30-candidate.zip`.
- The candidate overlays `sites/astatradon/src` on the local `dist` snapshot while retaining the existing `/control/` and `/workspace/` routes; it does not alter `dist`.
- Production has not been switched. The current Nginx configuration does not proxy `/intel/`, `/forum/topics`, `/rank/`, `/academy/complete`, `/academy/ctf/`, `/releases`, `/roadmap/items`, `/status/incidents`, `/status/health`, `/status/health/history`, or `/support/tickets`; apply `docs/nginx/astatradon-api-routes.conf` to the TLS server block along with the matching API release before publishing.
- Existing `/srv/astatradon/current` is `site-20261129-017`, and `/opt/astatradon/current` is `api-20261129-community`. Keep these targets and the existing Control Center/Community routes available for rollback.

## Подготовка локального релиза 0.4.41 · 2026-11-29

- Собран пакет подготовки `artifacts/AstatRadon-Server-Release-0.4.41-preparation.zip`, SHA-256 `8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285`.
- В распакованной папке лежат новый API publish output, сайт-кандидат 0.4.41, candidate Nginx routes и `release-manifest.json` с per-file SHA-256. Секреты и дамп БД не включаются; упаковщик отказывается добавлять PPK/PEM/ключи/дампы и файлы с именами credential/secret/token.
- Добавлен отдельный proxy route `/profiles/` для privacy-aware публичных профилей. Перед включением вставить candidate routes в существующий TLS server block, предварительно сверив каждое совпадающее `location` с активной конфигурацией.
- Этот пакет подготовлен локально. Production VPS, Nginx, API и PostgreSQL не подключались и не изменялись. Сначала нужна изолированная миграция/API проверка, root-only backup текущего сайта/API/Nginx/PostgreSQL, план отката и отдельное подтверждение владельца на production переключение.

- Bundle содержит также DEPLOYMENT-GUIDE.md с capture-at-deploy backup/rollback-процедурой. Финальный SHA-256 после включения runbook: 8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285.


- release-manifest.json перечисляет SHA-256 и размеры всех файлов API и сайта, а также SHA-256 Nginx snippet. Финальный bundle SHA-256: 8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285.



## Локальный кандидат Control Center 0.4.42

- Добавлена отдельная очередь Moderation для ролей Moderator+, без email/UUID в списке; сервер повторно проверяет права и audit-логирует действия.
- Nginx candidate includes exact route /account/admin/moderation/queue. Подготовительный bundle: rtifacts/AstatRadon-Server-Release-0.4.42-preparation.zip, SHA-256 8645357AED74453C4279D5CB912A860A9298AC1C1339080F5F179DE9A5DE11F4.
- Candidate remains local. Production was not contacted or updated.

## Локальный кандидат 0.4.43 · 2026-11-29

- Native Desktop queue Moderation is backed by the existing `/account/admin/moderation/queue` API and opens the current permission-checked moderation controls by ASTAT ID.
- Desktop/API archive SHA-256: `F5EA671A803D0EDBC8EC86110EFDDC2DED8F7D79D1148E5FB8D3E84F9DE52A88`.
- Website candidate SHA-256: `F08C57429645A925C5EC2BFF08724E84A33B89EF977525F2A817D65181645C6F`.
- Server preparation ZIP: `artifacts/AstatRadon-Server-Release-0.4.43-preparation.zip`, SHA-256 `840C0855F3D263EDFC77B987233B8D63796F09C70784A033989D028D0AEE647B`.
- All artifacts are local candidates. Automated tests and screen interaction were not used; production was not contacted or modified. Isolated API/schema verification and explicit release approval are still required before deployment.


## Локальный кандидат 0.4.45 · 2026-11-29

- Desktop Nexus получает авторизованные SSE invalidation-события по каналам; ответ содержит только ID сообщений. История перечитывается из API, есть переподключение и 30-секундный fallback.
- Desktop/API archive SHA-256: `0D1DF2B6B6D5DF02D94F6FE123C0FF2AA30AB76EB454956FEC937F61BFEDD130`.
- Website candidate SHA-256: `57BA69F0B0C81CB97C889491FB60B0BBF76A4AA16F98B57E3F8476DB1226ED0C`.
- Server preparation ZIP SHA-256: `662AB32BD8492602EB3B43FE729DCC575A4C3BA7B5236B7DB606D400622F111D`.
- Пакет локальный; production не подключался и не обновлялся. Тесты/экран не использовались.


## Локальный кандидат 0.4.46 · 2026-11-29

- SSE Nexus перепроверяет действительность сессии и доступ к каналу перед отправкой событий и keepalive; прекращает поток после отзыва сессии или прав.
- Desktop/API SHA-256: `B2A9F0D282E548E4DFB4EA950D778C0677054511E099CF59AA13A1CD5D10998E`.
- Website candidate SHA-256: `9F57D8EB149F8A5CCC441B52A12241D52CD3B56FAA33CD9851B8C559743A4E72`.
- Server preparation ZIP SHA-256: `92BAC34E67D9FA81B8793A5DCC482592866EFBD6AA459252E0B44ACD45A1CC37`.
- Только локальные кандидаты; тесты/экран и production не использовались.

## Локальный кандидат 0.4.48 · 2026-11-29

- Website Nexus теперь подписан на тот же авторизованный SSE-поток, что и Desktop; быстрые события объединяются перед перечитыванием истории из общего API.
- Desktop/API SHA-256: `9E1021DA9D909BAC60ECB7F82A6397522C310146A0EC7875561D939CC1D1266B`.
- Website SHA-256: `8DC610485546B2F0CED44C251C2BE32B40941218E28E3927CD65243F6B4C52F8`.
- Server preparation ZIP SHA-256: `5A525467509375A524376C57644E95FABF22AC1194A9AB0E0013EC12072BCFD1`.
- Локальные кандидаты; тесты, экран и production не использовались.

## Локальный кандидат 0.4.49 · 2026-11-29

- Desktop Releases выводит фактическую версию из assembly metadata; сборщик проставляет номер кандидата в Desktop и API. Metadata DLL подтверждает `0.4.49.0`.
- Desktop/API SHA-256: `87FA69AEABD4EC53D24FB1F3333BA0FF10BC5A1D349C5967303BCECAA6D5B2FF`.
- Website SHA-256: `CBA65070147993E95990607AFE22D16D50AA9822BF3F89A5B5FC0D9EF84F0CF1`.
- Server preparation ZIP SHA-256: `93C739759C55528CF56779C6111A7BDC92A3148BD864D24DF48516AE8438131A`.
- Локальные кандидаты; тесты/экран и production не использовались.

## Локальный кандидат 0.4.50 · 2026-11-29

- User-Agent внешних публичных источников использует текущую версию Desktop/API из assembly metadata вместо устаревших констант.
- Desktop/API SHA-256: `699599A28F9541C2756AB344F5FC164BF262D6A524A99E6D11A6C8265703C4CA`.
- Website SHA-256: `CD539C0F2D0EBD56145A4472EC243D1FD1F07DDD4CCF9E8B1718975383377E6E`.
- Server preparation ZIP SHA-256: `8217E842BEA8FF088069E601F979507B6F940B4E3F255A9BF0015B6AD5F09573`.
- Локальные кандидаты; тесты/экран и production не использовались.

## Локальный кандидат 0.4.51 · 2026-11-29

- Website Nexus перечитывает историю текущего канала раз в 30 секунд, пока чат открыт; SSE остаётся немедленным каналом обновления. Таймер отключается при выходе из учётной записи.
- Desktop/API SHA-256: `C4F3535BFC09DB295560481E743822D39D0431F5BD4193AC1AB2D5AA12C2A8A5`.
- Website SHA-256: `044AF6E7CE5EBF10BB40052C76F90B920A8FB4C65630CADF09AEE386F4C0685D`.
- Server preparation ZIP SHA-256: `B95BF9503568585083ECE4F5E3711CDCBC0E35375ADADA3A1F67263F3059ABA3`.
- Локальные кандидаты; тесты/экран и production не использовались.

## Локальный кандидат 0.4.47 · 2026-11-29

- Веб-сообщество подписано на тот же авторизованный SSE-поток Nexus, что и Desktop; использует существующий API обновления короткоживущей сессии.
- Desktop/API SHA-256: `BDC026586C5540234FF11FA2B86595C020811A9C839E1863BC75CF46D4C3FCDE`.
- Website SHA-256: `28EC638B9A2598B88EB107E1FE0149808088280D37855C45CFF103090499B383`.
- Server preparation ZIP SHA-256: `FA04B164A0645B72F81D860CE9105557421EE99BCB6FC0BE35775D72334EEE66`.
- Локальные кандидаты; production не изменялся.

## Workspace Case Manager · 2026-12-05

- Активный сайт переключён на `/srv/astatradon/releases/site-20261205-case-manager-r1/root`; сохранён rollback symlink на `/srv/astatradon/releases/site-20261205-ctf-localization-r21/root`.
- Изменены только `workspace/index.html`, `workspace/investigation-tools.js` и `workspace/investigation-tools-ui.js`. Старые версии этих трёх файлов и прежняя цель `current` сохранены в root-only снимке `/srv/astatradon/backups/site-case-manager-r1-20261205`; все четыре записи проверены через `sha256sum -c SHA256SUMS`.
- Новый root создан hard-link-клоном прежнего релиза, поэтому занятое место увеличилось только на копии трёх файлов и снимок; старые файлы, архивы, API, БД и пользовательские данные не удалялись. `nginx -t` прошёл.
- После переключения внешние HTTPS-проверки дали HTTP 200 для главной, Workspace, двух обновлённых JS-ресурсов, download manifest и `/api/health`; API вернул `ready`. HSTS и CSP присутствуют. Старый download manifest и Desktop r10e оставлены без изменений.
- Website-кандидат: `artifacts/candidates/AstatRadon-Website-0.5.0-case-manager-r1-candidate.zip`, SHA-256 `D0DF91E24F2D1E3124286C39B5524A55FD76F7AC45B33AB95990ABE559554D3D`. Его 12 частей восстанавливают Desktop r27 (149,048,727 bytes; SHA-256 `D3CA6918169C03EB9BB80594A02097047A5962055B444DD1753EB98A64E42762`). На VPS после публикации осталось 106,648 KiB свободно.

## Workspace локальные данные · уточнение приватности · 2026-12-05

- В Workspace явно указано, что browser-local дела, заметки и JSON-резервные копии не зашифрованы; интерфейс рекомендует не сохранять секреты. Изменены только `workspace/index.html` и `workspace/investigation-tools-ui.js`.
- Опубликован `/srv/astatradon/releases/site-20261205-case-manager-r2/root`; rollback-цель r1 и root-only снимок `/srv/astatradon/backups/site-case-manager-r2-20261205` сохранены. `nginx -t` и все записи снимка прошли проверку.
- Внешние проверки `/`, `/workspace/`, версии JS r2, `/download/release.json` и `/api/health` вернули HTTP 200; privacy disclosure виден в выдаваемом UI script, API сообщает `ready`, CSP и HSTS присутствуют. VPS свободно 106,440 KiB.
- Кандидат r2: `artifacts/candidates/AstatRadon-Website-0.5.0-case-manager-r2-candidate.zip`, 148,506,359 bytes, SHA-256 `4AFA74493B49CC4B24FD823B372B3DC50DFD9F7A9D780E3CBE5E72B0CBD30C77`; 12 Desktop частей сохраняют точную пару r27.

## Понятные ошибки Workspace и локализация публичных проверок · 2026-12-05

- Опубликованы обновлённые `workspace/workspace.js`, `localization/ru-RU.js` и 14 HTML-ссылок с cache-busting; на `/map/` обновлена только ссылка локализации.
- Перед изменением создан root-only снимок файлов `/srv/astatradon/backups/site-api-errors-r1-before-20261205/site-assets-before.tar`; исходные SHA-256 сохранены рядом в `original.sha256`. Payload проверен по manifest, развёрнутые файлы — повторно по SHA-256.
- HTTPS-проверки главной, Workspace, карты, локализации, Workspace JS и `/api/health` вернули HTTP 200. API health отвечает; службы API, Nginx и PostgreSQL не перезапускались.
- Исправлены русские сообщения для allowlisted ошибок валидации. Неизвестные ошибки остаются общими и не показывают детали backend.
- Остаток диска VPS после публикации: около 103 MiB; API и Desktop 0.5.0 не менялись.

## 2026-12-05 · Public CTF catalog synchronization

- Published the current five-tier `academy/ctf.json` catalog to the active Website. Production previously exposed only three of the five challenges even though the shared API already recognizes and grades all five IDs.
- The live file was atomically replaced after saving the prior JSON and SHA-256 manifest in root-only backup `/srv/astatradon/backups/academy-ctf-r1-20261205`. Backup verification passed. Public HTTPS returned 200 and all five challenge IDs; `/api/health` returned `ready`.
- `test-ctf-five-tiers.cjs` passed. The full 19-script Website suite had one unrelated stale assertion in `test-arsenal-help.cjs` (expects a prior Workspace cache key); the other 18 passed. No API, Desktop package, database, or account data changed.

## 2026-12-05 · Website cache-busting regression guard

- Updated `test-arsenal-help.cjs` to assert that the Workspace script URL carries a cache-busting version, without pinning the test to a superseded release tag.
- Re-ran the complete Website regression suite: all 19 scripts passed. This changes test brittleness only; live site assets remain unchanged.

## Website keyboard focus visibility · 2026-12-06

- Published `/srv/astatradon/releases/site-20261206-keyboard-focus-r1/root` using a hard-link clone of the prior active release and replaced only the two page entry points and two CSS files. The atomic `/srv/astatradon/current` switch is backed by `/srv/astatradon/current.rollback-keyboard-focus-r1`.
- Root-only snapshot `/srv/astatradon/backups/site-keyboard-focus-r1-20261206` contains the previous target, four previous assets, and Nginx site config; `sha256sum -c SHA256SUMS` passed before switching. `nginx -t` passed; Nginx was not reloaded because configuration did not change.
- HTTPS checks for home, Workspace, Control Center, both versioned CSS assets, release endpoints and API health returned HTTP 200; API health is `ready`. CSP and HSTS remain present. API binaries, database, release metadata and user records were unchanged.
- Website keyboard focus update bundle is 15,492 bytes, SHA-256 `762D3BA4C9A1C3C65F26C15DD211863A61A95A793AFAC4CC2E2FD0F8AC80776D`. UI visual review was not possible because the screen-control service timed out during initialization.
## Arsenal Tools Russian localization r1 · 2026-12-06

- Translated the public `/tools/` navigation, local-first eyebrow, and all 15 tool option labels. Stable tool values and deep-link routing remain unchanged; `tools.js` uses cache key `20261206-tools-localization-r1`.
- Published immutable release `/srv/astatradon/releases/site-20261206-tools-localization-r1/root`; `/srv/astatradon/current` resolves there. Previous release preserved at `/srv/astatradon/current.rollback-tools-localization-r1`.
- Root-only snapshot `/srv/astatradon/backups/site-tools-localization-r1-20261206` contains the previous HTML, target path, and verified SHA-256 manifest. `nginx -t` passed before switching.
- All 21 Website regression scripts passed. Live `/`, `/tools/`, cache-versioned `tools.js`, and `/api/health` returned HTTP 200; API reports `ready`; HSTS and CSP remain present. Published HTML SHA-256: `417B03D9B1BF9F6D316E640E746F214CE5FFD1073D3B59F9C84B4E4F650BB8D9`.


## Delegated News and Academy permissions · 2026-12-06

- Active site: `/srv/astatradon/releases/site-20261206-role-capabilities-r1/root`; active API: `/opt/astatradon/releases/api-20261206-role-capabilities-r1`.
- Previous immutable rollback targets remain at `/srv/astatradon/releases/site-20261206-tools-localization-r1/root` and `/opt/astatradon/releases/api-20261205-device-revoke`.
- Before switching, root-only snapshot `/srv/astatradon/backups/role-capabilities-r1-20261206` captured the four previous site HTML/JS files, previous API/Core assemblies, prior target paths, and a verified `SHA256SUMS` manifest. The new releases were hardlink-cloned from the old immutable releases and only the changed files were replaced.
- Updated source SHA-256: Control Center JS `39A2F385C694A1E8A1D4E94C6DC4260D2685E7CD7EE5BA536F5338C03A2ECB28`; Control Center HTML `F9A34CB0EBE904045DCC276BFD6046F72AA5ED585E67DFFBF0B84122C6F9D8D3`; Workspace JS `3BE841F0166D00C4CDEF9494D772F1B4B915D01D948F03F4884117B496D3C396`; Workspace HTML `9012AD27CDFB20E782A4E8BDFD69C1B7152A43D426C998E38F20E7D779A4EA3C`. Server DLL `EEC8A0F96A1AB854F78D88591436E553EE67A07D42B4E40084F76B39511B5E5C`; Core DLL `4DBF5926B06D44730BF59446C3FB77299872F73C24675AD4898F46ABFCF12B3C`.
- `nginx -t` passed. Live HTTPS checks: `/`, `/control/`, `/workspace/`, and both cache-versioned JS URLs returned 200; `/api/health` returned `ready`. No database schema, data, environment file, Nginx config, release manifest, or Desktop download was changed. Free space after publication: about 131 MiB.

## Academy progress lookup visibility · 2026-12-06

- Active site `/srv/astatradon/releases/site-20261206-role-capabilities-r2/root`; API remains `/opt/astatradon/releases/api-20261206-role-capabilities-r1`.
- The new site release was hardlink-cloned from the r1 site. Only `control/control.js`, its gzip/Brotli representations, and `control/index.html` were replaced. Root-only snapshot `/srv/astatradon/backups/site-role-capabilities-r2-20261206` contains the preceding four files and a verified SHA-256 manifest. Immediate rollback target: `/srv/astatradon/releases/site-20261206-role-capabilities-r1/root`.
- Updated Control Center JS SHA-256 `16F81A752E4032C4B081FA23E88789D610759B02A7FAA7ECF0BD1425C4713E7A`; HTML SHA-256 `9858165D27BB442309EE0D9B1AD130C9A61F8952CDF0FBE19E4A299D5A27E71A`. Cache key: `20261206-role-capabilities-r2`.
- Nginx syntax passed. Homepage, Control Center, Workspace, versioned Control Center script, and API health returned 200; API reports `ready`. No API restart, database change, download-manifest change, or Desktop package change was made in this follow-up.

## Control Center Russian copy · 2026-12-06

- Published immutable site release `/srv/astatradon/releases/site-20261206-control-copy-r1/root`; `/srv/astatradon/current.rollback-control-copy-r1` points to the prior `site-20261206-role-capabilities-r2/root` release. Snapshot `/srv/astatradon/backups/site-control-copy-r1-20261206` contains the exact previous Control Center entry page and locale resource with a passing SHA-256 manifest.
- Only `control/index.html` and `localization/ru-RU.js` were replaced in a hardlink clone. Source SHA-256 values: `3C171280B2659A76A2F754C5F59C8E8DB6A1514F8982C10E53C52DB6277E6A2C` and `19574AC5A9B2F08B400374C2BF2D155D5FF7978E490BF474E059435973C75376`. No API process, database, Nginx config, or account data changed.
- Live HTTPS checks returned 200 for `/`, `/control/`, `/workspace/`, the cache-busted locale resource, and `/api/health`; API state is `ready`. Live locale bytes match the source SHA-256. Nginx syntax passed before the switch; no reload was needed. About 135 MB remained free on `/`.
- The public `/api/releases` entry and `/download/release.json` still agree on the accepted 0.5.0 Beta r10e archive: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. Newer Desktop candidates remain unpublished pending paired 0.5.0 release acceptance.

## Public-page Russian copy · 2026-12-06

- Published `/srv/astatradon/releases/site-20261206-public-copy-r1/root`; `/srv/astatradon/current.rollback-public-copy-r1` points to the prior `site-20261206-control-copy-r1/root`. Root-only snapshot `/srv/astatradon/backups/site-public-copy-r1-20261206` contains the exact previous 15 page entry files and locale resource; all entries passed `sha256sum -c` before switch.
- The immutable release is a hardlink clone; only 15 `index.html` entry files and `localization/ru-RU.js` were replaced. All use locale cache key `20261206-public-copy-r1`. Active API, account database, Nginx configuration, and user data were unchanged. Nginx syntax passed and no reload was needed.
- HTTPS returned 200 for all 15 page routes. Served locale SHA-256 matches source `B69588E3CBFDADB0169CC41939E5D99920329A2CA362A97A186811C52346F123`. API health is `ready`; `/api/releases` and `/download/release.json` agree on the accepted 0.5.0 Beta r10e size and SHA-256. Approximately 134 MB remained free on `/`.
- All 21 Website regressions passed, including a new inventory guard for mixed Russian/English copy. Website candidate `AstatRadon-Website-0.5.0-public-copy-r1-candidate.zip` SHA-256: `7A05EBB7ED77AA8E4E9BE23A27D46C33084612AD5737718FDBDE762679CF0939`; its download chunks reconstruct the already accepted Desktop package unchanged.

## Website r40 logout-to-Gateway candidate · 2026-12-06

- Published Website candidate r40 to `/srv/astatradon/releases/site-20261206-0.5.0-r40-logout-gateway-r1/root`; `/srv/astatradon/current` resolves to this immutable release. Rollback target remains `/srv/astatradon/releases/site-20261206-r33-auth-clear-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-r40-logout-gateway-20261206T195615Z` holds the prior active-site SHA-256 manifest and Nginx configuration snapshot. All 72 candidate site files passed `sha256sum -c`; the 15 uploaded delta files also matched their local hashes before assembly. `nginx -t` passed before and after the atomic symlink switch.
- Live checks: homepage HTTP 200; `/api/health` reports `ready`; `/download/release.json` reports 0.5.0 and Desktop r40 SHA-256 `ADCECCE5A635EAE362245680A6C3E88569016EABDA82FE8648170572711B47AD`; all 12 advertised chunks return HTTP 200 with expected Content-Length. HSTS and CSP remain present.
- This deploy updates static Website assets/download files only. API binaries, PostgreSQL, account data, Nginx configuration, and the API's independent `/api/releases` catalog were not changed. GUI acceptance remains pending until the user returns and authorizes screen use.

## Release catalog alignment r41 · 2026-12-06

- Active root is `/srv/astatradon/releases/site-20261206-0.5.0-r41-release-catalog-align-r1/root`. It retains the r40 Website pages while restoring `download/release.json` and all 12 download parts to the API-listed Beta r10e package. The r40 root remains intact; no API/DB changes were made.
- Before switching, root-only snapshot `/srv/astatradon/backups/site-r41-release-catalog-20261206` captured the 13 replaced r40 download files and their SHA-256 manifest. The restored files passed SHA-256 verification against the immutable prior site; all 72 files remain present. `nginx -t` passed before the atomic symlink switch.
- Live checks confirm homepage 200, API health `ready`, and exact static-manifest/API-catalog agreement on version, archive size, and SHA-256. All 12 chunks return 200 with expected Content-Length. GUI acceptance remains pending.

## Workspace tools r42 · 2026-12-06

- Published only `workspace/index.html` and `workspace/workspace.js` in immutable root `/srv/astatradon/releases/site-20261206-0.5.0-r42-workspace-tools-r1/root`, cloned from r41. Root-only snapshot `/srv/astatradon/backups/site-r42-workspace-tools-20261206` contains both prior files and a verified SHA-256 manifest; the r41 release remains intact for rollback. `nginx -t` passed before and after the atomic switch.
- URL Encoder and local IOC Lookup now have real handlers; neither sends input to a network source. The UI states its limits and both handlers bound input to 1 MiB. All 34 Workspace tools advertised as Ready are backed by handlers.
- All 23 Website regression scripts passed before publication. Live `/workspace/` and its cache-versioned JS returned 200; served JS SHA-256 matches the candidate. API health is `ready`, the public release manifest remains aligned with API Beta r10e, and HSTS/CSP are present. API binaries, PostgreSQL, account data, and release payload were unchanged.

## Workspace Russian catalog labels r43 · 2026-12-06

- Published `workspace/index.html` and `workspace/workspace.js` to immutable root `/srv/astatradon/releases/site-20261206-0.5.0-r43-russian-workspace-r1/root`, cloned from r42 with hard links for unchanged files. The root-only snapshot `/srv/astatradon/backups/site-r43-russian-workspace-20261206` contains both exact prior files and a verified SHA-256 manifest. Rollback symlink: `/srv/astatradon/current.rollback-r43-russian-workspace` → r42.
- All eight category names and 51 tool names now have Russian display labels. Stable internal tool/category keys remain unchanged; search matches both Russian and English labels. The API-served copies exactly match canonical Website source.
- All 23 Website regression scripts passed; JavaScript syntax and `git diff --check` passed. Live `/workspace/` and its cache-versioned script returned HTTP 200; served JavaScript SHA-256 `D82DB9D8FA51840AAC144B2833B57E947A4CB42284B0915ACDC202821A93F356` matches local source. API health is `ready`; HSTS/CSP remain present; `nginx -t` passed before and after the switch.
- API binaries, PostgreSQL, account data, Nginx configuration, release catalog, and downloadable packages were unchanged. Visual GUI acceptance remains pending while screen use is paused.
## Выбор приоритета Support · production r1 · 2026-12-06

- Активные immutable roots: Website `/srv/astatradon/releases/site-20261206-support-priority-r1/root`; API `/opt/astatradon/releases/api-20261206-support-priority-r1`. Rollback: `/srv/astatradon/current.rollback-support-priority-20261206-r1` → предыдущий r43 и `/opt/astatradon/current.rollback-support-priority-20261206-r1` → `api-20261206-role-capabilities-r1`.
- Hardlink-клон сайта изменил только `support/index.html` и `support/support.js`; все остальные Website-файлы совпадают с r43, включая `download/release.json`. Live SHA-256 Support HTML `41E7AE2EC3EFD403D066B5C5EA1D174CA23288400244F97CEA5E9F814624D0DA`; JS `A2258B75D53BE6785C0490749729225AFC554D74879DF2C5EDBE5F3BA7F43CF9`. Оба публичных URL вернули точное совпадение.
- API health `ready`, build hash `80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`; неавторизованный `POST /support/tickets` возвращает 401. Nginx syntax, CSP/HSTS и systemd API/Nginx/PostgreSQL active подтверждены.
- Интеграционный тест на loopback PostgreSQL/Mailpit прошёл 451 assertions; все 24 Website regression scripts, Release build (0 warnings/errors), ServerChecks и Desktop Smoke прошли. Тестовые сервисы остановлены, четыре тестовых порта закрыты.
- Root-only recovery snapshots `/srv/astatradon/backups/support-priority-20261206-r1` и `/opt/astatradon/backups/support-priority-20261206-r1` с проверенными SHA-256. БД dump: 274,131 bytes, SHA-256 `66BBB7DA1482593D977907C3F6676FEC30E9CDC515C8FFF7908B1127A6058736`; `pg_restore -l` passed. Новых migration markers нет, текущие `ctf-five-tiers-v1` и `rank-xp-100-v1` сохранены.
- Первый переключатель статического root был автоматически отменён health-check’ом из-за mode `0700` на новом release-parent. После точечного исправления на `0755` Website/API переключены; потери данных и неуспешные health-checks после активации не осталось. Desktop download manifest/catalog не изменялись.

## Safer Website DOM rendering · 2026-12-09

- Published immutable site root: `/srv/astatradon/releases/site-20261209-safe-dom-r1/root`. Active `/srv/astatradon/current` resolves there; rollback link `/srv/astatradon/current.rollback-safe-dom-20261209` resolves to `/srv/astatradon/releases/site-20261208-xp-history-labels-r2/root`.
- Root-only pre-switch snapshot: `/srv/astatradon/backups/site-safe-dom-20261209T025144Z`; its `SHA256SUMS` manifest verified all ten replaced control/map/tools HTML and JavaScript files, including compressed Control Center variants.
- Nginx config test passed before and after the atomic switch. After publication, `/`, `/control/`, `/intelligence/`, `/tools/`, all three cache-versioned scripts, and `/api/health` returned HTTP 200. Nginx and API services are active. Remote SHA-256 values matched the staged candidate; API binaries, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop packages were unchanged.
- All eight Website regression scripts and syntax checks for 23 JavaScript files passed. The main page, map, tool option lists, and Control Center sign-in page were visually/structurally reviewed in browser. No authentication data was entered.
- The first static probe after switch returned 404 because the new release parent directories inherited private mode. Before closing the deployment, directory traversal permissions were set to 755 and every public route was rechecked successfully.
- GitHub implementation commit: `b613d0c`.

## Workspace session expiry hotfix · 2026-12-09

- Published immutable site root `/srv/astatradon/releases/site-20261209-session-expiry-r1/root`. Active `/srv/astatradon/current` resolves there; rollback link `/srv/astatradon/current.rollback-session-expiry-20261209` resolves to `/srv/astatradon/releases/site-20261209-safe-dom-r1/root`.
- Root-only pre-switch snapshot: `/srv/astatradon/backups/site-session-expiry-20261209T033707Z`; `SHA256SUMS` verifies the previous Workspace HTML and JavaScript. Only those two files changed; the new release was hard-link cloned and replacement files were atomically installed.
- Candidate and live SHA-256: Workspace HTML `A598637F2A411D789899EC5F86ECCE64370456FBF381AA22D56836DA2CAF72EF`; Workspace JS `80B2608758961050C89A364B373BDB815B3EE242FD245E70E80FB0C164927AA3`. Website and API source parity is byte-identical. Nginx configuration test passed; API, Nginx, and PostgreSQL are active. Homepage, Workspace, cache-versioned script, API health/catalog and download manifest returned HTTP 200. Health is `ready`; public release catalog and manifest remain matched and unchanged. No API binary, database, account data, Nginx configuration, catalog, or package changed.
- All 34 Website/tool regression scripts and JavaScript syntax check passed. The added runtime test verifies failed-refresh cleanup and single-flight refresh for concurrent 401 responses.

## Workspace tool accessibility · 2026-12-09

- Published immutable site root `/srv/astatradon/releases/site-20261209-tool-a11y-r1/root`; rollback link `/srv/astatradon/current.rollback-tool-a11y-20261209` targets `/srv/astatradon/releases/site-20261209-session-expiry-r1/root`.
- Only `workspace/index.html` and `workspace/workspace.js` changed. Root-only snapshot `/srv/astatradon/backups/site-tool-a11y-20261209` passed its SHA-256 manifest check. Candidate/live SHA-256: HTML `F5CF47F572AEE3DE8937781C19AEB228E577B160BCAF47EC1123A52F88AE27D3`; JS `CE034E0B63AEEED563B43F5E2DBDAC67FD12BF7C8971D3BD3232B0C39BB1F324`. Website/API-served source parity is exact.
- Workspace tool input and mode controls have accessible names; the result area announces progress and output as a polite, atomic status. All 34 Website/tool regressions, JS syntax, and diff checks passed. Live homepage, Workspace, versioned script, API health/catalog and download manifest returned HTTP 200; live JS hash matches source. API health is `ready`; Nginx syntax and API/Nginx/PostgreSQL active checks passed. Root disk has 3,520,999,424 bytes available.
- Release catalog and package were not changed; API binaries, PostgreSQL, account data, Nginx configuration and Desktop artifacts were untouched.

## Regex Worker cleanup · 2026-12-09

- Regex Tester now revokes its temporary Blob URL when the browser refuses Worker construction, while preserving the existing timeout/termination cleanup. Added a runtime regression for both successful execution and blocked startup; all 35 Website/tool regressions, JavaScript syntax, and diff checks passed.
- Deployed static Website root `/srv/astatradon/releases/site-20261209-regex-worker-r1/root`; prior root is retained by `/srv/astatradon/current.rollback-regex-worker-20261209`. Root-only snapshot `/srv/astatradon/backups/site-regex-worker-20261209` verified. Candidate/live SHA-256: Workspace HTML `BAB9865BCCE94274A274B5BE5B61795847E51C374D7760305D854430E6D37408`; Workspace JS `65CE73032D0C97B18454748FC8BE4D50D58C804547C05E1DFA67BBA20EFC8D38`. Nginx syntax passed and API/Nginx/PostgreSQL are active. Main page, Workspace, cache-versioned JS, API health/catalog and release manifest returned HTTP 200; API health is `ready` and served JS hash matches source.
- Refreshed local paired preparation, verified 821 Desktop entries, 12 Website chunks reconstructing the unchanged 149,551,225-byte Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs. Website candidate `artifacts/AstatRadon-Website-0.5.0-regex-worker-20261209r1-candidate.zip` · 148,864,019 bytes · SHA-256 `4B858CFBB7D850D73C21FF985D485C96C5C0918508A4114DDBFB9467384D36F1`. Server prep `artifacts/AstatRadon-Server-Release-0.5.0-regex-worker-20261209r1-preparation.zip` · 208,832,019 bytes · SHA-256 `47B8A75318116EAC97F5ECC0EB35948D0E737912323F3C61C79A15C9C393DF42`.
- Production release metadata/downloads, API binaries, database/account data and Desktop package were not changed. Full acceptance remains gated.

## Release channel filter parity · 2026-12-09

- The public Website Releases filter now includes Alpha alongside Stable, Beta, and Experimental, matching the API channel contract. The channel comparison remains against the server's unchanged channel keys. Added an Alpha-specific rendering regression.
- All 27 Website regression scripts passed; the targeted release catalog test verifies the Alpha option and filters Alpha entries. JavaScript syntax and `git diff --check` passed.
- Published the static change to immutable root `/srv/astatradon/releases/site-20261209-alpha-channel-r1/root`. Active `/srv/astatradon/current` resolves there; rollback link `/srv/astatradon/current.rollback-alpha-channel-20261209` targets `/srv/astatradon/releases/site-20261209-regex-worker-r1/root`. Root-only source snapshot `/srv/astatradon/backups/site-alpha-channel-20261209-r1/index.html` passed its SHA-256 manifest. The deployed page SHA-256 is `5452e6dc4fb9aca90d59c497d78f667431e98bf01fdd05d3ea7e59423cde9dd2`; it matches the local canonical source. Nginx syntax passed and Nginx/API/PostgreSQL are active.
- Public homepage, Releases, API health/catalog, and download manifest all returned HTTP 200; the live Releases HTML contains the Alpha option. No API binary, database, accounts, catalog, or Desktop download metadata changed.
- Refreshed local paired Website candidate `artifacts/candidates/alpha-channel-20261209r1/AstatRadon-Website-0.5.0-alpha-channel-20261209r1-candidate.zip` · 148,863,918 bytes · SHA-256 `2BE3A3CB0EE0B933DDB80FB8104781DB6145D44AE9C6BD8A31FFFC5FA178EBBC`, carrying Desktop archive SHA-256 `EAF93301C7D24C6016EF82384D933861A631CA00423405C5563F915D7F3FE296`. Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-alpha-channel-20261209r1-preparation.zip` · 208,833,278 bytes · SHA-256 `FC58D6F4BF4D7AFA1349821087E4B60A71EA34EC9076BC7B1E902CE71C4D62E4`. Bundle verification passed 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs.
- Production Beta catalog and download manifest remain untouched. Remaining global acceptance gates are still open.

## Intelligence map safe-DOM update · 2026-12-09

- Replaced the static Intelligence Map HTML string with DOM node construction; public records remain rendered as text and the cache key is `20261209-safe-dom-r2`.
- Local verification: all 27 Website suite checks and 8 Website-tool checks passed; map JavaScript syntax and `git diff --check` passed. Production publication evidence will be added after immutable-root deployment and live hash/route checks.

## Intelligence map safe-DOM update · 2026-12-09

- Active immutable root: `/srv/astatradon/releases/site-20261209-safe-map-dom-r1/root`; `/srv/astatradon/current.rollback-safe-map-dom-20261209` points to the exact previous root `/srv/astatradon/releases/site-20261209-alpha-channel-r1/root`.
- Root-only pre-switch snapshot: `/srv/astatradon/backups/site-safe-map-dom-20261209r1`; its SHA-256 manifest verified the previous `intelligence/index.html` and `intelligence/map.js`. Only these two files were replaced in the hard-link clone. No API binary, PostgreSQL/account data, release catalogue, download package, Desktop build, or Nginx configuration was changed.
- `nginx -t` passed before and after the atomic switch; Nginx/API/PostgreSQL are active. HTTPS homepage, `/intelligence/`, cache-busted `map.js?v=20261209-safe-dom-r2`, API health, API catalogue, and Website release manifest returned HTTP 200. API health is `ready`; the live JavaScript SHA-256 is `15ED988BC761B999C525FD59281E0D7460EF9BBBED9CCE1276EC7B14F74CB995`, matching the staged file. API Beta 0.5.0 and Website manifest remain at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- All 27 Website-suite checks and all 8 Website-tool checks passed; map JavaScript syntax and `git diff --check` passed. GitHub implementation checkpoint: `14f091c`.

## Latest CVE API deployment · 2026-12-09

- Active API: /opt/astatradon/releases/api-0.5.0-cve-latest-20261209r1; rollback symlink: /opt/astatradon/current.rollback-cve-latest-20261209r1 → /opt/astatradon/releases/api-20261208-role-deleted-target-r1.
- Root-only pre-switch record: /opt/astatradon/backups/api-cve-latest-20261209r1/; it stores the exact previous target and prior AstatRadon.Server.dll SHA-256. All 70 staged API files matched the release manifest before copy and after copy. Service files are owned by astatradon:astatradon.
- API service restarted and is active. Health returned ready, build hash 1DE968C37D162DEB1B2AD82C09B63DF766B1D2DC4E6C1CB7D16A1F8968F43307. Live /intel/cve returned 12 records from 442,712 matches; the newest is 2026-12-08T23:18:31 and the oldest within the page is 2026-12-08T23:18:28, with newest-first ordering. Before the switch, the same route returned 1988–1990 records first.
- HTTPS homepage returned 200. The public Website Releases manifest SHA-256 remains DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669. Static site root remains /srv/astatradon/releases/site-20261209-safe-map-dom-r1/root; no website files, Nginx config, release catalog, download package, Desktop files, database schema, or account data changed. The live Website's Intelligence Map uses this corrected API endpoint.
- API source DLL: SHA-256 1DE968C37D162DEB1B2AD82C09B63DF766B1D2DC4E6C1CB7D16A1F8968F43307. API health and CVE route checks passed; ServerChecks passed; dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release --no-restore passed with 0 warnings/errors. The candidate bundle verifier passed. No database migration or database operation was made.

- DISPLAY2 Desktop UI verification: after using the page's explicit CVE/KEV refresh, the map displayed the same newest-first NVD page served by the updated production API. No IOC/IP lookups or account actions were performed.

## NVD pagination fallback follow-up · 2026-12-09

- API release r2 is active at /opt/astatradon/releases/api-0.5.0-cve-latest-20261209r2; rollback link /opt/astatradon/current.rollback-cve-latest-20261209r2 points to r1. Root-only state record is /opt/astatradon/backups/api-cve-latest-20261209r2/.
- API DLL SHA-256 64A72C9BCEC710F747DE18F2D538420D0E0DF3333D032E40FC2301CD453AAD02; service health is ready. Live /intel/cve remains newest-first; the Website manifest SHA-256 remains DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669.
- The API now uses returned array length if upstream omits totalResults. ServerChecks and the API Release build passed with 0 warnings/errors. Refreshed candidate bundle verification passed. Static Website files, account data, database schema, Nginx config, and public package catalog were unchanged.

## NVD count validation · 2026-12-09

- Published API release `/opt/astatradon/releases/api-0.5.0-cve-count-robustness-20261209r1`; rollback link `/opt/astatradon/current.rollback-cve-count-robustness-20261209r1` targets `/opt/astatradon/releases/api-0.5.0-cve-latest-20261209r2`. Root-only snapshot: `/opt/astatradon/backups/api-cve-count-robustness-20261209r1/`.
- The release manifest validated every staged file and rejected PDBs/secrets. Linux apphost execute permission was restored after the first health probe reported 502; API service then became active and health returned `ready` with DLL SHA-256 `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`.
- HTTPS homepage and `/intelligence/` returned 200; `/intel/cve` returned 12 newest-first records. Static Website root, release manifest/package, database, Nginx config, and account data were unchanged.

## Control Center capability fetch fail-closed · 2026-12-09

- Active immutable root: `/srv/astatradon/releases/site-20261209-capability-fetch-r1/root`; rollback link `/srv/astatradon/current.rollback-capability-fetch-20261209r1` points to `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-20261209-capability-fetch-r1` contains the exact prior Control Center HTML, JavaScript, gzip, and Brotli files; all six hashes verified before switching. Updated all six static files in a hard-link clone; no API, database, account, Nginx, or release-package changes.
- `nginx -t` passed. Live versioned HTML/JavaScript decoded byte-for-byte to the candidate. Homepage, `/health`, `/api/health`, and `/download/release.json` returned HTTP 200. The API was not restarted.
- All 28 Website and 8 Website-tool regressions passed. Capability-gated Newsroom/Support loaders now require literal server boolean `true`, matching the protected-navigation visibility checks.

## Control Center expired-session cleanup · 2026-12-09

- Published static-only immutable root `/srv/astatradon/releases/site-20261209-control-expiry-r1/root`; `/srv/astatradon/current.rollback-control-expiry-20261209r1` points to the exact previous root `/srv/astatradon/releases/site-20261209-capability-fetch-r1/root`.
- Root-only six-file snapshot `/srv/astatradon/backups/site-20261209-control-expiry-r1` is mode 700 and its SHA-256 manifest passed. All six new HTML/JavaScript plain, gzip, and Brotli files match the staged local hashes. `nginx -t` passed before and after the atomic symlink switch; no service reload/restart was done.
- Public `/` and `/control/` returned HTTP 200; versioned Control Center HTML and JavaScript hashes match the deployed candidates. Public `/health` timed out and `/api/health` and `/api/releases` returned HTTP 502 during the check. Read-only SSH showed Nginx/API/PostgreSQL active, 22 MiB available RAM, and no swap before the static switch; no API, database, account, or release-catalog change was made.
- All 28 Website regressions and 8 Website-tool checks passed. The API remains gated from restart/deployment until memory capacity is corrected and health is stable.

## Control Center attachment session handling · 2026-12-09

- The Support attachment download had used a direct `fetch`, bypassing the shared 401 refresh and session cleanup logic. Added `apiResponse()` so authenticated JSON and binary responses share authorization, refresh coalescing, status handling, and fail-closed logout; attachment downloads now use it.
- All 28 Website regressions and 8 Website-tool checks passed, including a runtime regression that exercises a 401 attachment request, one refresh, and one successful retry. Website/API-served source and compressed mirrors match and decompress to their canonical bytes.
- Published immutable static root `/srv/astatradon/releases/site-20261209-control-expiry-r2/root`; rollback `/srv/astatradon/current.rollback-control-expiry-20261209r2` targets r1. The root-only six-file backup is `/srv/astatradon/backups/site-20261209-control-expiry-r2` with verified SHA-256 manifest. `nginx -t` passed before and after the atomic switch.
- Candidate/live SHA-256: HTML `c2fd1e27a429cbf86cda7606156b6dbd99070811c32e512b67dddcc43b59a95c`; JavaScript `e5abe0ee8efe7e855c7d2891eacc58063532ba1e0a9fc13b59e5f93b0b8f92ee`; gzip/Brotli copies also matched the staged hashes. API memory/health restrictions remain unchanged; no API, database, account, or release-catalog changes were made.

## Post-switch public health and catalog check · 2026-12-09

- A later read-only HTTPS check returned HTTP 200 for `/`, `/control/`, the cache-versioned Control Center script, `/api/health`, `/api/releases`, and `/download/release.json`. Live Control Center HTML/JavaScript SHA-256 still match r2.
- API catalog and Website manifest both report Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669` (case-normalized). No release metadata or package changed.
- Read-only SSH shows Nginx/API/PostgreSQL active, 30 MiB available RAM, and no swap. The API recovered without a manual restart; retain the memory guard for any API deployment.

## Workspace tool results: live publication and browser acceptance · 2026-12-10

- Published static-only Website root `/srv/astatradon/releases/site-20261210-workspace-results-r1/root`. Rollback link `/srv/astatradon/current.rollback-workspace-results-20261210` targets `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root`; root snapshot is `/srv/astatradon/backups/site-workspace-results-20261210r1`. The backup includes the previous Workspace HTML/JS, root pointer, and verified SHA-256 manifest.
- The live Workspace JavaScript SHA-256 is `3A75881AE88756553D2A831E82DEA7B15BAF6192696906DD61F1E630F506D8C2` (79,732 bytes), matching the published candidate; live HTML references the new cache key. Nginx syntax passed and the atomic static-root switch completed. Public routes and release endpoints still return HTTP 200; API health remains ready and release catalog/manifest are unchanged.
- On the published site, the authorized test account successfully opened Arsenal and JSON Formatter. Copy returned the exact formatted result, export downloaded the text, and opt-in save created a local investigation note. A failed rerun disabled the previous result actions. Sign-out revoked the server session. The saved note is local to the browser profile and was not sent to the server.
- GitHub Actions Quality run 163 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. API, PostgreSQL, account data, Nginx configuration, and release metadata were not changed; API restart count remained zero. API deployment is still gated because VPS available memory is below 352 MiB.

## Nexus mobile overflow · 2026-12-11

- Published static-only immutable root `/srv/astatradon/releases/site-20261211-nexus-mobile-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-nexus-mobile-20261211r1` targets `/srv/astatradon/releases/site-20261210-arsenal-wrap-r2/root`.
- Root-only snapshot `/srv/astatradon/backups/site-nexus-mobile-20261211r1` preserves the old Workspace HTML/CSS, previous root pointer and `SHA256SUMS`; manifest file SHA-256 `807de2980c41b27f39e8be7ecf56e13679fea36b1d3d1397415946a449fc9ba0`.
- Candidate Workspace HTML SHA-256 `834DAE341F956C64CD4436D66C86543CBD9AA409C54A6D1C40F5E53E43418B4F`; CSS SHA-256 `546E0401A0563D69CFF67AF396C7064EFEF1525CE9B15B9874E4A601C62986EF`. Live cache key is `20261211-nexus-mobile-r1` and the live CSS hash matches.
- `nginx -t` passed before and after the atomic root switch. Post-publish public route and API health/catalog/manifest preflight passed. No API, database, account, package, or manifest changes occurred; API restart count remains 0.

## Workspace case and research-note storage separation · 2026-12-11

- Fixed a collision where Case Manager and Research Notes both used `astat.local.cases`. Research Notes now reads/writes `astat.local.research-notes`; existing cases stay intact. Updated the cache key in Website and API-served Workspace HTML.
- Added a behavioral regression that evaluates the actual save handler with isolated browser storage, confirms legacy case data is preserved, and checks that notes and cases remain separate. Website and API-served HTML/JavaScript sources are byte-identical; JavaScript syntax and `git diff --check` passed.
- All 40 Website/Control Center regression scripts passed. GitHub Actions Quality run 191 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Published static-only root `/srv/astatradon/releases/site-20261211-case-notes-separation-r1/root`; rollback link `/srv/astatradon/current.rollback-case-notes-separation-20261211r1` targets `/srv/astatradon/releases/site-20261211-nexus-mobile-r1/root`. Root-only snapshot `/srv/astatradon/backups/site-case-notes-separation-20261211r1` and its SHA-256 manifest were verified. Nginx syntax passed before and after the atomic switch.
- Public routes, health, API release catalog, and download manifest passed pre/post-publish checks; health was `ready` and Beta 0.5.0 Website/API release metadata matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Live HTML/JS hashes matched the tested candidates. API, PostgreSQL, account data, and release metadata were not changed; API restart count remained unchanged. VPS available RAM was ~199 MiB, below the 352 MiB guard, so this was a static-only publication.

## Workspace Arsenal search accessible name · 2026-12-11

- Published static-only immutable root `/srv/astatradon/releases/site-20261211-arsenal-search-a11y-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-arsenal-search-a11y-20261211r1` targets `/srv/astatradon/releases/site-20261211-case-notes-separation-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-arsenal-search-a11y-20261211r1` preserves the old Workspace HTML, previous root pointer, and `SHA256SUMS`. The published Workspace HTML SHA-256 is `24C9C1803833F0E866EA9C8CE6C265C01762631DB603B4388ECBB74C1BEEFAD5`, matching the tested candidate and live HTTPS response.
- `nginx -t` passed before and after the atomic switch. `/workspace/`, `/health`, and `/api/health` returned HTTP 200 after publication. The test account signed in successfully, opened Arsenal, searched `DNS`, and showed the expected filtered tools; sign-out revoked the server session. No profile, community content, or other account settings were changed.
- VPS available RAM was ~199 MiB, below the 352 MiB API deployment guard. This update changed one static HTML file only; API, PostgreSQL, release catalog, download package, and Nginx configuration were not changed. API restart count remained `0`. GitHub Actions Quality run #210 passed for commit `be2884b3c92bcccded292c8081c8e4e50af8f828`.
# Academy CTF sign-in guidance · 2026-12-11

- Published the static-only update at `/srv/astatradon/releases/site-20261211-ctf-support-session-r1/root`. Rollback `/srv/astatradon/current.rollback-ctf-support-session-20261211r1` targets `/srv/astatradon/releases/site-20261211-session-logout-r1/root`; root-only backup: `/srv/astatradon/backups/site-ctf-support-session-20261211r1`.
- Updated the Academy CTF unauthenticated-answer message to point to Support, which establishes the tab-scoped session token used by Academy. The general Academy sync message already points to Support. Cache-busted the Academy script as `20261211-ctf-support-session-r1`.
- Live checks confirmed the served JavaScript SHA-256 `b98f3a5c378bf05447d5dc39a7d55d0223a0f563fbad9b2f9c514b390c2c6fb2` and Academy HTML SHA-256 `4b98bebf1cf6f4e4fe55ac899cc5135e88efc9a9879e6bce057ff76a88d2181d`. A previously open browser view retained the old message; opening a fresh URL and submitting an empty answer while signed out displayed the corrected Support guidance. No API request was sent by this check.
- Nginx syntax passed before/after; public preflight passed all 13 website routes and health/release endpoints. The existing Beta 0.5.0 package remains byte-identical at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`; no API, database, or service restart occurred.

## Roadmap legacy-category fallback · 2026-12-13

- Published static root: `/srv/astatradon/releases/site-20261213-roadmap-category-fallback-r1/root`; `/srv/astatradon/current` points to this immutable release. Rollback link `/srv/astatradon/current.rollback-roadmap-category-fallback-20261213r1` points to `/srv/astatradon/releases/site-20261212-support-file-only-r1/root`.
- Root-only backup: `/srv/astatradon/backups/site-roadmap-category-fallback-20261213r1`; all 11 backed-up files passed their `SHA256SUMS` verification.
- Updated Homepage, Roadmap, Control Center, localization assets and the Control Center compressed copies. No API binary/process, database, account data, public release catalog, or Nginx configuration changed. No service restart occurred.
- `nginx -t` passed before/after. Post-deployment `scripts/Test-PublicSiteRelease.ps1` passed all 19 route, health, security-header, and API/Website catalog parity checks. Public browser review confirmed the unchanged legacy `Tipes` item displays as «Неизвестная категория» on Roadmap and the homepage preview.
- GitHub Actions Quality runs #396 and #397 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. API deploy/restart remains blocked by the 352 MiB memory guard; production API, Nginx, and PostgreSQL were active.

## Community search bounds · 2026-12-13

- Published static root: `/srv/astatradon/releases/site-20261213-community-search-bounds-r1/root`; `/srv/astatradon/current` points to it. Rollback link `/srv/astatradon/current.rollback-community-search-bounds-20261213r1` points to `/srv/astatradon/releases/site-20261213-roadmap-category-fallback-r1/root`.
- Root-only snapshot: `/srv/astatradon/backups/site-community-search-bounds-20261213r1`; all four changed-file predecessors passed `SHA256SUMS` verification. The previous complete immutable site root remains available through the rollback link.
- Website Forum and Workspace now cap search input at 100 characters and reject overlong queries before sending requests. Workspace continues to enforce the API's 2–100 character range. Cache keys were refreshed for both scripts. Desktop Forum/Nexus limits now match the API.
- GitHub Actions Quality run #423 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Local Website regressions passed 38/38 and the isolated Desktop Smoke passed.
- `nginx -t` passed. Public preflight passed all 19 route, health, security-header, and API/Website release-catalog parity checks. Live HTML and script bytes matched the staged source. API, Nginx, and PostgreSQL remained active; API restart count remained `0`. No API binary, database, release catalog, or account data changed.
## Workspace local-delete confirmation · 2026-12-14

- Published static-only Website root `/srv/astatradon/releases/site-20261214-investigation-confirm-r1/root`. `/srv/astatradon/current.rollback-investigation-confirm-20261214r1` retains `/srv/astatradon/releases/site-20261214-direct-messages-r1/root` for rollback.
- Root-only backup `/srv/astatradon/backups/site-workspace-confirm-20261214r1` stores the prior Workspace HTML, JavaScript, and target pointer; `sha256sum -c SHA256SUMS` passed. The deployed Workspace HTML hash is `86513830193c71e6deefd9e8bcc3c912099668dc35cf951be91e13ebc5690c1f`; JavaScript hash is `521736480690fe0a374412a187d48c3b4e36097f0a3c0512448428c4ecd58011`.
- Added accessible in-app confirmation before deleting local cases, notes, entities, events, or links. Explicit confirmation is required; Cancel, Escape, and outside click do not delete. Workspace HTML selects cache key `20261214-confirm-dialog-r1`.
- The deployment shell reported a nonzero exit during its final hash-print step because the generated script carried a carriage return on a path. The atomic root switch had completed. Independently rechecked the active and rollback targets, both live file hashes, the backup manifest, and `nginx -t`; each passed.
- GitHub Quality CI #464 (`49194567314`) passed both PostgreSQL authorization integration and Windows Release/regression jobs (ServerChecks, Desktop Smoke, Website/Control Center regressions). The public read-only preflight passed all 19 route, health, security-header, and release-catalog checks. Homepage, `/workspace/`, `/control/`, health, API catalog, and download manifest return HTTP 200; health reports `ready`; API catalog and Website package manifest still match at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- This was a static Website-only update. No API process, database, account data, Nginx configuration, public release catalog, or Desktop package changed.

## Workspace tool-dialog accessibility · 2026-12-14

- Published static Website root `/srv/astatradon/releases/site-20261214-workspace-modal-accessibility-r1/root`; `/srv/astatradon/current.rollback-workspace-modal-accessibility-20261214r1` points to the exact previous root `/srv/astatradon/releases/site-20261214-investigation-confirm-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-workspace-modal-accessibility-20261214r1` contains the previous Workspace HTML, JavaScript, and target pointer; the backup manifest passed verification. The deployed Workspace HTML SHA-256 is `d4f029fc9afbbe2afb158c48d33d03937502d45540852462b5bf1cb0a312fc43`; JavaScript SHA-256 is `03c8f4ca83e3f2d945ea2f1b05d202a29b293e5bcc5375f69d01e153c11b3cb7`.
- `nginx -t`, the 17-route public release check, health checks, security headers, API/Website release catalog parity, and a live Workspace cache-key/asset-hash check passed. API restart count remained zero; API, PostgreSQL, account data, Nginx configuration, public release catalog, and Desktop package were unchanged.
- GitHub Quality CI #475 (`49201485935`) passed PostgreSQL authorization integration and Windows Release/regression (ServerChecks, Desktop Smoke, Website/Control Center regressions).
- This static Website deployment does not constitute a paired Desktop/API release or close the remaining 0.5.0 release gates.

## Intelligence IOC destination disclosure · 2026-12-14

- Published static Website root `/srv/astatradon/releases/site-20261214-ioc-reference-host-r1/root`; `/srv/astatradon/current.rollback-ioc-reference-host-20261214r1` points to `/srv/astatradon/releases/site-20261214-workspace-modal-accessibility-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-ioc-reference-host-20261214r1` is mode 700 and its SHA-256 manifest passed before the switch. Prior `intelligence/index.html` and `intelligence/map.js` are retained there. Deployed HTML SHA-256: `2D02EA9F28CE4CB8BDB6F1C791CA43F69C9E9738FC1E7775403C5CF6542897D7`; JavaScript SHA-256: `09A0AA06A72D7A7CABA508C5DB4BB66E0235B64E7026F63E29D16EA1B8281A57`.
- IOC reference links now pass the shared bounded HTTPS validator (which rejects embedded credentials/control characters and overlong values), open with `noopener noreferrer`, and label the canonical destination hostname. The Intelligence page selects a fresh cache key.
- All 48 Website/Control Center regressions passed before publication. `nginx -t` passed before and after the atomic switch. The public preflight passed all 20 configured URL checks, both health checks (`ready`), security headers, and API/Website release catalog parity; live `/intelligence/` and versioned `map.js` both returned HTTP 200 and contained the expected cache key, validator, and hostname label.
- API restart count remained 0; API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged. This website security/usability correction does not close the overall 0.5.0 release gates.

## Forum Markdown link validation · 2026-12-14

- Published static Website root `/srv/astatradon/releases/site-20261214-forum-safe-links-r1/root`; `/srv/astatradon/current.rollback-forum-safe-links-20261214r1` points to `/srv/astatradon/releases/site-20261214-ioc-reference-host-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-forum-safe-links-20261214r1` is mode 700 and its SHA-256 manifest passed before the switch. Prior `forum/index.html` and `forum/forum.js` are retained there. Deployed HTML SHA-256: `83FC265BE75C9CB84F14A3DE9C9DBB8072036F07B16D8AB45BA01B63D6EE47FC`; JavaScript SHA-256: `21C07DEB7E2DE508B4208FD5D91B639AD4DA03AF6ACD659FF478F503C973F2E4`.
- Forum Markdown links are now parsed only as bounded HTTPS URLs with no user/password or control characters. Rejected links remain visible as inert text. Valid links show the canonical hostname and use `noopener noreferrer`.
- All 49 Website/Control Center regression tests passed, including the new malicious-URL and hostname-disclosure cases. `nginx -t` passed before and after the atomic switch. The public preflight passed all 20 configured URL checks, both health checks (`ready`), security headers, and API/Website release catalog parity; live `/forum/` and its versioned `forum.js` returned HTTP 200 with the expected validator and host disclosure.
- API restart count remained 0; API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged. This Website security improvement does not close the overall 0.5.0 release gates.

## Official contact destination disclosure · 2026-12-14

- Published static Website root `/srv/astatradon/releases/site-20261214-official-contact-host-r1/root`; `/srv/astatradon/current.rollback-official-contact-host-20261214r1` targets `/srv/astatradon/releases/site-20261214-forum-safe-links-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-official-contact-host-20261214r1` is mode 700 and its SHA-256 manifest passed after publication. Homepage SHA-256: `4a6395cda4b00bfacca701a54adad3ca5fd533b4ca1531cb2bd0f7830370bff0`; `site.js` SHA-256: `c6eda6394c92ea59d9139134b75ae8ea60662bb83376cfe5e552ebfe3c94d56f`.
- Homepage official-contact links now reject malformed, non-HTTPS, credential-bearing, overlong, or raw-whitespace URLs; GitHub contacts must point to a repository on `github.com`. Accepted links show the canonical hostname.
- All 42 Website/Control Center regression scripts passed, including URL and hostname-disclosure cases. `nginx -t` passed before and after the atomic switch. The public route preflight passed all 17 URLs, health checks (`ready`), security headers, and API/Website package parity. Live homepage and versioned script responses contain the new validator and cache key.
- API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged; API restart count remained 0. GitHub Quality CI #483 (`49205287358`) passed. This static update does not close the paired 0.5.0 release gates.

## Intelligence map reference destination disclosure · 2026-12-14

- Published static Website root `/srv/astatradon/releases/site-20261214-geo-reference-host-r1/root`; `/srv/astatradon/current.rollback-geo-reference-host-20261214r1` targets `/srv/astatradon/releases/site-20261214-official-contact-host-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-geo-reference-host-20261214r1` is mode 700 and its SHA-256 manifest passed after publication. Intelligence page SHA-256: `60e21641369fdc6bb19c10a5fddac9ae50732f2e70fb3745625eeafe170922de`; map script SHA-256: `55331e278ebe97be9fdd96e056f453386c2f1efacdd679a77d1e4aa3a05823d0`.
- The geolocation popup now displays the validated reference hostname next to its source name. `tests/Website/test-intel-routing.cjs` protects the label and the refreshed script cache key.
- All 50 Website and Website-tool regressions passed. GitHub Quality CI #486 (`49206564030`) passed. `nginx -t`, all 17 public route checks, ready health endpoints, security headers, API/Website release catalog parity, and live Intelligence page/script checks passed.
- API, PostgreSQL, account data, Nginx configuration, release metadata, and Desktop package were unchanged; API restart count remained 0. This static Website improvement does not close the paired 0.5.0 release gates.

## Release download destination validation · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-release-download-host-r1/root`; `/srv/astatradon/current.rollback-release-download-host-20261214r1` points to the exact previous root `/srv/astatradon/releases/site-20261214-geo-reference-host-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-release-download-host-20261214r1` is mode 700. The previous `releases/index.html` and `releases/releases.js` plus their SHA-256 manifest passed `sha256sum -c` after publication.
- Published SHA-256: `releases/index.html` `9d82c401f6bca9916c8e40736ac6345a73f110a1edfc98fdabd18f8c94c6a39d`; `releases/releases.js` `57ad076d5c92eed8fa8df842370c85948cfc5d14bdfb7a8fd6e3fb9350052974`.
- The release page now validates download URLs independently; local links are restricted to `/download/`, and external HTTPS links show the full host and open with `noopener noreferrer`. Unsafe URLs remain disabled. The page uses cache key `20261214-download-host-r1`.
- GitHub Quality CI #488 (`49207901578`) passed PostgreSQL integration, Windows Release, server security, Desktop Smoke, and Website/Control Center regressions. All 17 public route checks, ready health endpoints, response security headers, API/Website release catalog parity, live changed-page/script checks, backup verification, and `nginx -t` passed.
- API, PostgreSQL, account data, Nginx configuration, release metadata, and Desktop package were unchanged. API restart count remained 0; `MemAvailable` was 1,235,296 kB.

## Control Center release destination disclosure · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-control-release-host-r1/root`; `/srv/astatradon/current` resolves to this root. Rollback link `/srv/astatradon/current.rollback-control-release-host-20261214r1` targets `/srv/astatradon/releases/site-20261214-release-download-host-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-control-release-host-20261214r1` contains the previous Control Center HTML and JavaScript with a verified SHA-256 manifest. The active HTML SHA-256 is `58fb0f93152c229da76279a1cc05bafcd1669b15e09f43c7c7fb2fe621cb8d92`; JavaScript SHA-256 is `7f355957e8778687fdf6c6bcd62e3ce82da7dbf832f3d3173a8dc71e4560a33c`.
- Owner release download links now show the validated hostname, including a non-default port, and open in a separate tab with `noopener noreferrer`. The page uses cache key `20261214-release-host-r1`. Website and API-served raw, gzip and Brotli assets match.
- All 50 Website and Website-tool regressions passed locally. GitHub Quality CI #490 (`49209189043`) passed PostgreSQL integration, Windows Release, server security, Desktop Smoke, and Website/Control Center regressions. `nginx -t`, all 17 public route checks, ready health endpoints, response security headers, API/Website release catalog parity, and live Control Center HTML/JavaScript checks passed.
- API, PostgreSQL, account data, Nginx configuration, release metadata, and Desktop package were unchanged; API restart count remained 0. This static update does not close the paired 0.5.0 release gates.

## Workspace tool input bounds · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-workspace-tool-bounds-r1/root`; `/srv/astatradon/current` resolves to this root. Rollback link `/srv/astatradon/current.rollback-workspace-tool-bounds-20261214r1` targets `/srv/astatradon/releases/site-20261214-control-release-host-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-workspace-tool-bounds-20261214r1` has mode 700 and its manifest passed verification. It preserves the previous Workspace HTML and JavaScript plus the prior root pointer. Published HTML SHA-256: `5634e8d87c67d523d509a18c18665d3fb4be4f1779dd9ff479d54d91b6452f46`; JavaScript SHA-256: `09b74a998fa467b9eb84f3f80075a35f60f6d919ffdbE773275538c917a6e677`.
- The tool dialog now caps ordinary text input at 1 MiB and Base64 at 2 MiB, announces the limit in Russian, and checks it again before processing. The refreshed script key is `20261214-tool-input-bounds-r1`. Website and API-served Workspace sources match.
- All 50 Website and Website-tool regressions passed locally. GitHub Quality CI #492 passed both PostgreSQL authorization integration and Windows Release, server security, Desktop Smoke, and Website/Control Center regression jobs. `nginx -t`, all 17 public route checks, ready health endpoints, response security headers, API/Website release catalog parity, and live Workspace page/script checks passed.
- The update changed static files only. API, PostgreSQL, account data, Nginx configuration, release metadata, and Desktop package were unchanged; API restart count remained 0. Paired 0.5.0 acceptance gates remain open.

## Intelligence Map storage recovery · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-safe-map-storage-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-map-storage-20261214r1` points to `/srv/astatradon/releases/site-20261214-workspace-tool-bounds-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-map-storage-20261214r1` preserves the previous Intelligence page and map script plus the prior active-root pointer. Its SHA-256 manifest passed before and after the switch.
- The live Intelligence HTML, `map.js`, and `map-storage.js` match the tested candidate: `148945500FB875AC6B88C623926C37A4E5D09190308B96671FB1DDFF5730CA1D`, `C757B58DE2C5C11B0A1F04188B423FADC957FD32540EF6A479296A94E1E0BB98`, and `9E2E38D668C6EDEBED414CE0CF3561593889EF99521AF297B83F09B68821EB28` respectively.
- All 50 Website and Website-tool regressions passed locally. GitHub Quality CI #497 passed the PostgreSQL authorization integration and Windows Release, ServerChecks, Desktop Smoke, and Website/Control Center jobs. `nginx -t`, all 17 public route checks, ready health endpoints, response security headers, and API/Website package parity passed after publication.
- API restart count remained 0. API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged. This static update does not close the overall 0.5.0 acceptance gates.

## Workspace preference storage guard · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-workspace-safe-preferences-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-workspace-safe-preferences-20261214r1` points to `/srv/astatradon/releases/site-20261214-safe-map-storage-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-workspace-safe-preferences-20261214r1` contains the previous Workspace HTML/JavaScript and active-root pointer. All three entries passed `sha256sum -c SHA256SUMS` after deployment.
- Published SHA-256: Workspace HTML `7be675ac191871c3cb5ce09d6a28e2504210dbe155b21970951a32aaa114dfab`; `workspace.js` `4ee751685d982a617edb719c56792174d7b1945afb3375961b078e68d7d0b0ae`; `preferences.js` `5c42fd1d6f26022e6e330086de8bad39df597569621225cb60bef574728bce97`.
- Post-deployment preflight passed all 17 public page routes, API and service health, release metadata parity, and direct live asset hash checks. Nginx, API, and PostgreSQL are active; API restart count is 0. `nginx -t` passed before the switch.
- GitHub Quality run #505 (`49218219906`) passed the Windows Release/regression and PostgreSQL community authorization integration jobs. This static update did not change account data, PostgreSQL, API package, or Desktop release. The overall 0.5.0 acceptance gates remain open.

## CTF answer-leaking hint correction · 2026-12-14

- Published static root `/srv/astatradon/releases/site-20261214-ctf-hint-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-ctf-hint-20261214r1` targets `/srv/astatradon/releases/site-20261214-workspace-safe-preferences-r1/root`.
- Root-only backup `/srv/astatradon/backups/site-ctf-hint-20261214r1` is mode 700 and its `SHA256SUMS` manifest verified both the previous `academy/ctf.json` (`25a313ace48e8a78603dfc300505a9e15111c5923773bc241a486be4d02b0885`) and old site-target pointer. The candidate catalog hash is `abeee92f3746114b296cd96efeca54d901a39beb90e64fc56cb63ee8837ef19b`; a recursive content comparison confirmed no other files changed.
- The visible authentication-pattern hint now asks learners to compare unique account and fingerprint counts without naming `password-spray`. The live `/academy/ctf.json` returned HTTP 200 as JSON and matched the exact candidate hash; the answer string is absent from the hint.
- GitHub Quality CI #540 passed before publication. `nginx -t`, all 17 public page/API route checks, both ready health endpoints, security headers, Beta 0.5.0 API/Website catalog parity, and post-publication live asset verification passed. API, PostgreSQL, account data, Nginx configuration, release metadata, and Desktop package were untouched; API restart count remained 0.
- `/terms/` and `/privacy/` remain HTTP 404 and the paired 0.5.0 release gates remain open. This incremental static update does not approve or publish the complete platform release.

## Support login profile-load error · 2026-12-14

- Published immutable static root `/srv/astatradon/releases/site-20261214-support-login-guard-r1/root`; active `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-support-login-guard-20261214r1` points to `/srv/astatradon/releases/site-20261214-academy-rank-labels-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-support-login-guard-20261214r1` is mode 700; its manifest verified the previous Support HTML, JavaScript, and root target. The candidate differs from the prior 79-file root only in `support/index.html` and `support/support.js`.
- The Support sign-in now handles a failed profile fetch after token issuance as an explicit unsuccessful login, clears both persisted tokens, restores the login view, and shows a Russian recovery message instead of dereferencing a null user. The Support JavaScript cache key is `20261214-login-profile-guard-r1`.
- All 46 Website regressions, Support JavaScript syntax, and `git diff --check` passed. GitHub Quality run #574 (`49283416897`) passed PostgreSQL integration and Windows Release/regression checks. `nginx -t` passed before the switch; `/support/` and the versioned script return HTTP 200 and their live SHA-256 values match the candidate. Both health endpoints report `ready`; Nginx, API, and PostgreSQL are active; API restart count remains 0.
- No API binary, database, account data, Nginx configuration, release catalog, or Desktop package changed. The `/terms/` and `/privacy/` release gates remain open; this static update does not publish or accept the paired 0.5.0 release.

## Academy local-progress preservation · 2026-12-14 19:57 UTC

- Published only `academy/index.html`, `academy/academy.js`, and the new `academy/local-progress.js` into immutable root `/srv/astatradon/releases/site-20261214-academy-progress-preserve-20261214r1/root`. Recursive comparison confirmed the candidate differs from the previous complete root only in those three files.
- `/srv/astatradon/backups/site-academy-progress-preserve-20261214r1` is mode 700 and its SHA-256 manifest verifies the previous Academy HTML, JavaScript, and active-root pointer. Rollback link `/srv/astatradon/current.rollback-academy-progress-preserve-20261214r1` targets `/srv/astatradon/releases/site-20261214-control-roadmap-localization-r1/root`.
- Published SHA-256: Academy HTML `65cbddd09b0f2b4eb56a7e9b3e6de19f754d7099b8662a7488fe22a7e1ef6c70`; `academy.js` `549d8a7edc5f91ab38afa94ce3afe1d385e98769488d16d4d5b2ed56d33c3c8f`; `local-progress.js` `c135f8ba973f5054246b4b28cd88bc015ce35584479ad75a2df8711c564ad8f8`.
- Local regression suite passed all 56 Website/Control Center scripts; the focused Academy storage guard and JavaScript syntax checks passed. GitHub Quality run #647 (`49377760335`) passed both Windows release/regression and PostgreSQL authorization integration jobs.
- `nginx -t` passed before and after the atomic switch. All 17 non-legal public routes returned HTTP 200; `/health` and `/api/health` reported `ready`; live Academy asset hashes matched the candidate. `/terms/` and `/privacy/` remain HTTP 404, so this incremental static update does not close or publish the complete 0.5.0 release. API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged.
## Intelligence graph zoom and pan · 2026-12-14

- Published root `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root`; `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-intelligence-graph-zoom-20261214r1` targets `/srv/astatradon/releases/site-20261214-intelligence-graph-responsive-r1/root`.
- Backup `/srv/astatradon/backups/site-intelligence-graph-zoom-20261214r1` is mode 700 and its SHA-256 manifest verifies the previous page, stylesheet, map script, and active-root pointer. Exact recursive comparison found only four changes: `intelligence/index.html`, `intelligence/map.css`, `intelligence/map.js`, and new `intelligence/graph-viewport.js`.
- Local and live hashes match: HTML `8B854A01DFF20F753EED4F611CB9A82397562BD778B6F4276750EBD3543E9CC5`; CSS `392031F3BDE914D1EF7EA304D3559C64AFF54A0A6CBAD4191F875AA66A125B5A`; map script `DFA08671F1FD0331D6D470EE7E88F40233B24BACB1CEDE2FFA44229519C490D6`; viewport helper `6F50133790C15774208AD459CB516358B4D6F4BFA40615C1D459C1A70A88F1E4`.
- Headless graph interaction passed with nine local fixture entities at 375/500/768 CSS px, no horizontal overflow, and 13 px labels. Zoom buttons, Ctrl+wheel, reset, pan, and post-drag click suppression passed; all 57 Website/Control Center regressions passed. GitHub Quality run #657 (`49393653476`) passed. Nginx syntax passed, all four live assets return 200 and match hashes, CSP/HSTS remain present, API health is `ready`, Nginx/API/PostgreSQL are active, and API restart count remains 0. No API, PostgreSQL, account data, or release catalog changed.

## Workspace header audit accessibility · 2026-12-15

- Published immutable root `/srv/astatradon/releases/site-20261215-workspace-a11y-r1/root`; `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-workspace-a11y-20261215r1` targets `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-workspace-a11y-20261215r1` (mode 700) preserves the prior Workspace page, audit UI script, and active-root target; its SHA-256 manifest passed after publication. Recursive comparison confirmed exactly two changed files: `workspace/index.html` and `workspace/web-config-audit-ui.js`.
- The audit dialog now has a Russian title, programmatic title and privacy-notice labels, and a named results region. The script URL uses cache key `20261215-dialog-a11y-r1`. Published hashes: HTML `f0931ec2abfe0062eaf41fb2a0ee8e44d69a894a91802c24139416cb040a2279`; UI script `11b6a8856966aee9a5a9498c14be9926568c0535743d6b5a87c84038e51bcfdb`.
- Focused Website and Website-tool regressions, both JavaScript syntax checks, and `git diff --check` passed. GitHub Quality run #838 passed Windows release/regressions and PostgreSQL community authorization integration. `nginx -t` passed before and after the atomic switch; live HTML/script hashes match, `/health` and `/api/health` report `ready`, and Nginx/API/PostgreSQL are active. API restart count remains 0.
- API binary, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged. `/terms/` and `/privacy/` remain unpublished pending approved copy; this static improvement does not complete the paired 0.5.0 release gates.
## BLACK OPS public pages · 2026-12-23

- Published static-only immutable root `/srv/astatradon/releases/site-20261223-blackops-cpe-r1/root`. `/srv/astatradon/current.rollback-blackops-cpe-20261223r1` points to the exact previous root `/srv/astatradon/releases/site-20261215-workspace-a11y-r1/root`; independent full snapshot is `/srv/astatradon/backups/site-blackops-cpe-20261223r1/root` (backup directory mode 700).
- The site-only package `artifacts/site-20261223-blackops-cpe-r1.zip` SHA-256 is `454A038D1C249ED770F13034D5F8EB4C70AC592507032E9461855621E14C2141`. All nine payload files passed the embedded SHA-256 manifest before publication.
- `/`, `/black-ops/`, `/black-ops/en/`, both announcement routes, both BLACK OPS stylesheets, `/sitemap.xml`, `/robots.txt`, `/control/`, and `/api/health` returned 200 after the switch. Live bytes for the homepage, RU/EN landing pages, CSS, and sitemap matched the candidate. `/terms/` and `/privacy/` remain 404 because legal pages are not approved for publication.
- `nginx -t` passed before and after the atomic symlink switch. Nginx and API services are active and API health is `ready`. No API, PostgreSQL, account data, Nginx configuration, or desktop-release files were changed; no service restart was performed. BLACK OPS application work and overall release acceptance remain open.
## BLACK OPS keyboard navigation · 2026-12-23

- Published immutable root `/srv/astatradon/releases/site-20261223-blackops-a11y-r1/root`; rollback `/srv/astatradon/current.rollback-blackops-a11y-20261223r1` points to `/srv/astatradon/releases/site-20261223-blackops-cpe-r1/root`. Full root-only snapshot: `/srv/astatradon/backups/site-blackops-a11y-20261223r1/root`, backup parent mode 700.
- Site-only package SHA-256: `E23E52AAC698938B9BFD7AEB44189FA966E519396F51DDBB7CF29ECBAE673FCC`. All five payload entries passed their manifest checks before publication.
- RU/EN landing and announcement pages and shared BLACK OPS stylesheet return 200 and match the candidate hashes. Live content includes localized skip links and the focusable main landmark. `/control/` is 200; `/api/health` is `ready`; Nginx/API remain active. `/terms/` and `/privacy/` remain 404. No API, database, or account data changed.
- All 12 available Website tool regressions passed before publication. This does not claim device/browser keyboard traversal or screen-reader acceptance; those checks remain open.


## BLACK OPS mobile overflow · 2026-12-23

- Published immutable root `/srv/astatradon/releases/site-20261223-blackops-mobile-overflow-r1/root`; rollback `/srv/astatradon/current.rollback-blackops-mobile-overflow-20261223r1` points to `/srv/astatradon/releases/site-20261223-blackops-a11y-r1/root`. Root-only snapshot: `/srv/astatradon/backups/site-blackops-mobile-overflow-20261223r1/root`.
- Site-only package SHA-256: `17962D8802D955AEF499EE4EBC17E211874FBB82C32487193EDA62768B955E4E`; embedded file manifest passed before publication. `nginx -t` passed before and after the atomic switch.
- Browser checks of the live CSS at 320×720 and 375×812 CSS pixels measured document widths of 305 and 360 pixels; neither viewport had horizontal overflow. Tab then Enter moved focus from the localized skip link to `main#main`.
- All 12 Website regression scripts passed. Screen-reader validation remains open. API, PostgreSQL, account data and services were not changed.

## BLACK OPS Black Vault key inventory · 2026-12-23

- Published immutable root `/srv/astatradon/releases/site-20261223-blackops-vault-key-ids-r1/root`; rollback `/srv/astatradon/current.rollback-blackops-vault-key-ids-20261223r1` targets `/srv/astatradon/releases/site-20261223-blackops-mobile-overflow-r1/root`. Full root-only snapshot: `/srv/astatradon/backups/site-blackops-vault-key-ids-20261223r1/root`; recursive comparison confirms it matches the previous root.
- Static payload archive SHA-256: `E11BA1218D33484CCF3FAECB82C0002F6CC8F6D1EF4A09FA6D242C3A1FA79400`. Live RU/EN Black Vault descriptions match the candidate hashes `464478723f684294917c5b60cc8d138e6b2eba71079b7b0541072865819afcd7` and `ffdee1def35937560ca6d739df6eddaad36ac729da01325fbd9e31ae975fb56d`.
- Both BLACK OPS routes and `/control/` return 200; API health is `ready`; `nginx -t` passed. No API or PostgreSQL changes or service restarts occurred.

## BLACK OPS Black Vault custody integrity source · 2026-12-23

- RU/EN source pages now state that the server verifies the complete custody chain before appending and blocks writes if validation fails. All 12 Website regressions passed, including the new wording assertion.
- Static publication is pending. `Build-SiteReleaseCandidate.ps1` stopped before creating a candidate because the public Terms/Privacy approval version is marked unapproved. The gate was not bypassed; no VPS or hosted files were modified in this step.
