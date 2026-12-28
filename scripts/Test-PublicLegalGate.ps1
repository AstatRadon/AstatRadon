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
Write-Output 'PASS bilingual legal approval checks'
