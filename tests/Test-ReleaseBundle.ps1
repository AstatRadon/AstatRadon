param(
    [Parameter(Mandatory = $true)][string]$DesktopArchive,
    [Parameter(Mandatory = $true)][string]$WebsiteArchive,
    [Parameter(Mandatory = $true)][string]$ServerArchive
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Import-Module (Join-Path $PSScriptRoot '..\scripts\PublicLegalGate.psm1') -Force

function Assert-SafeZipEntries($archive) {
    $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $archive.Entries) {
        $name = $entry.FullName
        $segments = $name.TrimEnd('/').Split('/')
        $unixType = ($entry.ExternalAttributes -shr 16) -band 0xF000
        if ([string]::IsNullOrWhiteSpace($name) -or $name.Contains('\') -or
            $name.StartsWith('/') -or $name.Contains(':') -or
            $unixType -eq 0xA000 -or
            ($segments | Where-Object { $_ -in '', '.', '..' -or $_ -match '[\x00-\x1f<>:"|?*]|[. ]$|^(?i:con|prn|aux|nul|com[1-9]|lpt[1-9])(?:\.|$)' }) -or
            !$names.Add($name.TrimEnd('/'))) {
            throw "Unsafe or duplicate archive entry: $name"
        }
    }
}

function Get-ZipEntryText($archive, [string]$name) {
    $entry = $archive.GetEntry($name)
    if (!$entry) { throw "Required archive entry is missing: $name" }
    $reader = [IO.StreamReader]::new($entry.Open())
    try { return $reader.ReadToEnd() } finally { $reader.Dispose() }
}

function Get-ZipEntryBytes($archive, [string]$name) {
    $entry = $archive.GetEntry($name)
    if (!$entry) { throw "Required archive entry is missing: $name" }
    $stream = $entry.Open()
    $memory = [IO.MemoryStream]::new()
    try { $stream.CopyTo($memory); return ,$memory.ToArray() } finally { $memory.Dispose(); $stream.Dispose() }
}

$desktop = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $DesktopArchive).Path)
$website = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $WebsiteArchive).Path)
$server = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $ServerArchive).Path)
try {
    foreach ($archive in @($desktop, $website, $server)) { Assert-SafeZipEntries $archive }
    $desktopEntries = @($desktop.Entries)
    if ($desktopEntries | Where-Object { [IO.Path]::GetExtension($_.FullName) -ieq '.pdb' }) { throw 'Desktop archive contains PDB symbols.' }
    $desktopReadme = Get-ZipEntryText $desktop 'README-START.txt'
    $developmentDisclosure = 'AI-generated|ChatGPT|OpenAI|Codex|Claude|Aider|recovery build|recovered version|recovered code|decompil|source reconstruction|reconstruction of (?:the )?(?:WinUI|Desktop) source|ожидают восстановления исходников|восстановления исходников WinUI|PDB\s*(?:и|and)\s*XBF|восстановленных сервисов|восстановленного[^\n]*кода'
    if ($desktopReadme -match $developmentDisclosure) { throw 'Desktop release README exposes internal development or recovery history.' }
    $noticeEntry = $desktop.GetEntry('THIRD-PARTY-NOTICES.txt')
    $licenseFiles = @($desktopEntries | Where-Object { $_.FullName -like 'licenses/third-party/*' -and !$_.FullName.EndsWith('/') })
    if (!$noticeEntry -or $licenseFiles.Count -lt 1) { throw 'Desktop archive is missing third-party license notices.' }
    $licenseIndex = Get-ZipEntryText $desktop 'licenses/third-party-notices.json' | ConvertFrom-Json
    if ($licenseIndex.Count -lt 1) { throw 'Desktop license index contains no NuGet packages.' }
    foreach ($package in $licenseIndex) {
        foreach ($includedFile in $package.includedFiles) {
            if (!$desktop.GetEntry([string]$includedFile)) { throw "Desktop license index refers to a missing file: $includedFile" }
        }
    }

    $legalVersionSource = Get-Content -Raw (Join-Path $PSScriptRoot '..\src\AstatRadon.Core\Models\RegisterRequest.cs')
    $legalVersions = @{}
    foreach ($match in [regex]::Matches($legalVersionSource, 'public const string (Terms|Privacy) = "([^"]+)";')) {
        $legalVersions[$match.Groups[1].Value] = $match.Groups[2].Value
    }
    foreach ($legalPage in @(@{ Path = 'terms/index.html'; Key = 'Terms' }, @{ Path = 'privacy/index.html'; Key = 'Privacy' })) {
        if (!$legalVersions.ContainsKey($legalPage.Key)) { throw "Release registration is missing the $($legalPage.Key) legal version." }
        $legalHtml = Get-ZipEntryText $website $legalPage.Path
        try { $null=Assert-ApprovedPublicLegalHtml -Document $legalPage.Key -Html $legalHtml -ExpectedVersion ([string]$legalVersions[$legalPage.Key]) }
        catch { throw "Website release contains unapproved or mismatched legal copy at $($legalPage.Path): $($_.Exception.Message)" }
        $englishPath = $legalPage.Path.Replace('/index.html', '/en/index.html')
        $englishHtml = Get-ZipEntryText $website $englishPath
        try { $null=Assert-ApprovedPublicLegalHtml -Document $legalPage.Key -Html $englishHtml -ExpectedVersion ([string]$legalVersions[$legalPage.Key]) -Language en }
        catch { throw "Website release contains unapproved or mismatched legal copy at $englishPath" }
    }

    $release = Get-ZipEntryText $website 'download/release.json' | ConvertFrom-Json
    if ($release.name -ne 'AstatRadon-0.5.0-Beta-win-x64.zip') { throw "Unexpected public download name: $($release.name)" }
    $incremental = [Security.Cryptography.IncrementalHash]::CreateHash([Security.Cryptography.HashAlgorithmName]::SHA256)
    $downloadBytes = [long]0
    try {
        foreach ($part in $release.parts) {
            if ($part -notmatch '^part-\d+\.bin$') { throw "Unsafe download part name: $part" }
            $bytes = Get-ZipEntryBytes $website "download/$part"
            $incremental.AppendData($bytes)
            $downloadBytes += $bytes.LongLength
        }
        $downloadHash = [Convert]::ToHexString($incremental.GetHashAndReset()).ToLowerInvariant()
    } finally { $incremental.Dispose() }
    if ($release.parts.Count -ne 12 -or $downloadBytes -ne [long]$release.size -or $downloadHash -ne $release.sha256) {
        throw 'Website download chunks do not match their release manifest.'
    }
    $desktopSbom = Get-ZipEntryBytes $desktop 'dependency-sbom.spdx.json'
    $websiteSbom = Get-ZipEntryBytes $website 'download/dependency-sbom.spdx.json'
    $desktopSbomHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($desktopSbom)).ToLowerInvariant()
    $websiteSbomHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($websiteSbom)).ToLowerInvariant()
    if ($release.sbom -cne 'dependency-sbom.spdx.json' -or
        $release.sbomSha256 -ne $desktopSbomHash -or $websiteSbomHash -ne $desktopSbomHash) {
        throw 'Website SBOM does not match the selected Desktop archive.'
    }
    $sbom = [Text.Encoding]::UTF8.GetString($desktopSbom).TrimStart([char]0xFEFF) | ConvertFrom-Json
    if ($sbom.spdxVersion -ne 'SPDX-2.3' -or @($sbom.packages).Count -lt 1) {
        throw 'Desktop SBOM is invalid.'
    }
    $desktopFile = Get-Item -LiteralPath $DesktopArchive
    $desktopHash = (Get-FileHash -LiteralPath $DesktopArchive -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($desktopFile.Length -ne [long]$release.size -or $desktopHash -ne $release.sha256) { throw 'Website chunks do not reconstruct the selected Desktop archive.' }

    $serverManifest = Get-ZipEntryText $server 'release-manifest.json' | ConvertFrom-Json
    $websiteHash = (Get-FileHash -LiteralPath $WebsiteArchive -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($serverManifest.secretsIncluded -ne $false -or $serverManifest.desktopArchive.sha256 -ne $desktopHash -or $serverManifest.websiteArchive.sha256 -ne $websiteHash) { throw 'Server prep manifest does not describe the selected Desktop/Website archives or claims secrets are included.' }
    if (@($serverManifest.thirdPartyFiles).Count -lt 2) { throw 'Server prep archive is missing the server dependency license inventory or files.' }
    $serverLicenseIndex = Get-ZipEntryText $server 'licenses/third-party-notices.json' | ConvertFrom-Json
    if ($serverLicenseIndex.Count -lt 1) { throw 'Server license index contains no NuGet packages.' }
    foreach ($package in $serverLicenseIndex) {
        foreach ($includedFile in $package.includedFiles) {
            if (!$server.GetEntry([string]$includedFile)) { throw "Server license index refers to a missing file: $includedFile" }
        }
    }
    $serverEntries = @($server.Entries)
    if ($serverEntries | Where-Object { [IO.Path]::GetExtension($_.FullName) -ieq '.pdb' }) { throw 'Server prep archive contains PDB symbols.' }
    $runtimeConfig = Get-ZipEntryText $server 'api/AstatRadon.Server.runtimeconfig.json' | ConvertFrom-Json
    $includedFrameworks = @($runtimeConfig.runtimeOptions.includedFrameworks | ForEach-Object name)
    if ($includedFrameworks -notcontains 'Microsoft.NETCore.App' -or $includedFrameworks -notcontains 'Microsoft.AspNetCore.App') { throw 'Server prep API must bundle both .NET runtimes for self-contained deployment.' }
    foreach ($runtimeLibrary in @('api/libcoreclr.so', 'api/libhostfxr.so', 'api/libhostpolicy.so')) {
        if (!$server.GetEntry($runtimeLibrary)) { throw "Server prep API is missing its self-contained runtime library: $runtimeLibrary" }
    }
    foreach ($component in @(@{ Prefix = 'api'; Files = @($serverManifest.apiFiles) }, @{ Prefix = 'site'; Files = @($serverManifest.siteFiles) }, @{ Prefix = ''; Files = @($serverManifest.thirdPartyFiles) })) {
        foreach ($file in $component.Files) {
            $entryPath = if ($component.Prefix) { "$($component.Prefix)/$($file.path)" } else { $file.path }
            $entry = $server.GetEntry($entryPath)
            if (!$entry -or $entry.Length -ne [long]$file.size) { throw "Server manifest file is missing or size differs: $entryPath" }
            $bytes = Get-ZipEntryBytes $server $entryPath
            $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
            if ($hash -ne $file.sha256) { throw "Server manifest SHA-256 differs: $entryPath" }
        }
    }

    foreach ($asset in @('workspace/direct-messages.js', 'workspace/direct-messages.css')) {
        $siteAsset = Get-ZipEntryBytes $website $asset
        $apiAsset = Get-ZipEntryBytes $server "api/wwwroot/$asset"
        $siteAssetHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($siteAsset))
        $apiAssetHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($apiAsset))
        if ($siteAssetHash -ne $apiAssetHash) {
            throw "API static Workspace asset differs from the Website candidate: $asset"
        }
    }

    Write-Output "PASS Desktop: $($desktopEntries.Count) entries; $($licenseIndex.Count) NuGet packages; $($licenseFiles.Count) included license/notice files; no PDB."
    Write-Output "PASS Website: 12 chunks, $downloadBytes bytes, SHA-256 $downloadHash; neutral public filename."
    Write-Output "PASS Server prep: $($serverManifest.apiFiles.Count) API files match the Website direct-message assets; $($serverManifest.siteFiles.Count) Website, and $($serverLicenseIndex.Count) NuGet packages with $($serverManifest.thirdPartyFiles.Count) license/notice files match manifest; secretsIncluded=false; no PDB."
} finally {
    $desktop.Dispose()
    $website.Dispose()
    $server.Dispose()
}
