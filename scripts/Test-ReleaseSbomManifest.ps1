param([Parameter(Mandatory)][string]$DownloadDirectory)
$ErrorActionPreference='Stop'
$manifest=Get-Content -Raw -LiteralPath (Join-Path $DownloadDirectory 'release.json') | ConvertFrom-Json
if ($manifest.sbom -cne 'dependency-sbom.spdx.json' -or $manifest.sbomSha256 -notmatch '^[a-fA-F0-9]{64}$') { throw 'Invalid SBOM reference.' }
$path=Join-Path $DownloadDirectory 'dependency-sbom.spdx.json'
if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $manifest.sbomSha256) { throw 'SBOM hash mismatch.' }
$inventory=Get-Content -Raw -LiteralPath $path | ConvertFrom-Json
if ($inventory.spdxVersion -ne 'SPDX-2.3' -or @($inventory.packages).Count -eq 0) { throw 'Invalid SPDX inventory.' }
Write-Output "Verified release SBOM: $(@($inventory.packages).Count) packages."
