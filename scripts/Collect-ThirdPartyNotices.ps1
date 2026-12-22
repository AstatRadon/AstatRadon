param(
    [Parameter(Mandatory = $true)][string]$AssetsFile,
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [ValidatePattern('^[A-Za-z0-9 .-]+$')][string]$Component = 'Desktop'
)

$ErrorActionPreference = 'Stop'
$assetsPath = (Resolve-Path -LiteralPath $AssetsFile).Path
if (!(Test-Path -LiteralPath $assetsPath -PathType Leaf)) { throw 'NuGet dependency assets must be a file.' }
$assets = Get-Content -LiteralPath $assetsPath -Raw | ConvertFrom-Json
$packageRoot = @($assets.packageFolders.PSObject.Properties | Select-Object -First 1)[0].Name
if ([string]::IsNullOrWhiteSpace($packageRoot) -or !(Test-Path -LiteralPath $packageRoot -PathType Container)) {
    throw 'The NuGet global package folder from project.assets.json is unavailable.'
}

$destination = [IO.Path]::GetFullPath($OutputDirectory)
$noticeDirectory = Join-Path $destination 'licenses/third-party'
New-Item -ItemType Directory -Path $noticeDirectory -Force | Out-Null
$entries = [Collections.Generic.List[object]]::new()
$rows = [Collections.Generic.List[string]]::new()
$rows.Add("AstatRadon - $Component third-party software components")
$rows.Add('')
$rows.Add("The following NuGet packages are part of the $Component dependency graph. Preserve the listed licenses and notices when redistributing this package.")
$rows.Add('')

foreach ($library in $assets.libraries.PSObject.Properties) {
    if ($library.Value.type -ne 'package') { continue }
    $parts = $library.Name.Split('/', 2)
    if ($parts.Count -ne 2 -or $parts[0] -notmatch '^[A-Za-z0-9._-]+$' -or $parts[1] -notmatch '^[A-Za-z0-9.+_-]+$') {
        throw "Unexpected NuGet package identity: $($library.Name)"
    }

    $id = $parts[0]
    $version = $parts[1]
    $packageDirectory = Join-Path $packageRoot "$($id.ToLowerInvariant())/$($version.ToLowerInvariant())"
    if (!(Test-Path -LiteralPath $packageDirectory -PathType Container)) {
        throw "Restored NuGet package is missing: $id $version"
    }
    $nuspecFile = Get-ChildItem -LiteralPath $packageDirectory -File -Filter '*.nuspec' | Select-Object -First 1
    if (!$nuspecFile) { throw "NuGet package metadata is missing: $id $version" }
    [xml]$nuspec = Get-Content -LiteralPath $nuspecFile.FullName -Raw
    $metadata = $nuspec.package.metadata
    $licenseNode = $metadata.license
    $licenseKind = if ($licenseNode) { [string]$licenseNode.GetAttribute('type') } else { '' }
    $licenseValue = if ($licenseNode) { [string]$licenseNode.InnerText.Trim() } else { '' }
    $licenseUrl = if ($metadata.licenseUrl) { [string]$metadata.licenseUrl } else { '' }
    $projectUrl = if ($metadata.projectUrl) { [string]$metadata.projectUrl } else { '' }
    $copyright = if ($metadata.copyright) { [string]$metadata.copyright } else { '' }

    $packageDestination = Join-Path $noticeDirectory "$id-$version"
    $copiedFiles = [Collections.Generic.List[string]]::new()
    $licenseFile = if ($licenseKind -eq 'file') { $licenseValue.Replace('/', [IO.Path]::DirectorySeparatorChar) } else { '' }
    $candidateFiles = Get-ChildItem -LiteralPath $packageDirectory -File -Recurse | Where-Object {
        $_.Name -match '(?i)(license|licence|notice|copying|third.?party)' -or
        ($licenseFile -and $_.FullName.Substring($packageDirectory.Length + 1).Replace('\', '/') -eq $licenseFile.Replace('\', '/'))
    }

    foreach ($file in $candidateFiles) {
        $relative = $file.FullName.Substring($packageDirectory.Length + 1)
        $target = Join-Path $packageDestination $relative
        New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $target -Force
        $copiedFiles.Add("licenses/third-party/$id-$version/$($relative.Replace('\', '/'))")
    }

    if ($licenseKind -eq 'file' -and !$copiedFiles.Contains("licenses/third-party/$id-$version/$($licenseFile.Replace('\', '/'))")) {
        throw "License file declared by NuGet package was not included: $id $version ($licenseValue)"
    }

    $entry = [ordered]@{
        id = $id
        version = $version
        licenseType = $licenseKind
        license = $licenseValue
        licenseUrl = $licenseUrl
        projectUrl = $projectUrl
        copyright = $copyright
        includedFiles = @($copiedFiles)
    }
    $entries.Add($entry)
    $label = if ($licenseValue) { "$licenseKind $licenseValue".Trim() } elseif ($licenseUrl) { $licenseUrl } else { 'not specified in NuGet metadata' }
    $rows.Add("$id $version - $label")
    if ($copyright) { $rows.Add("  $copyright") }
    if ($licenseUrl -and $licenseValue -ne $licenseUrl) { $rows.Add("  License: $licenseUrl") }
    if ($projectUrl) { $rows.Add("  Project: $projectUrl") }
    foreach ($includedFile in $copiedFiles) { $rows.Add("  Included: $includedFile") }
    $rows.Add('')
}

if ($entries.Count -eq 0) { throw 'No NuGet dependencies were found for the Desktop package.' }
$rows | Set-Content -LiteralPath (Join-Path $destination 'THIRD-PARTY-NOTICES.txt') -Encoding utf8
$entries | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $destination 'licenses/third-party-notices.json') -Encoding utf8
Write-Output "Collected notices for $($entries.Count) $Component NuGet packages."
