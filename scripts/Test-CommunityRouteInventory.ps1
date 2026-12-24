$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$apiSource = Get-Content (Join-Path $root 'src/AstatRadon.Server/CommunityEndpoints.cs') -Raw
$integrationSource = Get-Content (Join-Path $PSScriptRoot 'Test-CommunityApi.ps1') -Raw

$probes = [System.Collections.Generic.List[object]]::new()
foreach ($match in [regex]::Matches($integrationSource, "\@\{method='(Get|Post|Put|Patch|Delete)';route='([^']+)'")) {
    $path = $match.Groups[2].Value -replace '\$fixtureId', '00000000-0000-0000-0000-000000000001' -replace '\$forumTopicFixtureId', '1'
    $path = ($path -split '\?', 2)[0].Trim('/')
    $probes.Add([pscustomobject]@{ Method = $match.Groups[1].Value; Path = "/$path" })
}
foreach ($match in [regex]::Matches($integrationSource, '\@\{method=''((?:Get|Post|Put|Patch|Delete))'';route="([^"]+)"')) {
    $path = $match.Groups[2].Value -replace '\$fixtureId', '00000000-0000-0000-0000-000000000001' -replace '\$forumTopicFixtureId', '1'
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
if ($declarations.Count -ne 86) { throw "Community endpoint inventory contains $($declarations.Count) routes; review route classification." }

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
    [void]$probes.Remove($matches[0])
}

$programSource = Get-Content (Join-Path $root 'src/AstatRadon.Server/Program.cs') -Raw
$programDeclarations = [System.Collections.Generic.List[object]]::new()
foreach ($match in [regex]::Matches($programSource, 'app\.Map(Get|Post|Put|Patch|Delete)\("([^"]+)"')) {
    $programDeclarations.Add([pscustomobject]@{ Method = $match.Groups[1].Value; Template = $match.Groups[2].Value })
}
foreach ($match in [regex]::Matches($programSource, 'app\.MapMethods\("([^"]+)"\s*,\s*\[([^\]]+)\]')) {
    foreach ($method in [regex]::Matches($match.Groups[2].Value, '"(GET|POST|PUT|PATCH|DELETE)"')) {
        $verb = $method.Groups[1].Value
        $programDeclarations.Add([pscustomobject]@{ Method = $verb.Substring(0, 1) + $verb.Substring(1).ToLowerInvariant(); Template = $match.Groups[1].Value })
    }
}
if ($programDeclarations.Count -ne 143) { throw "Program endpoint inventory contains $($programDeclarations.Count) method/path routes; review route classification." }

foreach ($declaration in $programDeclarations) {
    $hasOptionalRoom = $declaration.Template -match '/\{[^}]+\?\}$'
    $routeTemplate = $declaration.Template -replace '/\{[^}]+\?\}$', ''
    $parts = foreach ($part in $routeTemplate.Trim('/').Split('/')) {
        if ($part -match '^\{[^}:]+:long\}$') { '\d+' }
        elseif ($part -match '^\{[^}:]+:guid\}$') { '[0-9a-fA-F-]{36}' }
        elseif ($part -match '^\{[^}]+\}$') { '[^/]+' }
        else { [regex]::Escape($part) }
    }
    $pattern = '^/' + ($parts -join '/') + $(if($hasOptionalRoom){'(?:/[^/]+)?'}else{''}) + '$'
    $matches = @($probes | Where-Object { $_.Method -ieq $declaration.Method -and $_.Path -match $pattern })
    if ($matches.Count -ne 1) {
        throw "Program route $($declaration.Method) $($declaration.Template) has $($matches.Count) explicit classification probes; expected exactly one."
    }
    [void]$probes.Remove($matches[0])
}

if ($probes.Count -gt 0) {
    $unmatched = $probes | ForEach-Object { "$($_.Method) $($_.Path)" }
    throw "Route probes do not map to a Program or Community endpoint: $($unmatched -join ', ')."
}

Write-Output "PASS all $($declarations.Count) Community and $($programDeclarations.Count) Program method/path routes map one-to-one to explicit authorization probes."
