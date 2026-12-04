# Website contribution notes

- Work in `src/`; preserve `dist/` as the currently deployed snapshot and never overwrite it while preparing a local change.
- Use the existing shared API, accounts, roles and PostgreSQL records. Do not add a second account store.
- Do not invent metrics, results, provider status, coordinates or activity. Keep unavailable data explicitly unavailable.
- For Intelligence World Map, a registry-country lookup runs only after visible user consent, accepts only public IP addresses and uses the IANA-selected authoritative RDAP service. Plot the country-label point only with the returned country code and RDAP provenance; describe it as a registration country, never as exact host or actor location.
- Keep sensitive files and IOC values out of logs and URLs. Use DOM `textContent` for provider-controlled content.
- Production publishing stays gated by isolated integration verification, an up-to-date recovery snapshot and the owner's explicit release approval.


The matching native Desktop release 0.4.66 consumes the existing public System Status history route. Preserve sample labeling; do not infer uptime values from sparse measurements.


The native Desktop candidate reuses existing public NVD, KEV, IOC and RDAP endpoints. Keep per-query consent and source provenance; country points must not be described as device or actor locations.

- Website DNS, public IP and RDAP domain features must use the shared backend's cached, rate-limited intelligence API; preserve clear source and privacy disclosures.


- DNS lookup UI requests only A, AAAA, CNAME, MX, NS, and TXT records via the shared backend endpoint.


- Do not put queried domains, addresses, or ASN values in browser request URLs; submit them in JSON POST bodies to the shared API.
