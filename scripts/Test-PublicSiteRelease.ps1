param(
    [Uri]$BaseUri = [Uri]'https://astatradon.online/',
    [ValidateRange(1, 120)][int]$TimeoutSeconds = 15
)

$ErrorActionPreference = 'Stop'

if ($BaseUri.Scheme -ne 'https') {
    throw 'The public-site preflight requires an HTTPS base URL.'
}

$origin = $BaseUri.GetLeftPart([UriPartial]::Authority).TrimEnd('/')
$routes = @(
    '/', '/tools/', '/intelligence/', '/forum/', '/academy/', '/profile/',
    '/achievements/', '/workspace/', '/roadmap/', '/releases/', '/status/',
    '/support/', '/control/', '/terms/', '/privacy/', '/health', '/api/health', '/api/releases',
    '/download/release.json'
)

foreach ($route in $routes) {
    $response = Invoke-WebRequest -Uri ($origin + $route) -TimeoutSec $TimeoutSeconds -SkipHttpErrorCheck
    if ([int]$response.StatusCode -ne 200) {
        throw "Public route $route returned HTTP $($response.StatusCode)."
    }
    Write-Output "PASS HTTP 200 $route"

    if ($route -in @('/', '/control/', '/terms/', '/privacy/', '/health', '/api/health')) {
        if ([string]::IsNullOrWhiteSpace([string]$response.Headers['Strict-Transport-Security'])) {
            throw "Public route $route is missing Strict-Transport-Security."
        }
        if ([string]::IsNullOrWhiteSpace([string]$response.Headers['Content-Security-Policy'])) {
            throw "Public route $route is missing Content-Security-Policy."
        }
        if ([string]$response.Headers['X-Content-Type-Options'] -notmatch '(?i)nosniff') {
            throw "Public route $route is missing X-Content-Type-Options: nosniff."
        }
    }

    if ($route -in @('/health', '/api/health')) {
        $health = $response.Content | ConvertFrom-Json
        if ($health.status -ne 'ready') {
            throw "Public health endpoint $route returned status '$($health.status)'."
        }
        Write-Output "PASS ready $route"
    }
}

$catalogResponse = Invoke-WebRequest -Uri ($origin + '/api/releases') -TimeoutSec $TimeoutSeconds -SkipHttpErrorCheck
$manifestResponse = Invoke-WebRequest -Uri ($origin + '/download/release.json') -TimeoutSec $TimeoutSeconds -SkipHttpErrorCheck
$catalog = $catalogResponse.Content | ConvertFrom-Json -AsHashtable
$manifest = $manifestResponse.Content | ConvertFrom-Json -AsHashtable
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
if (@($manifest.parts).Count -ne 12) {
    throw "Expected 12 bounded Website download chunks; found $(@($manifest.parts).Count)."
}
for ($index = 0; $index -lt 12; $index++) {
    if ([string]$manifest.parts[$index] -ne "part-$index.bin") {
        throw "Website download chunk $index has an unexpected name or order."
    }
}

Write-Output "PASS API catalog matches Website manifest: $($manifest.size) bytes, SHA-256 $manifestHash."
Write-Output 'Read-only preflight complete; no account or release data was changed.'
