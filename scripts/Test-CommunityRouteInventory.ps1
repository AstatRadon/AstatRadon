$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$apiSource = Get-Content (Join-Path $root 'src/AstatRadon.Server/CommunityEndpoints.cs') -Raw
$integrationSource = Get-Content (Join-Path $PSScriptRoot 'Test-CommunityApi.ps1') -Raw

$probes = [System.Collections.Generic.List[object]]::new()
foreach ($match in [regex]::Matches($integrationSource, "\@\{method='(Get|Post|Put|Patch|Delete)';route='([^']+)'")) {
    $path = $match.Groups[2].Value -replace '\$fixtureId', '00000000-0000-0000-0000-000000000001'
    $path = ($path -split '\?', 2)[0].Trim('/')
    $probes.Add([pscustomobject]@{ Method = $match.Groups[1].Value; Path = "/$path" })
}
foreach ($match in [regex]::Matches($integrationSource, '\@\{method=''((?:Get|Post|Put|Patch|Delete))'';route="([^"]+)"')) {
    $path = $match.Groups[2].Value -replace '\$fixtureId', '00000000-0000-0000-0000-000000000001'
    $path = ($path -split '\?', 2)[0].Trim('/')
    $probes.Add([pscustomobject]@{ Method = $match.Groups[1].Value; Path = "/$path" })
}

$adminReads = [regex]::Match($integrationSource, '\$adminReadRoutes=@\((.*?)\n\s*\)\s*foreach\(\$route in \$adminReadRoutes\)', [Text.RegularExpressions.RegexOptions]::Singleline)
if (-not $adminReads.Success) { throw 'Could not locate the explicit administrative read-route probes.' }
foreach ($match in [regex]::Matches($adminReads.Groups[1].Value, '["'']([^"'']+)["'']')) {
    $path = $match.Groups[1].Value
    $path = $path -replace '\$fixtureId', '00000000-0000-0000-0000-000000000001'
    $path = ($path -split '\?', 2)[0].Trim('/')
    $probes.Add([pscustomobject]@{ Method = 'Get'; Path = "/$path" })
}

$communityProbes = [System.Collections.Generic.List[object]]::new()
foreach ($probe in $probes) {
    if ($probe.Path -match '^/(community|forum|support|dispatch|rank|academy|achievements|releases|roadmap|profiles)(/|$)' -or
        $probe.Path -eq '/status/incidents' -or
        $probe.Path -match '^/account/(progression|notifications)(/|$)' -or
        ($probe.Path -eq '/account/profile' -and $probe.Method -eq 'Put') -or
        $probe.Path -match '^/account/admin/(community|academy|forum|support|releases|roadmap|status|news|achievements)(/|$)') {
        $communityProbes.Add($probe)
    }
}

$declarations = [regex]::Matches($apiSource, 'app\.Map(Get|Post|Put|Patch|Delete)\("([^"]+)"')
if ($declarations.Count -ne 81) { throw "Community endpoint inventory contains $($declarations.Count) routes; review route classification." }

foreach ($declaration in $declarations) {
    $parts = foreach ($part in $declaration.Groups[2].Value.Trim('/').Split('/')) {
        if ($part -match '^\{[^}:]+:long\}$') { '\d+' }
        elseif ($part -match '^\{[^}:]+:guid\}$') { '[0-9a-fA-F-]{36}' }
        elseif ($part -match '^\{[^}]+\}$') { '[^/]+' }
        else { [regex]::Escape($part) }
    }
    $pattern = '^/' + ($parts -join '/') + '$'
    $matches = @($communityProbes | Where-Object { $_.Method -ieq $declaration.Groups[1].Value -and $_.Path -match $pattern })
    if ($matches.Count -ne 1) {
        throw "Community route $($declaration.Groups[1].Value) $($declaration.Groups[2].Value) has $($matches.Count) explicit classification probes; expected exactly one."
    }
    [void]$communityProbes.Remove($matches[0])
}

if ($communityProbes.Count -gt 0) {
    $unmatched = $communityProbes | ForEach-Object { "$($_.Method) $($_.Path)" }
    throw "Route probes do not map to a Community endpoint: $($unmatched -join ', ')."
}

Write-Output "PASS all $($declarations.Count) Community endpoint declarations map one-to-one to explicit authorization probes."
