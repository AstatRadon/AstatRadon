param([Parameter(Mandatory=$true)][string]$Archive)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Archive).Path)
try {
    $required = @('AstatRadon.exe','AstatRadon.runtimeconfig.json','artifacts/owner-profile/desktop/AstatRadon.Desktop.exe','artifacts/startup/probe/Probe.dll','artifacts/startup/files.tsv','THIRD-PARTY-NOTICES.txt')
    $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $zip.Entries) {
        $name = $entry.FullName.Replace('\','/')
        if (!$names.Add($name)) { throw "Duplicate archive entry: $name" }
        if ($name.StartsWith('/') -or $name.Contains(':') -or ($name.Split('/') -contains '..')) { throw "Unsafe archive path: $name" }
        if ($name -match '(?i)(\.pdb|\.db|\.sqlite3?|\.env|\.ppk|\.pem|\.key|\.log)$') { throw "Private or debug file in archive: $name" }
        if ($name -match '^(?i)artifacts/' -and
            $name -notmatch '^(?i)artifacts/(?:$|owner-profile/(?:$|desktop/)|startup/(?:$|probe/|files\.tsv$))') {
            throw "Unexpected artifacts path: $name"
        }
    }
    foreach ($name in $required) { if (!$names.Contains($name)) { throw "Missing portable component: $name" } }
    $entriesByName = [Collections.Generic.Dictionary[string,object]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $zip.Entries) {
        $normalized = $entry.FullName.Replace('\','/')
        $entriesByName.Add($normalized, $entry)
    }
    $yaraPath = 'artifacts/owner-profile/desktop/Assets/Tools/YARA/yara64.exe'
    $yaraLicense = 'artifacts/owner-profile/desktop/Assets/Tools/YARA/LICENSE.txt'
    $yara = $entriesByName[$yaraPath]
    if ($null -eq $yara -or $null -eq $entriesByName[$yaraLicense]) { throw 'Missing bundled YARA or license.' }
    $yaraStream = $yara.Open()
    try {
        $yaraSha = [Security.Cryptography.SHA256]::Create()
        try { $yaraHash = ([BitConverter]::ToString($yaraSha.ComputeHash($yaraStream))).Replace('-','') } finally { $yaraSha.Dispose() }
    } finally { $yaraStream.Dispose() }
    if ($yaraHash -ne '6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2') {
        throw 'Bundled YARA hash mismatch.'
    }
    $manifestEntry = $entriesByName['artifacts/startup/files.tsv']
    $reader = [IO.StreamReader]::new($manifestEntry.Open())
    try { $lines = $reader.ReadToEnd() -split "\r?\n" } finally { $reader.Dispose() }
    $listed = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($line in $lines) {
        if ([string]::IsNullOrWhiteSpace($line)) { continue }
        $fields = $line.Split([char]9)
        if ($fields.Count -ne 4 -or $fields[0] -cne 'desktop' -or
            $fields[3] -notmatch '^[0-9a-fA-F]{64}$') { throw 'Invalid desktop manifest row.' }
        $relative = $fields[2].Replace('\','/')
        if (!$relative -or $relative.StartsWith('/') -or $relative.Contains(':') -or
            ($relative.Split('/') -contains '..') -or !$listed.Add($relative)) { throw 'Invalid desktop manifest path.' }
        $entry = $entriesByName['artifacts/owner-profile/desktop/' + $relative]
        if ($null -eq $entry) { throw "Missing manifest file: $relative" }
        $stream = $entry.Open()
        try {
            $sha = [Security.Cryptography.SHA256]::Create()
            try { $actual = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-','') } finally { $sha.Dispose() }
        } finally { $stream.Dispose() }
        if ($actual -ne $fields[3]) { throw "Desktop manifest hash mismatch: $relative" }
    }
    if ($listed.Count -eq 0) { throw 'Empty desktop manifest.' }
    $prefix = 'artifacts/owner-profile/desktop/'
    foreach ($entry in $zip.Entries) {
        if ($entry.FullName.Replace('\','/').StartsWith($prefix, [StringComparison]::Ordinal) -and !$entry.FullName.Replace('\','/').EndsWith('/')) {
            if (!$listed.Contains($entry.FullName.Replace('\','/').Substring($prefix.Length))) { throw "Unlisted desktop file: $($entry.FullName)" }
        }
    }

} finally { $zip.Dispose() }
Write-Output 'Portable archive structure and private-file checks passed.'
