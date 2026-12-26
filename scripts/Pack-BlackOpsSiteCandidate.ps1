param(
    [Parameter(Mandatory=$true)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$source = Join-Path $root 'sites/astatradon/src'
$output = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $output) { throw 'Output directory must not already exist.' }
$files = @(
    'black-ops/index.html',
    'black-ops/en/index.html',
    'black-ops/announcement/index.html',
    'black-ops/en/announcement/index.html',
    'black-ops/black-ops.css',
    'black-ops/contacts.js'
)
foreach ($file in $files) {
    if (!(Test-Path -LiteralPath (Join-Path $source $file) -PathType Leaf)) { throw "Missing source: $file" }
}
& node (Join-Path $root 'sites/astatradon/tools/test-blackops-public-source.cjs')
if ($LASTEXITCODE -ne 0) { throw 'BLACK OPS source checks failed.' }
New-Item -ItemType Directory -Path $output | Out-Null
$entries = foreach ($file in $files) {
    $target = Join-Path $output $file
    New-Item -ItemType Directory -Path (Split-Path $target) -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $source $file) -Destination $target
    $hash = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash
    [pscustomobject]@{ path = $file; sha256 = $hash; bytes = (Get-Item -LiteralPath $target).Length }
}
$manifest = [ordered]@{ schema = 'astatradon.blackops.site-candidate.v1'; files = @($entries) }
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $output 'manifest.json') -Encoding utf8
foreach ($entry in $entries) {
    if ((Get-FileHash -LiteralPath (Join-Path $output $entry.path) -Algorithm SHA256).Hash -ne $entry.sha256) {
        throw "Hash mismatch: $($entry.path)"
    }
}
& (Join-Path $PSScriptRoot 'Test-BlackOpsSiteCandidate.ps1') -CandidateDirectory $output
Write-Output "Verified BLACK OPS static candidate: $output"
