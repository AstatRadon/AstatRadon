param([switch] $TestMail)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$services = Join-Path $root '.tools/services'
$pg = Join-Path $services 'pgsql/bin/pg_ctl.exe'
$data = Join-Path $services 'devdata'
& $pg -D $data status *> $null
if ($LASTEXITCODE -ne 0) {
    & $pg -D $data -l "$services/pg.log" -o "-h 127.0.0.1 -p 55432" -w -t 10 start
    if ($LASTEXITCODE) { throw 'PostgreSQL startup failed' }
}
$database = Import-Clixml "$services/local-pg.xml"
$env:ConnectionStrings__Accounts = 'Host=127.0.0.1;Port=55432;Database=postgres;Username=astat_dev;Password=' + $database.GetNetworkCredential().Password
if (!$TestMail) { $env:ConnectionStrings__Accounts = $env:ConnectionStrings__Accounts.Replace("Database=postgres;", "Database=astatradon_accounts;") }
$port = if ($TestMail) { 17043 } else { 7043 }
$env:ASPNETCORE_URLS = "https://localhost:$port"
$env:PublicOrigin = $env:ASPNETCORE_URLS
if ($TestMail) {
    $env:ASPNETCORE_ENVIRONMENT='Development'
    $env:Smtp__Host='127.0.0.1'
    $env:Smtp__Port='11025'
    $env:Smtp__From='AstatRadon <test@localhost.test>'
    Remove-Item Env:Smtp__Username,Env:Smtp__Password -ErrorAction SilentlyContinue
} else {
    $env:ASPNETCORE_ENVIRONMENT='Production'
    $credentialPath = Join-Path $services 'gmail-credential.xml'
    if (!(Test-Path $credentialPath)) {
        $address = (Read-Host 'Gmail sender address').Trim()
        $password = Read-Host 'Google app password' -AsSecureString
        [pscredential]::new($address,$password) | Export-Clixml $credentialPath
    }
    $gmail = Import-Clixml $credentialPath
    $env:Smtp__Host='smtp.gmail.com'
    $env:Smtp__Port='587'
    $env:Smtp__Username=$gmail.UserName
    $env:Smtp__Password=$gmail.GetNetworkCredential().Password.Replace(' ','')
    $env:Smtp__From=$gmail.UserName
}
$dll=Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
& dotnet $dll --migrate
if ($LASTEXITCODE) { throw 'Database migration failed' }
if ($TestMail) {
    & dotnet $dll
    exit $LASTEXITCODE
}
& dotnet dev-certs https --check --trust
if ($LASTEXITCODE) {
    & dotnet dev-certs https --trust
    if ($LASTEXITCODE) { throw 'Windows HTTPS trust is required for the desktop client' }
}
try { $ready = (Invoke-RestMethod "$env:PublicOrigin/health" -TimeoutSec 2).status -eq 'ready' } catch { $ready=$false }
if (!$ready) {
    $server = Start-Process dotnet -ArgumentList ('"' + $dll + '"') -WindowStyle Hidden -PassThru
    foreach ($attempt in 1..20) {
        Start-Sleep -Milliseconds 300
        if ($server.HasExited) { throw 'Server startup failed. Check port 7043.' }
        try { $ready = (Invoke-RestMethod "$env:PublicOrigin/health" -TimeoutSec 1).status -eq 'ready' } catch { }
        if ($ready) {break}
    }
    if (!$ready) { throw 'Server did not become ready' }
}
Remove-Item Env:Smtp__Password,Env:ConnectionStrings__Accounts
$desktop=[Environment]::GetFolderPath('DesktopDirectory')
Start-Process (Join-Path $desktop 'AstatRadon/AstatRadon.Desktop.exe') -WorkingDirectory (Join-Path $desktop 'AstatRadon')

