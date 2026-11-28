param([switch]$Inspect)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
Push-Location $root
try {
    dotnet publish src/AstatRadon.Startup/Probe -c Release -o artifacts/startup/probe
    if ($LASTEXITCODE) {throw 'Probe build failed'}
    & ./scripts/Build-StartupManifest.ps1
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    & $compiler /nologo /target:winexe /platform:x64 /optimize+ /win32icon:original\portable\Assets\App.ico /out:artifacts\startup\AstatRadon.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll src\AstatRadon.Startup\Startup.cs
    if($LASTEXITCODE) {throw 'Launcher build failed'}
    if($Inspect) {
        $process=Start-Process (Resolve-Path artifacts/startup/AstatRadon.exe) -ArgumentList '--inspect' -PassThru -Wait
        if($process.ExitCode) {throw 'Startup inspection failed'}
    }
} finally {Pop-Location}

