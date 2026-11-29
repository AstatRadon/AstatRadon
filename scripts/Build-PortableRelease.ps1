param([string]$Version='0.1.7',[string]$LauncherVersion='auth-root-20261129-01')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$package=Join-Path $root "artifacts/portable-community-$($Version.Replace('.','-'))-build02/AstatRadon"
if(Test-Path -LiteralPath $package){throw "Portable output already exists: $package"}
New-Item -ItemType Directory -Path $package -Force | Out-Null
$sourceDesktop=Join-Path $root 'artifacts/owner-profile/desktop'
$sourceServer=Join-Path $root 'artifacts/owner-profile/server'
if(!(Test-Path (Join-Path $sourceDesktop 'AstatRadon.Desktop.exe'))){throw 'Desktop client not found.'}
$desktopTarget=Join-Path $package 'artifacts/owner-profile/desktop'
$serverTarget=Join-Path $package 'artifacts/owner-profile/server'
New-Item -ItemType Directory -Path $desktopTarget,$serverTarget -Force | Out-Null
Get-ChildItem -LiteralPath $sourceDesktop | Copy-Item -Destination $desktopTarget -Recurse
Get-ChildItem -LiteralPath $sourceServer | Copy-Item -Destination $serverTarget -Recurse
$startupRoot=Join-Path $root 'artifacts/startup'
New-Item -ItemType Directory -Path (Join-Path $package 'artifacts/startup/probe') -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $startupRoot 'files.tsv') -Destination (Join-Path $package 'artifacts/startup/files.tsv')
Get-ChildItem -LiteralPath (Join-Path $startupRoot 'probe') | Copy-Item -Destination (Join-Path $package 'artifacts/startup/probe') -Recurse
$launcher=Join-Path $startupRoot "releases/$LauncherVersion"
Get-ChildItem -LiteralPath $launcher -File | Copy-Item -Destination $package
@"
AstatRadon $Version · Community Gateway

1. Распакуйте весь архив в отдельную папку, например C:\Apps\AstatRadon.
2. Откройте AstatRadon.exe. Он запустит заставку, затем ASTAT Gateway.
3. Войдите в подтверждённый аккаунт. После входа откроется настольный клиент.
4. Для Nexus, Dispatch, Identity и Arsenal откройте Community & Intelligence в Gateway.

Ваши локальные данные находятся в профиле Windows и не входят в архив.
Для Community требуется подключение к Интернету. Внешние источники и инструменты
без подключённого поставщика явно обозначены в каталоге.

Чтобы обновиться, распакуйте новый архив в отдельную папку и запустите AstatRadon.exe.
"@ | Set-Content -LiteralPath (Join-Path $package 'README-START.txt') -Encoding utf8
$archive=Join-Path $root "artifacts/AstatRadon-$Version-win-x64.zip"
Compress-Archive -Path (Join-Path $package '*') -DestinationPath $archive -CompressionLevel Optimal
Get-FileHash -LiteralPath $archive -Algorithm SHA256 | Select-Object Algorithm,Hash,Path

