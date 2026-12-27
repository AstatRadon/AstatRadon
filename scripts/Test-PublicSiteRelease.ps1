param(
    [Uri]$BaseUri = [Uri]'https://astatradon.online/',
    [ValidateRange(1, 120)][int]$TimeoutSeconds = 15
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'PublicLegalGate.psm1') -Force
$failures = [System.Collections.Generic.List[string]]::new()

if ($BaseUri.Scheme -ne 'https') {
    throw 'The public-site preflight requires an HTTPS base URL.'
}

$origin = $BaseUri.GetLeftPart([UriPartial]::Authority).TrimEnd('/')

function Invoke-PublicGet {
    param(
        [Parameter(Mandatory = $true)][Uri]$Uri,
        [Parameter(Mandatory = $true)][ValidateRange(1, 120)][int]$TimeoutSeconds
    )

    $request = @{ Uri = $Uri; TimeoutSec = $TimeoutSeconds; UseBasicParsing = $true }
    if ($PSVersionTable.PSVersion.Major -ge 7) {
        $request.SkipHttpErrorCheck = $true
    }

    try {
        $response = Invoke-WebRequest @request
        $headers = @{}
        foreach ($name in $response.Headers.Keys) { $headers[$name] = $response.Headers[$name] }
        return [pscustomobject]@{ StatusCode = [int]$response.StatusCode; Content = [string]$response.Content; Headers = $headers }
    }
    catch {
        $webResponse = $_.Exception.Response
        if ($null -eq $webResponse) { throw }

        $body = ''
        $stream = $webResponse.GetResponseStream()
        if ($null -ne $stream) {
            $reader = [IO.StreamReader]::new($stream)
            try { $body = $reader.ReadToEnd() }
            finally { $reader.Dispose() }
        }
        $headers = @{}
        foreach ($name in $webResponse.Headers.AllKeys) { $headers[$name] = $webResponse.Headers[$name] }
        return [pscustomobject]@{ StatusCode = [int]$webResponse.StatusCode; Content = $body; Headers = $headers }
    }
}

$legalVersionSource = Get-Content -Raw (Join-Path $PSScriptRoot '..\src\AstatRadon.Core\Models\RegisterRequest.cs')
$legalVersionPattern = 'public const string (Terms|Privacy) = "([^"]+)";'
$legalVersions = @{}
foreach ($match in [regex]::Matches($legalVersionSource, $legalVersionPattern)) {
    $legalVersions[$match.Groups[1].Value] = $match.Groups[2].Value
}
if (-not $legalVersions.ContainsKey('Terms') -or -not $legalVersions.ContainsKey('Privacy')) {
    throw 'Could not read the required Terms and Privacy versions from the registration contract.'
}

$routes = @(
    '/', '/tools/', '/intelligence/', '/forum/', '/academy/', '/profile/',
    '/achievements/', '/workspace/', '/roadmap/', '/releases/', '/status/', '/black-ops/', '/black-ops/en/', '/black-ops/announcement/', '/black-ops/en/announcement/', '/sitemap.xml', '/robots.txt',
    '/support/', '/control/', '/terms/', '/privacy/', '/health', '/api/health', '/api/releases',
    '/download/release.json',
    '/about/', '/about/en/', '/trust/', '/trust/en/', '/mission/', '/mission/en/',
    '/privacy/en/', '/security/', '/security/en/', '/pricing/', '/pricing/en/',
    '/legal/', '/legal/en/', '/transparency/', '/transparency/en/',
    '/downloads/', '/downloads/en/', '/faq/', '/faq/en/', '/status/en/', '/docs/', '/docs/en/'
)

