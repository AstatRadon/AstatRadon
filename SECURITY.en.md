# BLACK OPS security

A private feature must never trust a hidden button or client-side role. On every request the backend verifies the session, MFA state, role assignment, specific permission, operation membership, explicit scope, and approval state.

- `BlackOperationsSpecialist` inherits no administrative or moderation rights. Grant/revoke is an Owner-only server operation with reauthentication and audit.
- Prevent self-assignment, permission mass assignment, management of equal/higher roles, and mutation of protected Owner data.
- Check operation objects against IDOR/BOLA; parameterize queries; escape HTML; constrain uploads by type, size, and path.
- Network functions use an approved-scope allowlist and SSRF, DNS-rebinding, and command-injection protections. No arbitrary targets by default.
- Reauthenticate critical changes, rate-limit them, and bind one-time confirmation where needed.
- Role revocation must revoke access and active sessions immediately rather than wait for token expiry.
- Unknown files must not run on the primary machine. Dynamic malware analysis requires separately verified isolation.
- Secrets, evidence contents, and sensitive IOCs must not appear in URLs, logs, or public pages.
- SQLi, XSS, CSRF, SSRF, privilege-escalation, replay, and concurrent-role-change checks are required for acceptance.

These are development requirements, not a claim that every control is implemented. [Русский](SECURITY.md).
