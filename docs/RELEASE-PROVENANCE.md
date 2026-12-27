# Release provenance

Version tags matching v* trigger a GitHub Actions provenance attestation for the portable ZIP. Verify a downloaded tagged release using GitHub CLI

    gh attestation verify AstatRadon-0.5.0-win-x64.zip --repo AstatRadon/AstatRadon

Check the expected repository and workflow in the result. The dependency SPDX inventory covers NuGet packages from the Desktop assets file. It does not inventory every bundled runtime file or establish that a package is safe. The archive SHA-256 is produced by the build. No antivirus verdict is claimed.

GitHub attestations link an artifact to its workflow and commit. Availability depends on repository visibility and plan. Reproducibility requires comparing independent builds with pinned SDK and dependencies, including timestamps and archive ordering. This has not been demonstrated for the portable ZIP.