foreach ($route in $routes) {
    try { $response = Invoke-PublicGet -Uri ([Uri]($origin + $route)) -TimeoutSeconds $TimeoutSeconds }
    catch {
        $failures.Add("Public route $route could not be fetched: $($_.Exception.Message)")
        continue
    }
    if ([int]$response.StatusCode -ne 200) {
        $failures.Add("Public route $route returned HTTP $($response.StatusCode).")
        continue
    }
    Write-Output "PASS HTTP 200 $route"

    if ($route -match '^/(about|trust|mission|privacy|security|pricing|legal|transparency|downloads|faq|status|docs)/(en/)?$') {
        $slug = $Matches[1]
        $html = [string]$response.Content
        $canonical = 'https://astatradon.online' + $route
        if (!$html.Contains('rel="canonical" href="' + $canonical + '"')) {
            $failures.Add("Public route $route has an unexpected canonical URL.")
        }
        foreach ($language in @('ru','en')) {
            if ($html -notmatch ('hreflang="' + $language + '"')) {
                $failures.Add("Public route $route lacks $language alternate.")
            }
        }
        if ($html -notmatch '<h1[ >]') { $failures.Add("Public route $route lacks a main heading.") }
    }

    if ($route -eq '/black-ops/') {
        $moduleCount = [regex]::Matches([string]$response.Content, 'class="bo-module"').Count
        if ($moduleCount -ne 25) { $failures.Add("Public BLACK OPS page contains $moduleCount module cards; expected 25.") }
        elseif ($response.Content -notmatch '(?i)ASTAT BLACK OPS') { $failures.Add('Public BLACK OPS page is missing its division title.') }
        else { Write-Output 'PASS BLACK OPS public page title and all 25 module cards' }
    }
    if ($route -in @('/black-ops/', '/black-ops/en/', '/black-ops/announcement/', '/black-ops/en/announcement/')) {
        $html = [string]$response.Content
        $expectedCanonical = 'https://astatradon.online' + $route
        if (!$html.Contains('rel="canonical" href="' + $expectedCanonical + '"')) {
            $failures.Add("Public route $route has an unexpected canonical URL.")
        }
        foreach ($language in @('ru', 'en')) {
            if ($html -notmatch ('hreflang="' + $language + '"')) { $failures.Add("Public route $route lacks $language alternate.") }
        }
        if ($html -notmatch 'property="og:description"' -or $html -notmatch 'application/ld\+json') {
            $failures.Add("Public route $route lacks Open Graph or structured data.")
        }
        if ($route -like '*/announcement/' -and $html -notmatch '"@type":"NewsArticle"') {
            $failures.Add("Public announcement $route lacks NewsArticle structured data.")
        }
        if ($route -eq '/black-ops/en/' -and [regex]::Matches($html, 'class="bo-module"').Count -ne 25) {
            $failures.Add('English BLACK OPS page does not contain 25 module cards.')
        }
    }
    if ($route -eq '/sitemap.xml' -and ([string]$response.Content -notmatch 'https://astatradon\.online/black-ops/')) {
        $failures.Add('Public sitemap does not list the BLACK OPS page.')
    }
    if ($route -eq '/sitemap.xml') {
        foreach ($publicPath in @('/black-ops/', '/black-ops/en/', '/black-ops/announcement/', '/black-ops/en/announcement/')) {
            if (!$response.Content.Contains('https://astatradon.online' + $publicPath + '</loc>')) {
                $failures.Add("Public sitemap lacks $publicPath.")
            }
        }
    }
    if ($route -eq '/robots.txt' -and ([string]$response.Content -notmatch '(?im)^Sitemap:\s*https://astatradon\.online/sitemap\.xml\s*$')) {
        $failures.Add('Public robots.txt does not identify the sitemap URL.')
    }

    if ($route -in @('/terms/', '/privacy/')) {
        $documentName = if ($route -eq '/terms/') { 'Terms' } else { 'Privacy' }
        $legalApproved = $true
        try { $null=Assert-ApprovedPublicLegalHtml -Document $documentName -Html $response.Content -ExpectedVersion ([string]$legalVersions[$documentName]) }
        catch { $legalApproved = $false; $failures.Add("Public legal route $route is not approved: $($_.Exception.Message)") }
        if ($legalApproved) { Write-Output "PASS approved version $route ($($legalVersions[$documentName]))" }
    }

    if ($route -in @('/', '/control/', '/terms/', '/privacy/', '/health', '/api/health')) {
        if ([string]::IsNullOrWhiteSpace([string]$response.Headers['Strict-Transport-Security'])) {
            $failures.Add("Public route $route is missing Strict-Transport-Security.")
        }
        if ([string]::IsNullOrWhiteSpace([string]$response.Headers['Content-Security-Policy'])) {
            $failures.Add("Public route $route is missing Content-Security-Policy.")
        }
        if ([string]$response.Headers['X-Content-Type-Options'] -notmatch '(?i)nosniff') {
            $failures.Add("Public route $route is missing X-Content-Type-Options: nosniff.")
        }
    }

    if ($route -in @('/health', '/api/health')) {
        try {
            $health = $response.Content | ConvertFrom-Json
            if ($health.status -ne 'ready') {
                $failures.Add("Public health endpoint $route returned status '$($health.status)'.")
            } else {
                Write-Output "PASS ready $route"
            }
        }
        catch { $failures.Add("Public health endpoint $route returned invalid JSON: $($_.Exception.Message)") }
    }
}

