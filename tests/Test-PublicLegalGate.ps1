$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot '..\scripts\PublicLegalGate.psm1') -Force

foreach ($document in @('Terms', 'Privacy')) {
    $approved = "<p>Версия 2027-01-15-$($document.ToLowerInvariant())-v1</p>"
    if (!(Assert-ApprovedPublicLegalHtml -Document $document -Html $approved -ExpectedVersion "2027-01-15-$($document.ToLowerInvariant())-v1")) {
        throw "$document approved fixture was not accepted."
    }

    foreach ($case in @(
        @{ Html = "<p>Версия 2027-01-15-$($document.ToLowerInvariant())-v1</p><strong>ЧЕРНОВИК — НЕ УТВЕРЖДЁН И НЕ ДЕЙСТВУЕТ</strong>"; Version = "2027-01-15-$($document.ToLowerInvariant())-v1" },
        @{ Html = "<p>Версия 2027-01-15-$($document.ToLowerInvariant())-v2</p>"; Version = "2027-01-15-$($document.ToLowerInvariant())-v1" },
        @{ Html = "<p>Версия 2027-01-15-$($document.ToLowerInvariant())-v1</p>"; Version = "2027-01-15-draft-1" }
    )) {
        $rejected = $false
        try { $null=Assert-ApprovedPublicLegalHtml -Document $document -Html $case.Html -ExpectedVersion $case.Version }
        catch { $rejected = $true }
        if (!$rejected) { throw "$document release guard accepted an unapproved or mismatched fixture." }
    }
}

Write-Output 'PASS public legal gate accepts approved matching pages and rejects drafts and version mismatches.'
