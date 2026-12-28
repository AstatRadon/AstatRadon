$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'PublicLegalGate.psm1') -Force
foreach ($language in @('ru','en')) {
    $label=if ($language -eq 'ru') { 'Версия' } else { 'Version' }
    foreach ($document in @('Terms','Privacy')) {
        $null=Assert-ApprovedPublicLegalHtml -Document $document -Language $language -Html "<p>$label 1.0</p>" -ExpectedVersion '1.0'
        foreach ($html in @("<p>$label 1.0 draft</p>","<p>$label 2.0</p>",
            "<p>$label 1.0</p><p>$label 1.0</p>",
            "<p>$label 1.0</p><p>$label 2.0</p>")) {
            $rejected=$false
            try { $null=Assert-ApprovedPublicLegalHtml -Document $document -Language $language -Html $html -ExpectedVersion '1.0' }
            catch { $rejected=$true }
            if (!$rejected) { throw "Invalid $document ($language) accepted." }
        }
        foreach ($version in @('', '../1.0', '1.0-draft', ('a' * 65))) {
            $rejected=$false
            try { $null=Assert-ApprovedPublicLegalHtml -Document $document -Language $language -Html "<p>$label $version</p>" -ExpectedVersion $version }
            catch { $rejected=$true }
            if (!$rejected) { throw "Invalid legal version accepted." }
        }
    }
}
$temporary = Join-Path ([IO.Path]::GetTempPath()) ('astat-legal-test-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporary | Out-Null
try {
    $documents = @{}
    $versions = @{ Terms = '1.0'; Privacy = '1.0' }
    foreach ($document in @('Terms','Privacy')) {
        foreach ($language in @('ru','en')) {
            $folder = $document.ToLowerInvariant()
            $relative = if ($language -eq 'ru') { "$folder/index.html" } else { "$folder/en/index.html" }
            $path = Join-Path $temporary $relative
            New-Item -ItemType Directory -Path (Split-Path $path) -Force | Out-Null
            Set-Content -LiteralPath $path -Value "$document $language"
            $documents["$document.$language"] = @{ version = '1.0'; sha256 = (Get-FileHash $path).Hash.ToLowerInvariant() }
        }
    }
    $recordPath = Join-Path $temporary 'approval.json'
    @{ schemaVersion = 1; approvedBy = 'Test operator'; approvedAt = '2020-01-01T00:00:00Z'; documents = $documents } |
        ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $recordPath
    Assert-LegalApprovalRecord -RecordPath $recordPath -SourceRoot $temporary -Versions $versions
    Add-Content -LiteralPath (Join-Path $temporary 'privacy/index.html') -Value 'Changed'
    $rejected = $false
    try { Assert-LegalApprovalRecord -RecordPath $recordPath -SourceRoot $temporary -Versions $versions }
    catch { $rejected = $true }
    if (!$rejected) { throw 'Changed legal content accepted.' }
}
finally { Remove-Item -LiteralPath $temporary -Recurse -Force }
Write-Output 'PASS bilingual legal approval checks'
