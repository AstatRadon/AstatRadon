param([switch]$Inspect,[string]$VersionName=(Get-Date -Format 'yyyyMMdd-HHmmss'))
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
Push-Location $root
try {
    if($VersionName -notmatch '^[A-Za-z0-9._-]{1,64}$') {throw 'VersionName may contain only letters, digits, dots, underscores and hyphens.'}
    dotnet publish src/AstatRadon.Startup/Probe -c Release -r win-x64 --self-contained true -o artifacts/startup/probe
    if ($LASTEXITCODE) {throw 'Probe build failed'}
    & ./scripts/Build-StartupManifest.ps1
    $output=Join-Path $root "artifacts/startup/releases/$VersionName"
    New-Item -ItemType Directory -Path $output -Force | Out-Null
    dotnet publish src/AstatRadon.Startup/AstatRadon.Startup.csproj -c Release -r win-x64 --self-contained true -o $output
    if($LASTEXITCODE) {throw 'Gateway launcher build failed'}
    if($Inspect) {
        $process=Start-Process (Resolve-Path (Join-Path $output 'AstatRadon.exe')) -ArgumentList '--inspect' -PassThru -Wait
        if($process.ExitCode) {throw 'Startup inspection failed'}
    }
} finally {Pop-Location}
