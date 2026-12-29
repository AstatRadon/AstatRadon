param([Parameter(Mandatory=$true)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,[AllowEmptyString()][ValidatePattern('^$|^[A-Za-z0-9-]+$')][string]$LauncherVersion='',[ValidatePattern('^[A-Za-z0-9-]+$')][string]$BuildLabel='build62',[string]$OutputArchive='',[string]$BuildBaseOutputPath='',[string]$StagingRoot='')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$startupRoot=Join-Path $root 'artifacts/startup'
$probeRoot=Join-Path $startupRoot 'probe'
if(!(Test-Path -LiteralPath $probeRoot -PathType Container)){throw "Required startup probe directory is missing: $probeRoot"}
if([string]::IsNullOrWhiteSpace($LauncherVersion)){
    $launcherCandidate=Get-ChildItem -LiteralPath (Join-Path $startupRoot 'releases') -Directory -ErrorAction SilentlyContinue |
        Where-Object { (Test-Path -LiteralPath (Join-Path $_.FullName 'AstatRadon.exe')) -and (Test-Path -LiteralPath (Join-Path $_.FullName 'AstatRadon.runtimeconfig.json')) } |
        Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
    if($null -eq $launcherCandidate){throw 'No complete startup launcher release was found under artifacts/startup/releases.'}
    $LauncherVersion=$launcherCandidate.Name
    $launcher=$launcherCandidate.FullName
} else {
    $launcher=Join-Path $startupRoot "releases/$LauncherVersion"
    if(!(Test-Path -LiteralPath $launcher -PathType Container)){throw "Requested startup launcher release is missing: $launcher"}
    if(!(Test-Path -LiteralPath (Join-Path $launcher 'AstatRadon.exe')) -or !(Test-Path -LiteralPath (Join-Path $launcher 'AstatRadon.runtimeconfig.json'))){throw "Requested startup launcher release is incomplete: $launcher"}
}
$stagingParent=if([string]::IsNullOrWhiteSpace($StagingRoot)){Join-Path $root 'artifacts'}else{[IO.Path]::GetFullPath($StagingRoot)}
$package=Join-Path $stagingParent "portable-community-$($Version.Replace('.','-'))-$BuildLabel/AstatRadon"
if(Test-Path -LiteralPath $package){throw "Portable output already exists: $package"}
if(![string]::IsNullOrWhiteSpace($BuildBaseOutputPath)){
    $buildBase=[IO.Path]::GetFullPath($BuildBaseOutputPath)
    $packageFull=[IO.Path]::GetFullPath($package)
    if($buildBase.Equals($packageFull,[StringComparison]::OrdinalIgnoreCase) -or
       $buildBase.StartsWith($packageFull+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
        throw 'BuildBaseOutputPath must not be inside the portable package directory.'
    }
}
New-Item -ItemType Directory -Path $package -Force | Out-Null
$desktopTarget=Join-Path $package 'artifacts/owner-profile/desktop'
New-Item -ItemType Directory -Path $desktopTarget -Force | Out-Null
$assemblyVersion="$Version.0"
$publishArgs=@((Join-Path $root 'src/AstatRadon.Desktop/AstatRadon.Desktop.csproj'),'-c','Release','-r','win-x64','--self-contained','true','-o',$desktopTarget,'-p:DefaultItemExcludesInProjectFolder=**\artifacts\**',"-p:Version=$Version","-p:AssemblyVersion=$assemblyVersion","-p:FileVersion=$assemblyVersion","-p:InformationalVersion=$Version")
if(![string]::IsNullOrWhiteSpace($BuildBaseOutputPath)){
    $publishArgs+= "-p:BaseOutputPath=$buildBase$([IO.Path]::DirectorySeparatorChar)"
}
& dotnet publish @publishArgs
if($LASTEXITCODE){throw 'Native WinUI desktop publish failed.'}
New-Item -ItemType Directory -Path (Join-Path $package 'artifacts/startup/probe') -Force | Out-Null
Get-ChildItem -LiteralPath $probeRoot | Copy-Item -Destination (Join-Path $package 'artifacts/startup/probe') -Recurse
Get-ChildItem -LiteralPath $launcher -File | Where-Object Extension -ne '.pdb' | Copy-Item -Destination $package
# Portable clients do not need diagnostic symbols. Keep them in the source/build
# directories for local debugging, but do not distribute them in either component.
Get-ChildItem -LiteralPath $package -File -Recurse -Filter '*.pdb' | Remove-Item -Force
& (Join-Path $PSScriptRoot 'Collect-ThirdPartyNotices.ps1') `
    -AssetsFile (Join-Path $root 'src/AstatRadon.Desktop/obj/project.assets.json') `
    -OutputDirectory $package
if(!$?){throw 'Third-party license and notice collection failed.'}
& (Join-Path $PSScriptRoot 'Export-DependencySbom.ps1') -AssetsFile (Join-Path $root 'src/AstatRadon.Desktop/obj/project.assets.json') -OutputFile (Join-Path $package 'dependency-sbom.spdx.json')
$manifest=foreach($part in 'desktop') {
    $base=Join-Path $package "artifacts/owner-profile/$part"
    foreach($file in Get-ChildItem -LiteralPath $base -File -Recurse) {
        # All packaged desktop files are included in the integrity manifest.
        $relative=$file.FullName.Substring($base.Length+1)
        $group=switch -Regex ($relative) {
            '^AstatRadon\.(Desktop|Core|Application|Infrastructure|Server)\.' {"AstatRadon.$($Matches[1])";break}
            'Sqlite|sqlite3' {'SQLite';break}
            'CommunityToolkit' {'CommunityToolkit.Mvvm';break}
            '^Microsoft\.Extensions\.' {$file.BaseName;break}
            '^Assets\\|\.pri$|\.xbf$' {'Ресурсы интерфейса';break}
            'WinUI|Microsoft\.UI|WinRT|Microsoft\.Windows|\.winmd|\.mui$' {'Windows App SDK / WinUI';break}
            '^System\.|^Microsoft\.NET|coreclr|hostfxr|hostpolicy|clrjit|^mscor|^netstandard' {'.NET Runtime';break}
            'MailKit|MimeKit|Npgsql|BouncyCastle' {$file.BaseName;break}
            'WebView2' {'WebView2 Loader';break}
            default {'Компоненты поставки';break}
        }
        "$part`t$group`t$relative`t$((Get-FileHash -LiteralPath $file.FullName).Hash)"
    }
}
$manifestPath=Join-Path $package 'artifacts/startup/files.tsv'
$manifest | Set-Content -LiteralPath $manifestPath -Encoding utf8
@"
AstatRadon $Version · Intelligence Desktop

Windows 10 version 1809 or later, x64. The .NET runtime is included in this package.

1. Распакуйте весь архив в отдельную папку, например C:\Apps\AstatRadon.
2. Откройте AstatRadon.exe. Он запустит заставку, затем ASTAT Gateway.
3. Последние публичные новости доступны без входа. Для профиля, Nexus, отметок прочтения и полного архива войдите в подтверждённый аккаунт.
4. Локальные инструменты Arsenal доступны без входа; сетевые функции показывают статус подключения.

Ваши локальные данные находятся в профиле Windows и не входят в архив.
Для синхронизации профиля, новостей и Community требуется подключение к Интернету. Внешние источники и инструменты
без подключённого поставщика явно обозначены в каталоге.

Чтобы обновиться, распакуйте новый архив в отдельную папку и запустите AstatRadon.exe.

Сведения о сторонних компонентах и включённые уведомления об их лицензиях находятся в THIRD-PARTY-NOTICES.txt и папке licenses.
"@ | Set-Content -LiteralPath (Join-Path $package 'README-START.txt') -Encoding utf8
$artifactsRoot=(Resolve-Path -LiteralPath (Join-Path $root 'artifacts')).Path
$archive=if([string]::IsNullOrWhiteSpace($OutputArchive)){Join-Path $artifactsRoot "AstatRadon-$Version-win-x64.zip"}elseif([IO.Path]::IsPathRooted($OutputArchive)){[IO.Path]::GetFullPath($OutputArchive)}else{[IO.Path]::GetFullPath((Join-Path $root $OutputArchive))}
$allowedArchiveRoot=if([string]::IsNullOrWhiteSpace($StagingRoot)){$artifactsRoot}else{[IO.Path]::GetFullPath($StagingRoot).TrimEnd([IO.Path]::DirectorySeparatorChar)}
if(!$archive.StartsWith($allowedArchiveRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Portable archive output must stay inside the selected staging root.'}
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($archive)) | Out-Null
if(Test-Path -LiteralPath $archive){throw "Portable archive output already exists: $archive"}
Compress-Archive -Path (Join-Path $package '*') -DestinationPath $archive -CompressionLevel Optimal -Force
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[System.IO.Compression.ZipFile]::OpenRead($archive)
try {
    $symbols=$zip.Entries | Where-Object { [IO.Path]::GetExtension($_.FullName) -ieq '.pdb' }
    if($symbols){throw "Portable archive unexpectedly contains PDB symbols: $($symbols.FullName -join ', ')"}
} finally {
    $zip.Dispose()
}
Get-FileHash -LiteralPath $archive -Algorithm SHA256 | Select-Object Algorithm,Hash,Path








