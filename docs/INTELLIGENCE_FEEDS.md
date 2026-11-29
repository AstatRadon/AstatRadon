# Intelligence feed integration

The Website Intelligence Map uses the existing AstatRadon ASP.NET Core backend. It does not send visitor credentials to threat-feed providers.

Configure provider keys only in the server process environment or protected secret store:

- `ThreatFeeds__ThreatFoxAuthKey` — ThreatFox `Auth-Key`.
- `ThreatFeeds__UrlhausAuthKey` — URLhaus `Auth-Key`.

If a key is absent, `GET /intel/providers` reports `api_required`, and the corresponding IOC lookup returns an explicit `API Required` status. No placeholder detections are returned. IOC searches are submitted to the selected provider only; lookups are cached for five minutes and upstream response bodies are capped at 2 MiB. URLhaus supports public HTTP(S) URL and SHA-256 payload-hash searches; this integration never downloads payload samples. ThreatFox uses exact-match IOC search.

The public landing page requests only the limited, published news projection from `GET /dispatch/public`, and published Roadmap items from `GET /roadmap/items`. The deployment's TLS Nginx server block must proxy `/intel/`, `/dispatch/public`, and the existing API routes to the current backend. The reference route snippet is `docs/nginx/astatradon-api-routes.conf`.

The local Website candidate is not the production site. Do not deploy the backend or website until the current production release and database are backed up, the route and schema changes are reviewed on a test deployment, and production health is verified with rollback ready.

## RIPEstat routing lookup

Desktop accepts a public IPv4/IPv6 address and queries the fixed RIPE NCC Network Info endpoint. It returns the announced prefix and ASN when RIPE RIS has routing data, with a short timeout and 2 MiB response limit. The query contains the entered public IP. Results describe routing observations and must not be interpreted as a person's location or attribution. Reference: https://stat.ripe.net/docs/data-api/api-endpoints/network-info.html.
