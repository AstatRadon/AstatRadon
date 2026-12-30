$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) ('blackops-test-' + [guid]::NewGuid().ToString('N'))
$source = Join-Path $root 'candidate'
$verifier = Join-Path $PSScriptRoot 'Test-BlackOpsSiteCandidate.ps1'
New-Item -ItemType Directory -Path $source -Force | Out-Null
try {
    $paths = @('black-ops/index.html','black-ops/en/index.html','black-ops/announcement/index.html',
        'black-ops/en/announcement/index.html','black-ops/black-ops.css','black-ops/contacts.js')
    $entries = foreach ($path in $paths) {
        $file = Join-Path $source $path
        New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
        [IO.File]::WriteAllText($file, $path)
        @{ path=$path; bytes=(Get-Item $file).Length; sha256=(Get-FileHash $file -Algorithm SHA256).Hash }
    }
    $manifestPath = Join-Path $source 'manifest.json'
    $manifest = @{ schema='astatradon.blackops.site-candidate.v1'; files=@($entries) }
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    & $verifier -CandidateDirectory $source
    function Assert-Rejected([string]$caseName) {
        $rejected = $false
        try { & $verifier -CandidateDirectory $source | Out-Null } catch { $rejected = $true }
        if (!$rejected) { throw "Accepted invalid candidate: $caseName" }
        Write-Output "PASS $caseName"
    }
    $validJson = Get-Content -LiteralPath $manifestPath -Raw
    $invalidRoot = $validJson | ConvertFrom-Json
    $invalidRoot | Add-Member -NotePropertyName 'unexpected' -NotePropertyValue $true
    $invalidRoot | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    Assert-Rejected 'unexpected root metadata'
    $invalidEntry = $validJson | ConvertFrom-Json
    $invalidEntry.files[0] | Add-Member -NotePropertyName 'unexpected' -NotePropertyValue $true
    $invalidEntry | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    Assert-Rejected 'unexpected file metadata'
    Set-Content -LiteralPath $manifestPath -Value $validJson

    $duplicateJson = $validJson.Replace('"schema":', '"SCHEMA": "ignored", "schema":')
    if ($duplicateJson -eq $validJson) { throw 'Duplicate-property fixture was not created.' }
    Set-Content -LiteralPath $manifestPath -Value $duplicateJson
    Assert-Rejected 'case-insensitive duplicate JSON property'
    Set-Content -LiteralPath $manifestPath -Value $validJson
    $manifest.files[0].path = '../outside'
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    Assert-Rejected 'path traversal'
    $manifest.files[0].path = $paths[0]
    $manifest.files[1].path = $paths[0]
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    Assert-Rejected 'duplicate path'
    $manifest.files[1].path = $paths[1]
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath
    $extra = Join-Path $source 'extra.txt'
    [IO.File]::WriteAllText($extra, 'extra')
    Assert-Rejected 'extra file'
    Remove-Item -LiteralPath $extra
    [IO.File]::WriteAllText((Join-Path $source $paths[0]), 'changed')
    Assert-Rejected 'modified file'
}
finally {
    if (Test-Path -LiteralPath $root) { Remove-Item -LiteralPath $root -Recurse -Force }
}
