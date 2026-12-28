# Legal publication approval

The public site candidate requires an owner-reviewed approval record at
`docs/legal-approval.json`. It is intentionally absent while the legal
pages remain drafts. No script should generate an approval on the owner's behalf.

After review, record schemaVersion 1, approvedBy, approvedAt in UTC ISO 8601,
and documents with entries Terms.ru, Terms.en, Privacy.ru and Privacy.en.
Each entry contains version matching the registration version and sha256
containing the lowercase SHA-256 of the corresponding HTML file. The
candidate builder checks all four files and rejects changed content.

This record provides traceability within the repository. It does not
authenticate the named approver or replace the owner's explicit approval.
Review changes to the record and legal pages together before publication.
