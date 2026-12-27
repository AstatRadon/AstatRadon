# AstatRadon Public Website

## Latest local candidate · 0.5.0 Platform Overhaul

The candidate includes the Russian public pages and Workspace, local Evidence Vault, investigation notebook tools, bounded web configuration audit, and the matching 0.5.0 Windows Desktop download. All release archives and 12 Desktop download chunks were checksum-verified; website behavior tests and JavaScript syntax checks pass.

This is a local candidate, not a production deployment. API, Nginx, environment, PostgreSQL, and public website release metadata remain unchanged until the broader authorization, multi-DPI UI, TPM, production MFA-key recovery, and 0.5.0 acceptance gates are complete.

- Desktop archive: `artifacts/AstatRadon-0.5.0-win-x64-overhaul64.zip` · SHA-256 `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21`
- Website archive: `artifacts/AstatRadon-Website-0.5.0-overhaul64-candidate.zip` · SHA-256 `036A2798742F3E603B87B4A534BF5D14B31124E55E7D168357FC63CCFC5A1D17`
- Server preparation archive: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul64-preparation.zip` · SHA-256 `75604478B4888C6AA043DCA91CD13AB92A776EC9A17F8EF5AC1DA9CE737B7E64`
## Structure and release handling

- `src/` is the maintained website source.
- `dist/` contains the existing static site and locally maintained assets. Preserve it when preparing source candidates; do not use it as a scratch directory.
- The main site, Control Center, and Community workspace use the existing shared backend, accounts, and database.
- `tools/build-world-map.mjs` converts the Natural Earth Admin-0 Countries `.shp` and `.dbf` files into the compact SVG basemap and country-label JSON using Node.js built-in modules. Natural Earth 1:110m v5.1.1 is public domain: https://www.naturalearthdata.com/downloads/110m-cultural-vectors/.
- Release/deployment instructions and rollback procedures are in the repository `docs/` directory. Production remains unchanged until isolated integration verification and explicit owner approval.

Website: https://astatradon.online/
Community: https://astatradon.online/workspace/
Control Center: https://astatradon.online/control/


Release candidate 0.4.64 includes scheduled maintenance visibility on System Status. See CHANGELOG.md for candidate hashes and IMPLEMENTATION_STATUS.md for verification gates.


The 0.4.65 Desktop companion includes native Roadmap and System Status views backed by this site's public API.


Desktop candidate 0.4.66 includes native health history using the public site API; sample history is not presented as uptime.


Desktop 0.4.67 reads public Roadmap and System Status from the existing HTTPS API without requiring sign-in.


Desktop candidate 0.4.68 shares public Intelligence sources and RDAP registration-country mapping; each IOC/IP lookup requires explicit consent.


The 0.4.71 Intelligence view filters IOC cards by provider-returned type and displays feed timestamps from the backend.
