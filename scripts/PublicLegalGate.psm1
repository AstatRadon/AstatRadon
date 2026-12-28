function Assert-ApprovedPublicLegalHtml {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)][ValidateSet('Terms', 'Privacy')][string]$Document,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Html,
        [Parameter(Mandatory = $true)][string]$ExpectedVersion,
        [ValidateSet('ru','en')][string]$Language = 'ru'
    )

    if ([string]::IsNullOrWhiteSpace($Html) -or [string]::IsNullOrWhiteSpace($ExpectedVersion) -or
        $ExpectedVersion -cnotmatch '^[A-Za-z0-9][A-Za-z0-9.-]{0,63}$' -or
        $ExpectedVersion -match '(?i)draft' -or
        $Html -match '(?i)черновик|не\s+утвержд[её]н|не\s+действует|draft') {
        throw "$Document page or registration version is still marked as unapproved."
    }

    $versionLabel = if ($Language -eq 'en') { 'Version' } else { 'Версия' }
    $versionPattern = '(?i)\b' + $versionLabel + '\s+([A-Za-z0-9][A-Za-z0-9.-]{0,63})(?=\s|<)'
    $versionMatches = [regex]::Matches($Html, $versionPattern)
    if ($versionMatches.Count -ne 1 -or $versionMatches[0].Groups[1].Value -cne $ExpectedVersion) {
        throw "$Document page does not display its exact registration version."
    }

    return $true
}

function Assert-LegalApprovalRecord {
    param(
        [Parameter(Mandatory)][string]$RecordPath,
        [Parameter(Mandatory)][string]$SourceRoot,
        [Parameter(Mandatory)][hashtable]$Versions
    )
    if (!(Test-Path -LiteralPath $RecordPath -PathType Leaf)) { throw 'Legal approval record is missing.' }
    $record = Get-Content -LiteralPath $RecordPath -Raw | ConvertFrom-Json -AsHashtable -DateKind String
    if ($record.schemaVersion -ne 1 -or [string]::IsNullOrWhiteSpace($record.approvedBy) -or
        $record.approvedBy.Length -gt 200 -or !$record.approvedAt -or !$record.documents) {
        throw 'Invalid legal approval record.'
    }
    $approvedAt = [DateTimeOffset]::Parse($record.approvedAt, [Globalization.CultureInfo]::InvariantCulture)
    if ($approvedAt.Offset -ne [TimeSpan]::Zero -or $approvedAt -gt [DateTimeOffset]::UtcNow) { throw 'Invalid approval timestamp.' }
    foreach ($document in @('Terms','Privacy')) {
        foreach ($language in @('ru','en')) {
            $key = "$document.$language"
            $entry = $record.documents[$key]
            $folder = $document.ToLowerInvariant()
            $relative = if ($language -eq 'ru') { "$folder/index.html" } else { "$folder/en/index.html" }
            if (!$entry -or $entry.version -cne $Versions[$document] -or $entry.sha256 -cnotmatch '^[a-f0-9]{64}$') {
                throw "Invalid approval for $key."
            }
            $actual = (Get-FileHash -LiteralPath (Join-Path $SourceRoot $relative) -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($actual -cne $entry.sha256) { throw "Approved content changed for $key." }
        }
    }
}

Export-ModuleMember -Function Assert-ApprovedPublicLegalHtml, Assert-LegalApprovalRecord
