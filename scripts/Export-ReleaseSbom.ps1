param([Parameter(Mandatory)][string]$Archive,[Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Archive).Path)
try {
    $entries=@($zip.Entries | Where-Object { $_.FullName -ceq 'dependency-sbom.spdx.json' })
    if ($entries.Count -ne 1 -or $entries[0].Length -gt 16777216) { throw 'Missing or invalid release SBOM.' }
    $reader=[IO.StreamReader]::new($entries[0].Open())
    try { $json=$reader.ReadToEnd() } finally { $reader.Dispose() }
    $sbom=$json | ConvertFrom-Json
    if ($sbom.spdxVersion -ne 'SPDX-2.3' -or @($sbom.packages).Count -eq 0) { throw 'Invalid SPDX inventory.' }
    New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
    $path=Join-Path $OutputDirectory 'dependency-sbom.spdx.json'
    [IO.File]::WriteAllText($path,$json,[Text.UTF8Encoding]::new($false))
    (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
} finally { $zip.Dispose() }
