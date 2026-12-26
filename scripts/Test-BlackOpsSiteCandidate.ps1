param([Parameter(Mandatory=$true)][string]$CandidateDirectory)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $CandidateDirectory).Path
$expected = @(
    'black-ops/index.html',
    'black-ops/en/index.html',
    'black-ops/announcement/index.html',
    'black-ops/en/announcement/index.html',
    'black-ops/black-ops.css',
    'black-ops/contacts.js'
)
$manifestPath = Join-Path $root 'manifest.json'
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
if ($manifest.schema -ne 'astatradon.blackops.site-candidate.v1' -or @($manifest.files).Count -ne $expected.Count) {
    throw 'Invalid BLACK OPS candidate manifest.'
}
$seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($entry in $manifest.files) {
    if ($entry.path -notin $expected -or !$seen.Add([string]$entry.path)) { throw 'Unexpected or duplicate path.' }
    $path = Join-Path $root $entry.path
    $item = Get-Item -LiteralPath $path
    $cursor = $item
    while ($null -ne $cursor) {
        if ($cursor.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Reparse points are not allowed.' }
        if ($cursor.FullName -eq $root) { break }
        $cursor = if ($cursor -is [IO.FileInfo]) { $cursor.Directory } else { $cursor.Parent }
    }
    if ($null -eq $cursor) { throw 'Candidate path is outside the root.' }
    if ($item.PSIsContainer -or $item.Length -ne $entry.bytes -or
        (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $entry.sha256) {
        throw "Candidate file mismatch: $($entry.path)"
    }
}
$actual = @(Get-ChildItem -LiteralPath $root -Recurse -Force -File)
if ($actual.Count -ne ($expected.Count + 1)) { throw 'Unexpected candidate files.' }
Write-Output "Verified $($seen.Count) BLACK OPS files."
