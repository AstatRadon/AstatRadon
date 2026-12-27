$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$testRoot = Join-Path $env:TEMP ('AstatRadon-ThirdPartyNotices-' + [guid]::NewGuid().ToString('N'))
$packages = Join-Path $testRoot 'nuget'
$output = Join-Path $testRoot 'output'

try {
    $filePackage = Join-Path $packages 'fixture.filelicense/1.2.3'
    $expressionPackage = Join-Path $packages 'fixture.expression/2.0.0'
    $missingFilePackage = Join-Path $packages 'fixture.missinglicense/3.0.0'
    New-Item -ItemType Directory -Path $filePackage,$expressionPackage,$missingFilePackage -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $filePackage 'Fixture.FileLicense.nuspec') -Value '<package><metadata><id>Fixture.FileLicense</id><version>1.2.3</version><license type="file">LICENSE.txt</license><projectUrl>https://example.test/file</projectUrl><copyright>Example copyright</copyright></metadata></package>' -Encoding utf8
    Set-Content -LiteralPath (Join-Path $filePackage 'LICENSE.txt') -Value 'Fixture license text' -Encoding utf8
    Set-Content -LiteralPath (Join-Path $filePackage 'ThirdPartyNotices.txt') -Value 'Fixture attribution notice' -Encoding utf8
    Set-Content -LiteralPath (Join-Path $expressionPackage 'Fixture.Expression.nuspec') -Value '<package><metadata><id>Fixture.Expression</id><version>2.0.0</version><license type="expression">MIT</license><licenseUrl>https://licenses.nuget.org/MIT</licenseUrl></metadata></package>' -Encoding utf8
    Set-Content -LiteralPath (Join-Path $missingFilePackage 'Fixture.MissingLicense.nuspec') -Value '<package><metadata><id>Fixture.MissingLicense</id><version>3.0.0</version><license type="file">LICENSE.txt</license></metadata></package>' -Encoding utf8

    $assets = [ordered]@{
        packageFolders = [ordered]@{ $packages = [ordered]@{} }
        libraries = [ordered]@{
            'Fixture.FileLicense/1.2.3' = [ordered]@{ type = 'package' }
            'Fixture.Expression/2.0.0' = [ordered]@{ type = 'package' }
        }
    }
    $assetsFile = Join-Path $testRoot 'project.assets.json'
    $assets | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $assetsFile -Encoding utf8
    & (Join-Path $repo 'scripts/Collect-ThirdPartyNotices.ps1') -AssetsFile $assetsFile -OutputDirectory $output

    $noticePath = Join-Path $output 'THIRD-PARTY-NOTICES.txt'
    $includedLicense = Join-Path $output 'licenses/third-party/Fixture.FileLicense-1.2.3/LICENSE.txt'
    $includedAttribution = Join-Path $output 'licenses/third-party/Fixture.FileLicense-1.2.3/ThirdPartyNotices.txt'
    if (!(Test-Path $noticePath) -or !(Test-Path $includedLicense) -or !(Test-Path $includedAttribution)) {
        throw 'Package license or attribution notice was not included.'
    }
    $text = Get-Content -LiteralPath $noticePath -Raw
    if ($text -notmatch 'Fixture.FileLicense 1.2.3' -or $text -notmatch 'Fixture.Expression 2.0.0' -or
        $text -notmatch 'MIT' -or $text -notmatch 'Example copyright' -or $text -notmatch 'https://example.test/file') {
        throw 'Third-party notice index omitted package, license, project, or copyright metadata.'
    }
    if ((Get-Content -LiteralPath $includedLicense -Raw) -notmatch 'Fixture license text' -or
        (Get-Content -LiteralPath $includedAttribution -Raw) -notmatch 'Fixture attribution notice') {
        throw 'Included license or third-party attribution text changed.'
    }
    $missingLicenseRejected = $false
    try {
        $missingAssetsFile = Join-Path $testRoot 'missing-license.assets.json'
        $missingAssets = [ordered]@{
            packageFolders = [ordered]@{ $packages = [ordered]@{} }
            libraries = [ordered]@{ 'Fixture.MissingLicense/3.0.0' = [ordered]@{ type = 'package' } }
        }
        $missingAssets | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $missingAssetsFile -Encoding utf8
        & (Join-Path $repo 'scripts/Collect-ThirdPartyNotices.ps1') -AssetsFile $missingAssetsFile -OutputDirectory (Join-Path $testRoot 'missing-output')
    } catch {
        $missingLicenseRejected = $_.Exception.Message -match 'License file declared by NuGet package was not included'
    }
    if (!$missingLicenseRejected) { throw 'NuGet package declaring a missing license file was not rejected.' }
    Write-Output 'PASS NuGet expressions, license files, third-party notices, project URLs, and copyright are carried into the package.'
    Write-Output 'PASS NuGet packages with missing declared license files are rejected.'
}
finally {
    $resolvedTemp = [IO.Path]::GetFullPath($env:TEMP).TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
    $resolvedTarget = [IO.Path]::GetFullPath($testRoot)
    if ($resolvedTarget.StartsWith($resolvedTemp, [StringComparison]::OrdinalIgnoreCase) -and
        (Split-Path -Leaf $resolvedTarget).StartsWith('AstatRadon-ThirdPartyNotices-', [StringComparison]::Ordinal)) {
        Remove-Item -LiteralPath $resolvedTarget -Recurse -Force -ErrorAction SilentlyContinue
    }
}
