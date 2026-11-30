$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$services = Join-Path $root '.tools/services'
$credential = Import-Clixml (Join-Path $services 'local-pg.xml')
$password = $credential.GetNetworkCredential().Password
$env:PGPASSWORD = $password
$env:ConnectionStrings__Accounts = "Host=127.0.0.1;Port=55432;Database=postgres;Username=astat_dev;Password=$password"
$env:ASPNETCORE_URLS = 'https://localhost:17043'
$env:PublicOrigin = $env:ASPNETCORE_URLS
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Smtp__Host = '127.0.0.1'
$env:Smtp__Port = '11025'
$env:Smtp__From = 'AstatRadon <test@localhost.test>'
$env:Smtp__Username = ''
$env:Smtp__Password = ''
$env:RateLimit__RequestsPerMinute = '120'
$mailpit = $null
$api = $null
try {
    $mailpit = Start-Process -FilePath (Join-Path $services 'mailpit/mailpit.exe') -ArgumentList @('--smtp', '127.0.0.1:11025', '--listen', '127.0.0.1:18025') -WindowStyle Hidden -PassThru
    $serverDll = Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
    $api = Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"' + $serverDll + '"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $env:TEMP 'astatradon-auth-test.log') -RedirectStandardError (Join-Path $env:TEMP 'astatradon-auth-test-error.log')
    Start-Sleep -Seconds 2
    & (Join-Path $PSScriptRoot 'Test-EmailLogin.ps1') -Certificate (Join-Path $services 'testcert.pem')
    if ($LASTEXITCODE -and $LASTEXITCODE -ne 0) { throw 'Email login integration failed.' }
}
finally {
    if ($api -and !$api.HasExited) { Stop-Process -Id $api.Id -Force -ErrorAction SilentlyContinue }
    if ($mailpit -and !$mailpit.HasExited) { Stop-Process -Id $mailpit.Id -Force -ErrorAction SilentlyContinue }
    $psql = Join-Path $services 'pgsql/bin/psql.exe'
    & $psql -X -w -h 127.0.0.1 -p 55432 -U astat_dev -d postgres -c "DELETE FROM astatradon.accounts WHERE email LIKE 'qa_%@example.test';" | Out-Null
    Remove-Item Env:ConnectionStrings__Accounts, Env:PGPASSWORD, Env:Smtp__Password -ErrorAction SilentlyContinue
}
