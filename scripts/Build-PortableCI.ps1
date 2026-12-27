$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
$stage = Join-Path (Get-Location) 'artifacts/portable-ci-stage/AstatRadon'
$output = Join-Path (Get-Location) 'artifacts/portable-ci'
if (Test-Path -LiteralPath $stage) { throw 'Portable staging directory already exists. Use a clean checkout.' }
New-Item -ItemType Directory -Force -Path $stage,$output | Out-Null
$desktop = Join-Path $stage 'artifacts/owner-profile/desktop'
$probe = Join-Path $stage 'artifacts/startup/probe'
function Publish-PortableProject([string]$Project,[string]$Destination) {
    dotnet publish $Project -c Release -r win-x64 --self-contained true -o $Destination '-p:DefaultItemExcludesInProjectFolder=**\artifacts\**' -p:Version=0.5.0 -p:DebugType=None -p:DebugSymbols=false
    if ($LASTEXITCODE -ne 0) { throw "Publish failed for $Project" }
}
Publish-PortableProject 'src/AstatRadon.Desktop/AstatRadon.Desktop.csproj' $desktop
Publish-PortableProject 'src/AstatRadon.Startup/AstatRadon.Startup.csproj' $stage
Publish-PortableProject 'src/AstatRadon.Startup/Probe/Probe.csproj' $probe
Get-ChildItem -LiteralPath $stage -File -Recurse -Filter '*.pdb' | Remove-Item -Force
& ./scripts/Export-DependencySbom.ps1 -AssetsFile 'src/AstatRadon.Desktop/obj/project.assets.json' -OutputFile (Join-Path $stage 'dependency-sbom.spdx.json')
& ./scripts/Collect-ThirdPartyNotices.ps1 -AssetsFile 'src/AstatRadon.Desktop/obj/project.assets.json' -OutputDirectory $stage
$manifest = foreach ($file in Get-ChildItem -LiteralPath $desktop -File -Recurse) {
    $relative = $file.FullName.Substring($desktop.Length + 1)
    "desktop`tDesktop`t$relative`t$((Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash)"
}
$manifestPath = Join-Path $stage 'artifacts/startup/files.tsv'
$manifest | Set-Content -LiteralPath $manifestPath -Encoding utf8
foreach ($required in 'AstatRadon.exe','artifacts/owner-profile/desktop/AstatRadon.Desktop.exe','artifacts/startup/probe/Probe.dll','artifacts/startup/files.tsv','THIRD-PARTY-NOTICES.txt') {
    if (!(Test-Path -LiteralPath (Join-Path $stage $required) -PathType Leaf)) { throw "Missing $required" }
}
$archive = Join-Path $output 'AstatRadon-0.5.0-win-x64.zip'
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $archive -CompressionLevel Optimal
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($archive)
try {
    if ($zip.Entries | Where-Object { $_.FullName -like '*.pdb' }) { throw 'Unexpected debug symbols' }
    if ($zip.Entries.Count -lt 100) { throw 'Portable archive is incomplete' }
} finally { $zip.Dispose() }
& ./scripts/Test-PortableArchiveContents.ps1 -Archive $archive
(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash | Set-Content -LiteralPath "$archive.sha256" -Encoding ascii