$catalog = $null
$manifest = $null
try {
    $catalogResponse = Invoke-PublicGet -Uri ([Uri]($origin + '/api/releases')) -TimeoutSeconds $TimeoutSeconds
    if ([int]$catalogResponse.StatusCode -ne 200) { throw "API release catalog returned HTTP $($catalogResponse.StatusCode)." }
    $catalog = $catalogResponse.Content | ConvertFrom-Json
} catch { $failures.Add("Could not validate the API release catalog: $($_.Exception.Message)") }
try {
    $manifestResponse = Invoke-PublicGet -Uri ([Uri]($origin + '/download/release.json')) -TimeoutSeconds $TimeoutSeconds
    if ([int]$manifestResponse.StatusCode -ne 200) { throw "Website release manifest returned HTTP $($manifestResponse.StatusCode)." }
    $manifest = $manifestResponse.Content | ConvertFrom-Json
} catch { $failures.Add("Could not validate the Website release manifest: $($_.Exception.Message)") }

if ($null -ne $catalog -and $null -ne $manifest) {
    try {
        $betaRecords = @($catalog | Where-Object { $_.version -eq '0.5.0' -and $_.channel -eq 'Beta' })
        if ($betaRecords.Count -ne 1) {
            throw "Expected exactly one Beta 0.5.0 API release record; found $($betaRecords.Count)."
        }

        $release = $betaRecords[0]
        $catalogHash = ([string]$release.sha256).ToLowerInvariant()
        $manifestHash = ([string]$manifest.sha256).ToLowerInvariant()
        if ($release.sizeBytes -ne $manifest.size -or $catalogHash -ne $manifestHash) {
            throw 'The public API release catalog and Website download manifest do not match.'
        }
        if ($manifest.version -ne '0.5.0' -or $manifest.channel -ne 'Beta' -or $manifest.name -ne 'AstatRadon-0.5.0-Beta-win-x64.zip') {
            throw 'The public Website manifest has an unexpected version, channel, or package name.'
        }
        $parts=@($manifest.parts)
        if ($parts.Count -lt 1 -or $parts.Count -gt 10000) {
            throw "Invalid Website download chunk count: $($parts.Count)."
        }
        for ($index = 0; $index -lt $parts.Count; $index++) {
            if ([string]$parts[$index] -cne "part-$index.bin") {
                throw "Website download chunk $index has an unexpected name or order."
            }
        }
        Write-Output "PASS API catalog matches Website manifest: $($manifest.size) bytes, SHA-256 $manifestHash."
    } catch { $failures.Add("Release catalog and Website manifest validation failed: $($_.Exception.Message)") }
}

if ($failures.Count -gt 0) {
    $summary = ($failures | ForEach-Object { "- $_" }) -join [Environment]::NewLine
    throw "Read-only preflight found $($failures.Count) issue(s):$([Environment]::NewLine)$summary"
}

Write-Output 'Read-only preflight complete; no account or release data was changed.'
