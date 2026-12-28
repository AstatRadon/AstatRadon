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

Export-ModuleMember -Function Assert-ApprovedPublicLegalHtml
