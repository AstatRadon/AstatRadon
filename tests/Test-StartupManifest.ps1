$ErrorActionPreference = 'Stop'
$scriptPath = Join-Path (Split-Path $PSScriptRoot) 'scripts/Build-StartupManifest.ps1'
$root = Join-Path ([IO.Path]::GetTempPath()) ('AstatRadon-manifest-' + [guid]::NewGuid().ToString('N'))
$missingDesktopRoot = Join-Path ([IO.Path]::GetTempPath()) ('AstatRadon-manifest-missing-' + [guid]::NewGuid().ToString('N'))

try {
    $desktop = Join-Path $root 'artifacts/owner-profile/desktop'
    New-Item -ItemType Directory -Path $desktop -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $root 'artifacts/startup') -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $desktop 'fixture.dll') -Value 'fixture' -NoNewline

    & $scriptPath -Root $root
    $manifest = @(Get-Content -LiteralPath (Join-Path $root 'artifacts/startup/files.tsv'))
    if ($manifest.Count -ne 1 -or -not $manifest[0].StartsWith('desktop' + [char]9, [StringComparison]::Ordinal)) {
        throw "A missing optional server directory should still produce the Desktop manifest. Rows: $($manifest -join ' | ')"
    }

    New-Item -ItemType Directory -Path (Join-Path $missingDesktopRoot 'artifacts/startup') -Force | Out-Null
    $rejectedMissingDesktop = $false
    try { & $scriptPath -Root $missingDesktopRoot }
    catch { $rejectedMissingDesktop = $_.Exception.Message.Contains('Required startup component directory is missing') }
    if (-not $rejectedMissingDesktop) {
        throw 'A missing required Desktop directory must fail with a clear error.'
    }

    Write-Output 'PASS optional Server omission and required Desktop guard'
}
finally {
    if (Test-Path -LiteralPath $root) { Remove-Item -LiteralPath $root -Recurse -Force }
    if (Test-Path -LiteralPath $missingDesktopRoot) { Remove-Item -LiteralPath $missingDesktopRoot -Recurse -Force }
}
