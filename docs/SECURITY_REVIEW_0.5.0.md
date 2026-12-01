# Targeted API ownership checks · 0.5.0

Date: 2026-12-01. This records specific regression coverage, not an exhaustive security review or production assessment.

## Verified in isolated integration tests

- Two separate Member sessions were created. Cross-account edit and delete attempts against a Nexus message returned HTTP 403; the owner's original message body remained unchanged.
- Both accounts subscribed to one forum topic. Removing the second account's subscription preserved the first account's subscription and cleared only the second account's view.
- A SupportAgent reply created a notification for the owner of the other account's ticket. The other account's attempt to mark that notification read returned 404 and left it unread; its owner marked it read with HTTP 204.
- A seeded login-history event was visible to its account. Another account's mark-read request returned 404 and left the event unread; the owner marked it read with HTTP 204.
- A test-only Dispatch announcement started unread for both accounts. After the first account marked it read, its API view was read while the second account still saw it unread.
- A device created for the second account could not be revoked by the first account, even with its own valid password. The request returned 404 and the owner's device list remained active.
- The full `scripts/Test-CommunityApi.ps1` integration suite passed against loopback PostgreSQL and API port 17043 on 2026-12-01. Test fixtures were cleaned. It used the local development credential from the separate AstatRadon-Recovery checkout; no production API or database was contacted.

The integration harness raises its general request budget for the larger suite and keeps its dedicated per-IP authentication throttle check enabled.

## Remaining scope

These checks cover four specific ownership cases. They do not prove every authenticated role boundary or object IDOR path. Full route-by-route authorization review, production proxy configuration review, dependency assessment, penetration testing, TPM-backed runtime validation, and 0.5.0 acceptance remain open.


## Production MFA configuration gate

- A read-only check on 2026-12-01 confirmed the active production API service does not have `Security__TotpEncryptionKey` configured. No key material was read or disclosed, and production configuration was not changed. MFA remains fail-closed until secure provisioning and backup/restore are verified.

## Profile privacy regression

- The isolated Community API suite now confirms that an authenticated account other than the profile owner cannot see XP or achievements when the owner disables achievement visibility. Anonymous and owner-view checks remain in place. The complete isolated API suite passed on 2026-12-01; this adds one focused case and does not complete the broader authorization review.
