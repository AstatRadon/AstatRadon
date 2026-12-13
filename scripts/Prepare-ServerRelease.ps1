param([Parameter(Mandatory=$true)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,[ValidatePattern('^[A-Za-z0-9-]+$')][string]$BuildLabel='build62',[ValidatePattern('^[A-Za-z0-9-]+$')][string]$PreparationLabel='',[string]$ApiSourceDirectory='',[string]$SiteArchive='',[string]$DesktopArchive='')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$artifacts=(Resolve-Path (Join-Path $root 'artifacts')).Path
$apiSource=if([string]::IsNullOrWhiteSpace($ApiSourceDirectory)){Join-Path $artifacts "portable-community-$($Version.Replace('.','-'))-$BuildLabel/AstatRadon/artifacts/owner-profile/server"}else{[IO.Path]::GetFullPath($ApiSourceDirectory)}
$siteArchive=if([string]::IsNullOrWhiteSpace($SiteArchive)){Join-Path $artifacts "AstatRadon-Website-$Version-candidate.zip"}elseif([IO.Path]::IsPathRooted($SiteArchive)){[IO.Path]::GetFullPath($SiteArchive)}else{[IO.Path]::GetFullPath((Join-Path $root $SiteArchive))}
$desktopArchive=if([string]::IsNullOrWhiteSpace($DesktopArchive)){Join-Path $artifacts "AstatRadon-$Version-win-x64.zip"}elseif([IO.Path]::IsPathRooted($DesktopArchive)){[IO.Path]::GetFullPath($DesktopArchive)}else{[IO.Path]::GetFullPath((Join-Path $root $DesktopArchive))}
foreach($inputArchive in @($siteArchive,$desktopArchive)){if(!$inputArchive.StartsWith($artifacts+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Release archives must be located within artifacts.'}}
$routeSource=Join-Path $root 'docs/nginx/astatradon-api-routes.conf'
foreach($path in @($apiSource,$siteArchive,$desktopArchive,$routeSource)){if(!(Test-Path -LiteralPath $path)){throw "Required release input is missing: $path"}}
$labelSuffix=if([string]::IsNullOrWhiteSpace($PreparationLabel)){''}else{"-$PreparationLabel"}
$stage=Join-Path $artifacts "server-release-prep-$Version$labelSuffix"
if(Test-Path -LiteralPath $stage){
    $resolved=(Resolve-Path -LiteralPath $stage).Path
    if(!$resolved.StartsWith($artifacts+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Refusing to remove a staging path outside artifacts.'}
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
New-Item -ItemType Directory -Path $stage | Out-Null
$apiDestination=Join-Path $stage 'api'
New-Item -ItemType Directory -Path $apiDestination | Out-Null
Get-ChildItem -LiteralPath $apiSource -Force | Where-Object {$_.Extension -ne '.pdb'} | ForEach-Object {Copy-Item -LiteralPath $_.FullName -Destination $apiDestination -Recurse -Force}
if(!(Test-Path -LiteralPath (Join-Path $apiDestination 'libSkiaSharp.so'))){throw 'Linux x64 API publish is missing the required SkiaSharp native decoder.'}
$runtimeConfigPath=Join-Path $apiDestination 'AstatRadon.Server.runtimeconfig.json'
if(!(Test-Path -LiteralPath $runtimeConfigPath)){throw 'Linux x64 API publish is missing its runtime configuration.'}
$runtimeOptions=(Get-Content -LiteralPath $runtimeConfigPath -Raw|ConvertFrom-Json).runtimeOptions
$includedFrameworks=@($runtimeOptions.includedFrameworks|ForEach-Object name)
if($includedFrameworks -notcontains 'Microsoft.NETCore.App' -or $includedFrameworks -notcontains 'Microsoft.AspNetCore.App'){throw 'Linux x64 API publish must include both .NET runtimes for self-contained production deployment.'}
foreach($runtimeLibrary in @('libcoreclr.so','libhostfxr.so','libhostpolicy.so')){if(!(Test-Path -LiteralPath (Join-Path $apiDestination $runtimeLibrary))){throw "Self-contained Linux API runtime is missing $runtimeLibrary."}}
# Keep the API-served Control Center and its Russian labels aligned with the canonical site source.
$siteSource=Join-Path $root 'sites/astatradon/src'
foreach($relativePath in @('control/control.js','control/index.html','workspace/workspace.js','workspace/index.html','localization/ru-RU.js')){
    $sourcePath=Join-Path $siteSource $relativePath
    $destinationPath=Join-Path $apiDestination $relativePath
    if(!(Test-Path -LiteralPath $sourcePath -PathType Leaf)){throw "Canonical website asset is missing: $sourcePath"}
    New-Item -ItemType Directory -Path (Split-Path $destinationPath) -Force | Out-Null
    Copy-Item -LiteralPath $sourcePath -Destination $destinationPath -Force
}
# Keep the API's actual static-file root aligned with the canonical Workspace
# private-message assets. These files are loaded by the served Workspace HTML.
foreach($relativePath in @('workspace/direct-messages.js','workspace/direct-messages.css')){
    $sourcePath=Join-Path $siteSource $relativePath
    $destinationPath=Join-Path $apiDestination "wwwroot/$relativePath"
    if(!(Test-Path -LiteralPath $sourcePath -PathType Leaf)){throw "Canonical website asset is missing: $sourcePath"}
    New-Item -ItemType Directory -Path (Split-Path $destinationPath) -Force | Out-Null
    Copy-Item -LiteralPath $sourcePath -Destination $destinationPath -Force
}
& (Join-Path $PSScriptRoot 'Collect-ThirdPartyNotices.ps1') `
    -AssetsFile (Join-Path $root 'src/AstatRadon.Server/obj/project.assets.json') `
    -OutputDirectory $stage `
    -Component 'Server API'
if(!$?){throw 'Server API third-party license and notice collection failed.'}
& (Join-Path $PSScriptRoot 'Sync-ControlCenterCompression.ps1') -WwwRoot $apiDestination
$siteDestination=Join-Path $stage 'site'
Expand-Archive -LiteralPath $siteArchive -DestinationPath $siteDestination -Force
New-Item -ItemType Directory -Path (Join-Path $stage 'nginx') | Out-Null
Copy-Item -LiteralPath $routeSource -Destination (Join-Path $stage 'nginx/astatradon-api-routes.conf')
$releaseGuide=Join-Path $root "docs/PRODUCTION_RELEASE_$Version.md"
if(Test-Path -LiteralPath $releaseGuide){Copy-Item -LiteralPath $releaseGuide -Destination (Join-Path $stage 'DEPLOYMENT-GUIDE.md')}
$forbidden=Get-ChildItem -LiteralPath $stage -Force -Recurse | Where-Object {
    $_.Name -in '.git','.codex','.env' -or $_.Extension.ToLowerInvariant() -in '.ppk','.pem','.key','.pfx','.p12','.dump' -or ($_.Extension -notin '.dll','.exe' -and $_.Name -match '(?i)credential|secret|token')
}
if($forbidden){throw "Refusing to package sensitive-looking path: $($forbidden[0].FullName)"}
$apiFiles=Get-ChildItem -LiteralPath $apiDestination -File -Recurse | Sort-Object FullName | ForEach-Object {
    [ordered]@{path=$_.FullName.Substring($apiDestination.Length+1).Replace('\','/');size=$_.Length;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$siteFiles=Get-ChildItem -LiteralPath $siteDestination -File -Recurse | Sort-Object FullName | ForEach-Object {
    [ordered]@{path=$_.FullName.Substring($siteDestination.Length+1).Replace('\','/');size=$_.Length;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$thirdPartyFiles=Get-ChildItem -LiteralPath $stage -File -Recurse | Where-Object { $_.FullName.StartsWith((Join-Path $stage 'licenses')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or $_.FullName -eq (Join-Path $stage 'THIRD-PARTY-NOTICES.txt') } | Sort-Object FullName | ForEach-Object {
    [ordered]@{path=$_.FullName.Substring($stage.Length+1).Replace('\','/');size=$_.Length;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$manifest=[ordered]@{
    version=$Version
    channel='Beta'
    createdUtc=[DateTime]::UtcNow.ToString('o')
    desktopArchive=[ordered]@{name=(Split-Path $desktopArchive -Leaf);size=(Get-Item $desktopArchive).Length;sha256=(Get-FileHash $desktopArchive -Algorithm SHA256).Hash.ToLowerInvariant()}
    websiteArchive=[ordered]@{name=(Split-Path $siteArchive -Leaf);size=(Get-Item $siteArchive).Length;sha256=(Get-FileHash $siteArchive -Algorithm SHA256).Hash.ToLowerInvariant()}
    apiFiles=@($apiFiles)
    siteFiles=@($siteFiles)
    thirdPartyFiles=@($thirdPartyFiles)
    nginxRoutesSha256=(Get-FileHash (Join-Path $stage 'nginx/astatradon-api-routes.conf') -Algorithm SHA256).Hash.ToLowerInvariant()
    nginxRoutes='nginx/astatradon-api-routes.conf'
    secretsIncluded=$false
}|ConvertTo-Json -Depth 8
Set-Content -LiteralPath (Join-Path $stage 'release-manifest.json') -Value $manifest -Encoding utf8
$notes=@"
ASTATRADON SERVER RELEASE PREPARATION · $Version

This bundle is a local staging artifact. It has not been deployed.
It contains the API publish output (without PDB symbols), the website static candidate,
the candidate Nginx API routes and a per-file SHA-256 manifest. No server secrets or
database dumps are included.

Before any production switch:
1. Verify the exact current site/API symlink targets and service command on the VPS.
2. Create a root-only PostgreSQL custom-format backup and verify its file size.
3. Copy the current Nginx vhost, site target and API target to a dated root-only backup.
4. Apply this API/site pair only to an isolated test database/server first; startup runs
   additive schema initialization.
5. Validate the candidate routes inside the existing TLS server block, run nginx -t,
   and verify authenticated/unauthenticated API behavior and component health.
6. Keep the previous immutable site/API releases and backups until the new release is
   verified. To roll back code, restore both previous symlink targets and the saved
   Nginx file; do not drop additive tables or restore the database unless necessary.
7. Production publishing remains gated on those checks and separate owner approval.

Never copy /etc/astatradon/api.env into the bundle or overwrite it during deployment.
"@
Set-Content -LiteralPath (Join-Path $stage 'DEPLOYMENT-PREPARATION.txt') -Value $notes -Encoding utf8
$zip=Join-Path $artifacts "AstatRadon-Server-Release-$Version$labelSuffix-preparation.zip"
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal -Force
& (Join-Path $root 'tests/Test-ReleaseBundle.ps1') -DesktopArchive $desktopArchive -WebsiteArchive $siteArchive -ServerArchive $zip
if(!$?){throw 'Cross-archive release bundle verification failed.'}
Get-FileHash -LiteralPath $zip -Algorithm SHA256 | Select-Object Algorithm,Hash,Path
Write-Output "Prepared files: $stage"
Write-Output 'Production was not contacted or modified.'
