param(
    [Parameter(Mandatory=$true)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [ValidatePattern('^[A-Za-z0-9-]+$')][string]$BuildLabel='build62',
    [string]$ApiSourceDirectory='',
    [string]$WebsiteArchivePath='',
    [string]$DesktopArchivePath='',
    [string]$ArtifactRoot='',
    [string]$OutputArchivePath=''
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$repoArtifacts=(Resolve-Path (Join-Path $root 'artifacts')).Path
if([string]::IsNullOrWhiteSpace($ArtifactRoot)){$artifacts=$repoArtifacts}else{
    $artifactPath=[IO.Path]::GetFullPath($ArtifactRoot)
    New-Item -ItemType Directory -Path $artifactPath -Force|Out-Null
    $artifacts=(Resolve-Path -LiteralPath $artifactPath).Path
}
$apiSource=if([string]::IsNullOrWhiteSpace($ApiSourceDirectory)){Join-Path $artifacts "portable-community-$($Version.Replace('.','-'))-$BuildLabel/AstatRadon/artifacts/owner-profile/server"}else{[IO.Path]::GetFullPath($ApiSourceDirectory)}
$siteArchive=if([string]::IsNullOrWhiteSpace($WebsiteArchivePath)){Join-Path $artifacts "AstatRadon-Website-$Version-candidate.zip"}else{[IO.Path]::GetFullPath($WebsiteArchivePath)}
$desktopArchive=if([string]::IsNullOrWhiteSpace($DesktopArchivePath)){Join-Path $artifacts "AstatRadon-$Version-win-x64.zip"}else{[IO.Path]::GetFullPath($DesktopArchivePath)}
$routeSource=Join-Path $root 'docs/nginx/astatradon-api-routes.conf'
foreach($path in @($apiSource,$siteArchive,$desktopArchive,$routeSource)){if(!(Test-Path -LiteralPath $path)){throw "Required release input is missing: $path"}}
$stage=Join-Path $artifacts "server-release-prep-$Version"
if(Test-Path -LiteralPath $stage){
    $resolved=(Resolve-Path -LiteralPath $stage).Path
    if(!$resolved.StartsWith($artifacts+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Refusing to remove a staging path outside artifacts.'}
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
New-Item -ItemType Directory -Path $stage | Out-Null
$apiDestination=Join-Path $stage 'api'
New-Item -ItemType Directory -Path $apiDestination | Out-Null
Get-ChildItem -LiteralPath $apiSource -Force | Where-Object {$_.Extension -ne '.pdb'} | ForEach-Object {Copy-Item -LiteralPath $_.FullName -Destination $apiDestination -Recurse -Force}
$siteDestination=Join-Path $stage 'site'
Expand-Archive -LiteralPath $siteArchive -DestinationPath $siteDestination -Force
New-Item -ItemType Directory -Path (Join-Path $stage 'nginx') | Out-Null
Copy-Item -LiteralPath $routeSource -Destination (Join-Path $stage 'nginx/astatradon-api-routes.conf')
$releaseGuide=Join-Path $root "docs/PRODUCTION_RELEASE_$Version.md"
if(Test-Path -LiteralPath $releaseGuide){Copy-Item -LiteralPath $releaseGuide -Destination (Join-Path $stage 'DEPLOYMENT-GUIDE.md')}
$forbidden=Get-ChildItem -LiteralPath $stage -Force -Recurse | Where-Object {
    $_.Name -in '.git','.codex','.env' -or $_.Extension.ToLowerInvariant() -in '.ppk','.pem','.key','.pfx','.p12','.dump' -or $_.Name -match '(?i)credential|secret|token'
}
if($forbidden){throw "Refusing to package sensitive-looking path: $($forbidden[0].FullName)"}
$apiFiles=Get-ChildItem -LiteralPath $apiDestination -File -Recurse | Sort-Object FullName | ForEach-Object {
    [ordered]@{path=$_.FullName.Substring($apiDestination.Length+1).Replace('\','/');size=$_.Length;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$siteFiles=Get-ChildItem -LiteralPath $siteDestination -File -Recurse | Sort-Object FullName | ForEach-Object {
    [ordered]@{path=$_.FullName.Substring($siteDestination.Length+1).Replace('\','/');size=$_.Length;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$manifest=[ordered]@{
    version=$Version
    channel='Beta'
    createdUtc=[DateTime]::UtcNow.ToString('o')
    desktopArchive=[ordered]@{name=(Split-Path $desktopArchive -Leaf);size=(Get-Item $desktopArchive).Length;sha256=(Get-FileHash $desktopArchive -Algorithm SHA256).Hash.ToLowerInvariant()}
    websiteArchive=[ordered]@{name=(Split-Path $siteArchive -Leaf);size=(Get-Item $siteArchive).Length;sha256=(Get-FileHash $siteArchive -Algorithm SHA256).Hash.ToLowerInvariant()}
    apiFiles=@($apiFiles)
    siteFiles=@($siteFiles)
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
$zip=if([string]::IsNullOrWhiteSpace($OutputArchivePath)){Join-Path $artifacts "AstatRadon-Server-Release-$Version-preparation.zip"}else{[IO.Path]::GetFullPath($OutputArchivePath)}
$zipPrefix=$artifacts.TrimEnd([IO.Path]::DirectorySeparatorChar)+[IO.Path]::DirectorySeparatorChar;if(!$zip.StartsWith($zipPrefix,[StringComparison]::OrdinalIgnoreCase)){throw 'Output archive must stay inside the artifact root.'};if(Test-Path -LiteralPath $zip){throw "Refusing to overwrite an existing archive: $zip"}
$compressArgs=@{Path=(Join-Path $stage '*');DestinationPath=$zip;CompressionLevel='Optimal'};Compress-Archive @compressArgs
Get-FileHash -LiteralPath $zip -Algorithm SHA256 | Select-Object Algorithm,Hash,Path
Write-Output "Prepared files: $stage"
Write-Output 'Production was not contacted or modified.'
