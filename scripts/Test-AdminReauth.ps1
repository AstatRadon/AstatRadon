param(
    [int]$Port = 17048,
    [int]$PgPort = 55436,
    [string]$ServicesPath = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$services = if ([string]::IsNullOrWhiteSpace($ServicesPath)) { Join-Path $root '.tools/services' } else { [IO.Path]::GetFullPath($ServicesPath) }
$credential = Import-Clixml (Join-Path $services 'local-pg.xml')
$password = $credential.GetNetworkCredential().Password
$psql = Join-Path $services 'pgsql/bin/psql.exe'
$serverDll = Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
$connection = "Host=127.0.0.1;Port=$PgPort;Database=postgres;Username=astat_dev;Password=$password"
$previous = @{}
foreach ($name in @('ConnectionStrings__Accounts', 'ASPNETCORE_URLS', 'PublicOrigin', 'ASPNETCORE_ENVIRONMENT', 'OwnerBootstrap__AccountId', 'PGPASSWORD')) {
    $previous[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}
$fixtureId = [guid]::NewGuid().ToString()
$suffix = [guid]::NewGuid().ToString('N').Substring(0, 10)
$username = 'reauth_' + $suffix
$email = $username + '@example.test'
$fixturePassword = 'TestPassword-' + $suffix + '!'
$api = $null
$apiLog = Join-Path $env:TEMP 'astatradon-admin-reauth-test.log'
$apiError = Join-Path $env:TEMP 'astatradon-admin-reauth-test-error.log'

function Invoke-Sql([string]$Sql) {
    & $psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Isolated PostgreSQL fixture operation failed.' }
}

function Read-Sql([string]$Sql) {
    $value = & $psql -X -w -A -t -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql
    if ($LASTEXITCODE -ne 0) { throw 'Isolated PostgreSQL fixture verification failed.' }
    return ([string]($value | Select-Object -First 1)).Trim()
}

function Assert-Status($Response, [int]$Expected, [string]$Label) {
    if ([int]$Response.StatusCode -ne $Expected) { throw "$Label returned HTTP $($Response.StatusCode); expected $Expected." }
    Write-Output "PASS $Label ($Expected)"
}

try {
    if (!(Test-Path $serverDll)) { throw 'Build the Release solution before running this focused integration check.' }
    if (!(Test-Path $psql)) { throw 'The local PostgreSQL client was not found.' }
    $pg = Join-Path $services 'pgsql/bin/pg_ctl.exe'
    & $pg -D (Join-Path $services 'devdata') status *> $null
    if ($LASTEXITCODE -ne 0) { throw 'The isolated local PostgreSQL test service is not running.' }

    $env:PGPASSWORD = $password
    $env:ConnectionStrings__Accounts = $connection
    $env:ASPNETCORE_URLS = "https://localhost:$Port"
    $env:PublicOrigin = $env:ASPNETCORE_URLS
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    Remove-Item Env:OwnerBootstrap__AccountId -ErrorAction SilentlyContinue

    $dotnetDirectory = Split-Path (Get-Command dotnet.exe).Source
    $aspRuntime = (Get-ChildItem (Join-Path $dotnetDirectory 'shared/Microsoft.AspNetCore.App') -Directory | Sort-Object Name -Descending | Select-Object -First 1).FullName
    [void][Reflection.Assembly]::LoadFrom((Join-Path $aspRuntime 'Microsoft.Extensions.Identity.Core.dll'))
    $hasher = [Microsoft.AspNetCore.Identity.PasswordHasher[string]]::new()
    $passwordHash = $hasher.HashPassword($email, $fixturePassword)
    $bytes = New-Object byte[] 32
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    $rng.Dispose()
    $token = [Convert]::ToBase64String($bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_')
    $refreshBytes = New-Object byte[] 32
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($refreshBytes)
    $rng.Dispose()
    $refresh = [Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+', '-').Replace('/', '_')
    $sha = [Security.Cryptography.SHA256]::Create()
    $tokenHash = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($token))).Replace('-', ''))
    $refreshHash = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh))).Replace('-', ''))
    $sha.Dispose()

    & dotnet $serverDll --migrate
    if ($LASTEXITCODE -ne 0) { throw 'Isolated test database migration failed.' }
    Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','$passwordHash',true); INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$tokenHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day');"

    $api = Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"' + $serverDll + '"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $base = "https://localhost:$Port/"
    $ready = $false
    for ($i = 0; $i -lt 30; $i++) {
        try { $health = Invoke-RestMethod ($base + 'health') -SkipCertificateCheck -TimeoutSec 2; if ($health.status -eq 'ready') { $ready = $true; break } } catch {}
        Start-Sleep -Milliseconds 300
    }
    if (!$ready) { throw 'The local API did not become ready on its loopback test port.' }

    $headers = @{ Authorization = 'Bearer ' + $token }
    foreach ($role in @('Guest', 'Analyst', 'Member', 'Moderator', 'Owner')) {
        Invoke-Sql "UPDATE astatradon.accounts SET role='$role' WHERE id='$fixtureId'"
        foreach ($route in @('reset', 'delete')) {
            $body = @{ userName = 'missing_reauth_target'; reason = 'focused authorization test'; password = $fixturePassword }
            if ($route -eq 'delete') { $body.confirmation = 'missing_reauth_target' }
            $response = Invoke-WebRequest ($base + 'account/admin/' + $route) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body ($body | ConvertTo-Json -Compress) -SkipHttpErrorCheck
            Assert-Status $response 403 "$role denied for $route"
        }
    }

    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    foreach ($route in @('reset', 'delete')) {
        $body = @{ userName = 'missing_reauth_target'; reason = 'focused reauthentication test'; password = 'incorrect password' }
        if ($route -eq 'delete') { $body.confirmation = 'missing_reauth_target' }
        $response = Invoke-WebRequest ($base + 'account/admin/' + $route) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body ($body | ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $response 401 "Admin rejected for $route with an incorrect password"

        $body.password = $fixturePassword
        $response = Invoke-WebRequest ($base + 'account/admin/' + $route) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body ($body | ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $response 404 "Admin password verified before missing-target $route"
    }
}
finally {
    if ($api -and !$api.HasExited) { Stop-Process -Id $api.Id -Force; Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue }
    $env:PGPASSWORD = $password
    Invoke-Sql "DELETE FROM astatradon.sessions WHERE account='$fixtureId'; DELETE FROM astatradon.accounts WHERE id='$fixtureId';"
    if ((Read-Sql "SELECT count(*) FROM astatradon.accounts WHERE id='$fixtureId'") -ne '0') { throw 'Test account cleanup did not remove the generated fixture.' }
    foreach ($name in $previous.Keys) {
        if ($null -eq $previous[$name]) { Remove-Item ("Env:" + $name) -ErrorAction SilentlyContinue }
        else { [Environment]::SetEnvironmentVariable($name, $previous[$name], 'Process') }
    }
}
