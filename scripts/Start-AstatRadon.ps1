param([switch] $TestMail, [switch] $ServerOnly, [switch] $Graphical)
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
        if ($Graphical) {
            Add-Type -AssemblyName System.Windows.Forms
            $dialog=New-Object Windows.Forms.Form
            $dialog.Text="AstatRadon — настройка Gmail"
            $dialog.Width=440; $dialog.Height=240; $dialog.StartPosition="CenterScreen"
            $emailLabel=New-Object Windows.Forms.Label; $emailLabel.Text="Адрес отправителя Gmail"; $emailLabel.SetBounds(16,12,370,22)
            $emailBox=New-Object Windows.Forms.TextBox; $emailBox.SetBounds(16,38,380,26)
            $passLabel=New-Object Windows.Forms.Label; $passLabel.Text="Пароль приложения Google"; $passLabel.SetBounds(16,76,370,22)
            $passBox=New-Object Windows.Forms.TextBox; $passBox.UseSystemPasswordChar=$true; $passBox.SetBounds(16,102,380,26)
            $ok=New-Object Windows.Forms.Button; $ok.Text="Сохранить"; $ok.SetBounds(275,148,120,30); $ok.DialogResult="OK"
            $dialog.Controls.AddRange(@($emailLabel,$emailBox,$passLabel,$passBox,$ok)); $dialog.AcceptButton=$ok
            try {
                if ($dialog.ShowDialog() -ne "OK" -or !$emailBox.Text.Trim() -or !$passBox.Text) {throw "Gmail setup cancelled"}
                $address=$emailBox.Text.Trim(); $password=ConvertTo-SecureString $passBox.Text -AsPlainText -Force
            } finally { $dialog.Dispose() }
        } else {
        $address = (Read-Host 'Gmail sender address').Trim()
        $password = Read-Host 'Google app password' -AsSecureString
        }
        [pscredential]::new($address,$password) | Export-Clixml $credentialPath
    }
    $gmail = Import-Clixml $credentialPath
    $env:Smtp__Host='smtp.gmail.com'
    $env:Smtp__Port='587'
    $env:Smtp__Username=$gmail.UserName
    $env:Smtp__Password=$gmail.GetNetworkCredential().Password.Replace(' ','')
    $env:Smtp__From=$gmail.UserName
}
$dll=Join-Path $root 'artifacts/owner-profile/server/AstatRadon.Server.dll'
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
$expected=(Get-FileHash -LiteralPath $dll).Hash
$releaseRoot=Join-Path $services 'server-releases'
$runDir=Join-Path $releaseRoot $expected
$runDll=Join-Path $runDir 'AstatRadon.Server.dll'
function Test-CurrentBackend {
    try {
        $health=Invoke-RestMethod "$env:PublicOrigin/health" -TimeoutSec 2
        return $health.status -eq 'ready' -and $health.buildHash -eq $expected
    } catch { return $false }
}
$mutex=New-Object Threading.Mutex($false,'Local\AstatRadon-Backend-7043')
$held=$false
try {
    try { $held=$mutex.WaitOne(15000) } catch [Threading.AbandonedMutexException] { $held=$true }
    if (!$held) {throw 'Another backend update is in progress.'}
    if (!(Test-CurrentBackend)) {
        New-Item -ItemType Directory -Force $runDir | Out-Null
        Copy-Item (Join-Path (Split-Path $dll) '*') $runDir -Recurse -Force
        $owners=@(Get-NetTCPConnection -State Listen -LocalPort 7043 -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique)
        $hostPath=(Get-Command dotnet.exe).Source
        foreach ($ownerId in $owners) {
            $process=Get-Process -Id $ownerId -ErrorAction Stop
            $null=$process.Handle
            $info=Get-CimInstance Win32_Process -Filter "ProcessId=$ownerId"
            $owner=Invoke-CimMethod -InputObject $info -MethodName GetOwnerSid
            $sid=[Security.Principal.WindowsIdentity]::GetCurrent().User.Value
            $legacy=Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
            $argsPattern='^\s*"?'+[regex]::Escape($hostPath)+'"?\s+"?([^"]+?\.dll)"?\s*$'
            if ($owners.Count -ne 1 -or $owner.Sid -ne $sid -or $info.ExecutablePath -ne $hostPath -or $info.CommandLine -notmatch $argsPattern) {
                throw 'Port 7043 belongs to an unrecognized process.'
            }
            $activeDll=$Matches[1]
            $stagedPattern='^'+[regex]::Escape($releaseRoot)+'\\[A-F0-9]{64}\\AstatRadon\.Server\.dll$'
            if ($activeDll -notin @($legacy,$dll) -and $activeDll -notmatch $stagedPattern) {
                throw 'Port 7043 belongs to a different application.'
            }
            $process.Kill()
            if (!$process.WaitForExit(5000)) {throw 'Backend did not stop in time.'}
        }
        $server=Start-Process $hostPath -ArgumentList ('"'+$runDll+'"') -WindowStyle Hidden -PassThru
        $ready=$false
        foreach ($attempt in 1..20) {
            if ($server.HasExited) {throw 'Updated backend failed to start.'}
            if (Test-CurrentBackend) {$ready=$true; break}
            Start-Sleep -Milliseconds 250
        }
        if (!$ready) {throw 'Updated backend did not become ready.'}
    }
} finally {
    if ($held) {$mutex.ReleaseMutex()}
    $mutex.Dispose()
}
Remove-Item Env:Smtp__Password,Env:ConnectionStrings__Accounts
if ($ServerOnly) { return }
$desktop=Join-Path $root "artifacts/owner-profile/desktop"
Start-Process (Join-Path $desktop "AstatRadon.Desktop.exe") -WorkingDirectory $desktop



