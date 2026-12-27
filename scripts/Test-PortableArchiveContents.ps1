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
} finally { $zip.Dispose() }
Write-Output 'Portable archive structure and private-file checks passed.'
