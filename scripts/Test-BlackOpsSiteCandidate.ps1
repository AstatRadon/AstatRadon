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
# Check the root and manifest before reading any candidate content.
$rootItem = Get-Item -LiteralPath $root -Force
$manifestItem = Get-Item -LiteralPath $manifestPath -Force
foreach ($item in @($rootItem, $manifestItem)) {
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Reparse points are not allowed.' }
}
if ($manifestItem.PSIsContainer -or $manifestItem.Length -gt 16384) { throw 'Invalid manifest file.' }

# ConvertFrom-Json can silently collapse duplicate names. Check the original JSON first.
$manifestText = Get-Content -LiteralPath $manifestPath -Raw
$jsonOptions = [System.Text.Json.JsonDocumentOptions]::new()
$jsonOptions.MaxDepth = 8
$parsed = [System.Text.Json.JsonDocument]::Parse([string]$manifestText, $jsonOptions)
function Assert-JsonFields($element, [string[]]$expectedFields) {
    if ($element.ValueKind -ne [System.Text.Json.JsonValueKind]::Object) { throw 'Expected JSON object.' }
    $actualFields = @($element.EnumerateObject() | ForEach-Object { $_.Name })
    if ($actualFields.Count -ne $expectedFields.Count) { throw 'Unexpected JSON fields.' }
    foreach ($field in $actualFields) {
        if ($field -cnotin $expectedFields) { throw 'Unexpected JSON field name.' }
    }
}
function Assert-UniqueJsonNames([System.Text.Json.JsonElement]$element) {
    if ($element.ValueKind -eq [System.Text.Json.JsonValueKind]::Object) {
        $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        foreach ($property in $element.EnumerateObject()) {
            if (!$names.Add($property.Name)) { throw 'Duplicate JSON property.' }
            Assert-UniqueJsonNames $property.Value
        }
    } elseif ($element.ValueKind -eq [System.Text.Json.JsonValueKind]::Array) {
        foreach ($value in $element.EnumerateArray()) { Assert-UniqueJsonNames $value }
    }
}
try {
    Assert-UniqueJsonNames $parsed.RootElement
    Assert-JsonFields $parsed.RootElement @('schema','files')
    $fileArray = $parsed.RootElement.GetProperty('files')
    if ($fileArray.ValueKind -ne [System.Text.Json.JsonValueKind]::Array) { throw 'Expected files array.' }
    foreach ($entry in $fileArray.EnumerateArray()) { Assert-JsonFields $entry @('path','sha256','bytes') }
} finally { $parsed.Dispose() }

$manifest = $manifestText | ConvertFrom-Json
if ($manifest.schema -cne 'astatradon.blackops.site-candidate.v1' -or @($manifest.files).Count -ne $expected.Count) {
    throw 'Invalid BLACK OPS candidate manifest.'
}
$seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($entry in $manifest.files) {
    if ($entry.path -cnotin $expected -or !$seen.Add([string]$entry.path)) { throw 'Unexpected or duplicate path.' }
    if ($entry.sha256 -isnot [string] -or $entry.sha256 -notmatch '^[0-9A-Fa-f]{64}$' -or
        $entry.bytes -isnot [long] -or $entry.bytes -lt 0) { throw 'Invalid file metadata.' }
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
$actual = [Collections.Generic.List[IO.FileInfo]]::new()
$directories = [Collections.Generic.Stack[IO.DirectoryInfo]]::new()
$directories.Push($rootItem)
while ($directories.Count -gt 0) {
    $directory = $directories.Pop()
    foreach ($child in $directory.EnumerateFileSystemInfos()) {
        if ($child.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Reparse points are not allowed.' }
        if ($child -is [IO.DirectoryInfo]) { $directories.Push($child) }
        elseif ($child -is [IO.FileInfo]) { $actual.Add($child) }
    }
}
if ($actual.Count -ne ($expected.Count + 1)) { throw 'Unexpected candidate files.' }
Write-Output "Verified $($seen.Count) BLACK OPS files."
