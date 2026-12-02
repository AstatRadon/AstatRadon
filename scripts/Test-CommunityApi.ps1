param([int]$Port=17043,[int]$PgPort=55432,[string]$ServicesPath='',[string]$ServerDllPath='')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$services=if([string]::IsNullOrWhiteSpace($ServicesPath)){Join-Path $root '.tools/services'}else{[IO.Path]::GetFullPath($ServicesPath)}
$credential=Import-Clixml (Join-Path $services 'local-pg.xml')
$password=$credential.GetNetworkCredential().Password
$env:PGPASSWORD=$password
$psql=Join-Path $services 'pgsql/bin/psql.exe'
$serverDll=if([string]::IsNullOrWhiteSpace($ServerDllPath)){Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'}else{[IO.Path]::GetFullPath($ServerDllPath)}
$connection="Host=127.0.0.1;Port=$PgPort;Database=postgres;Username=astat_dev;Password=$password"
$env:ConnectionStrings__Accounts=$connection
$env:ASPNETCORE_URLS="https://localhost:$Port"
$env:PublicOrigin=$env:ASPNETCORE_URLS
$env:ASPNETCORE_ENVIRONMENT='Development'
$env:Smtp__Host='127.0.0.1';$env:Smtp__Port='11025';$env:Smtp__From='AstatRadon <test@localhost.test>'
$env:Smtp__Username='';$env:Smtp__Password=''
$env:RateLimit__RequestsPerMinute='1200'
$env:AuthenticationRateLimit__RequestsPerMinute='60'
$env:Security__TotpEncryptionKey=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$api=$null;$fixtureId=[guid]::NewGuid().ToString();$otherFixtureId=[guid]::NewGuid().ToString()
$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$username='nexustest_'+$suffix;$email=$username+'@example.test';$otherUsername='nexusother_'+$suffix;$otherEmail=$otherUsername+'@example.test'
$dotnetDirectory=Split-Path (Get-Command dotnet.exe).Source
$aspRuntime=(Get-ChildItem (Join-Path $dotnetDirectory 'shared/Microsoft.AspNetCore.App') -Directory|Sort-Object Name -Descending|Select-Object -First 1).FullName
[void][Reflection.Assembly]::LoadFrom((Join-Path $aspRuntime 'Microsoft.Extensions.Identity.Core.dll'))
$fixturePassword='TestPassword-'+$suffix+'!'
$fixtureHasher=[Microsoft.AspNetCore.Identity.PasswordHasher[string]]::new()
$fixturePasswordHash=$fixtureHasher.HashPassword($email,$fixturePassword)
$rng=[Security.Cryptography.RandomNumberGenerator]::Create()
$accessBytes=New-Object byte[] 32;$refreshBytes=New-Object byte[] 32;$otherAccessBytes=New-Object byte[] 32;$otherRefreshBytes=New-Object byte[] 32
$rng.GetBytes($accessBytes);$rng.GetBytes($refreshBytes);$rng.GetBytes($otherAccessBytes);$rng.GetBytes($otherRefreshBytes);$rng.Dispose()
$access=[Convert]::ToBase64String($accessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$refresh=[Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherAccess=[Convert]::ToBase64String($otherAccessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherRefresh=[Convert]::ToBase64String($otherRefreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$sha=[Security.Cryptography.SHA256]::Create()
$accessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($access)))).Replace('-','')
$refreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh)))).Replace('-','')
$otherAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherAccess)))).Replace('-','')
$otherRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherRefresh)))).Replace('-','')
$sha.Dispose()
$historyFixtureFamily=[guid]::NewGuid().ToString()
$seed=@"
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','$fixturePasswordHash',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day');
INSERT INTO astatradon.profiles(account,visibility) VALUES('$fixtureId','{"achievements":true}'::jsonb);
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$otherFixtureId','$otherUsername','$otherEmail','integration-fixture',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$otherAccessHash','hex'),decode('$otherRefreshHash','hex'),'$otherFixtureId',now()+interval '10 minutes',now()+interval '1 day');
INSERT INTO astatradon.account_login_history(account,session_family,login_type,device_name,operating_system,app_version,ip_address) VALUES('$otherFixtureId','$historyFixtureFamily','password','Other security history fixture','Windows test','0.5.0','198.51.100.8'::inet);
"@
$testRunId=[guid]::NewGuid().ToString('N')
$apiLog=Join-Path $env:TEMP ("astatradon-community-api-test-$testRunId.log")
$apiError=Join-Path $env:TEMP ("astatradon-community-api-test-error-$testRunId.log")
function Invoke-Sql([string]$Sql) {
    & $psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql | Out-Null
    if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture operation failed.'}
}
function Read-Sql([string]$Sql) {
    $value=& $psql -X -w -A -t -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql
    if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture query failed.'}
    return ([string]($value|Select-Object -First 1)).Trim()
}
function Assert-Status($Response,[int]$Expected,[string]$Name) {
    if([int]$Response.StatusCode -ne $Expected){throw "$Name returned HTTP $($Response.StatusCode), expected $Expected."}
    Write-Output "PASS $Name ($Expected)"
}
function ConvertFrom-Base32([string]$Text) {
    $alphabet='ABCDEFGHIJKLMNOPQRSTUVWXYZ234567';$bytes=[Collections.Generic.List[byte]]::new();$buffer=0;$bits=0
    foreach($character in $Text.ToUpperInvariant().Replace('=','').ToCharArray()){$value=$alphabet.IndexOf($character);if($value -lt 0){throw 'Invalid Base32 test secret.'};$buffer=($buffer -shl 5) -bor $value;$bits+=5;if($bits -ge 8){$bits-=8;$bytes.Add([byte](($buffer -shr $bits) -band 255));$buffer=$buffer -band ((1 -shl $bits)-1)}}
    return ,$bytes.ToArray()
}
function Get-Totp([string]$Secret,[long]$StepOffset=0) {
    $secretBytes=ConvertFrom-Base32 $Secret;$step=[long][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)+$StepOffset;$counter=[BitConverter]::GetBytes($step);if([BitConverter]::IsLittleEndian){[Array]::Reverse($counter)}
    $hmac=[Security.Cryptography.HMACSHA1]::new($secretBytes);try{$hash=$hmac.ComputeHash($counter)}finally{$hmac.Dispose();[Security.Cryptography.CryptographicOperations]::ZeroMemory($secretBytes)}
    $offset=$hash[$hash.Length-1] -band 15;$binary=(($hash[$offset] -band 127) -shl 24) -bor (($hash[$offset+1] -band 255) -shl 16) -bor (($hash[$offset+2] -band 255) -shl 8) -bor ($hash[$offset+3] -band 255);return ($binary%1000000).ToString('D6')
}
function Test-PublicIntelEndpoint([string]$Route,[hashtable]$Body,[scriptblock]$Validate,[string]$Name) {
    $response=Invoke-WebRequest ($base+$Route) -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body ($Body|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    if([int]$response.StatusCode -eq 200){
        $payload=$response.Content|ConvertFrom-Json
        if(-not (& $Validate $payload)){throw "$Name returned HTTP 200 but its response contract was invalid."}
        Write-Output "PASS $Name"
        return
    }
    if([int]$response.StatusCode -in @(429,502,503,504)){
        Write-Warning "DEGRADED ${Name}: external provider returned HTTP $($response.StatusCode); endpoint reported provider unavailability without fabricated data."
        return
    }
    throw "$Name returned unexpected HTTP $($response.StatusCode)."
}
try {
    if(!(Test-Path $serverDll)){throw 'Build the Release solution before running this integration check.'}
    $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe'
    & $pg -D (Join-Path $services 'devdata') status *> $null
    if($LASTEXITCODE -ne 0){throw 'The isolated local PostgreSQL test service is not running.'}
    & dotnet $serverDll --migrate
    if($LASTEXITCODE -ne 0){throw 'Local test database migration failed.'}
    Invoke-Sql $seed
    Invoke-Sql "INSERT INTO astatradon.news(title,summary,body,category,author) VALUES('Dispatch ownership fixture $suffix','Per-account read-state fixture','Test-only announcement body','Announcement','$fixtureId')"
    $dispatchFixtureId=Read-Sql "SELECT id FROM astatradon.news WHERE title='Dispatch ownership fixture $suffix' AND author='$fixtureId'"
    $api=Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"'+$serverDll+'"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $base="https://localhost:$Port/";$ready=$false
    for($i=0;$i -lt 20;$i++) {
        try {$health=Invoke-RestMethod ($base+'health') -SkipCertificateCheck -TimeoutSec 2;if($health.status -eq 'ready'){$ready=$true;break}} catch {}
        Start-Sleep -Milliseconds 300
    }
    if(!$ready){throw 'Source API did not become ready on its loopback test port.'}
    $confirmPage=Invoke-WebRequest ($base+'confirm') -SkipCertificateCheck
    if($confirmPage.Content -notmatch '<script\s+src="/confirm\.js"\s+defer></script>' -or $confirmPage.Content -match '<script(?:\s[^>]*)?>\s*[^<]') {throw 'Email confirmation page must use an external deferred script without inline JavaScript.'}
    $confirmScript=Invoke-WebRequest ($base+'confirm.js') -SkipCertificateCheck
    if([int]$confirmScript.StatusCode -ne 200 -or $confirmScript.Content -notmatch '/auth/confirm' -or $confirmScript.Headers['Content-Type'] -notmatch 'javascript') {throw 'Email confirmation script route is missing or invalid.'}
    Write-Output 'PASS email confirmation uses the external same-origin script'
    $headers=@{Authorization='Bearer '+$access}
    $otherHeaders=@{Authorization='Bearer '+$otherAccess}
    $deviceId=[guid]::NewGuid().ToString('N')
    $settingsBaseline=Invoke-RestMethod ($base+'platform/settings') -SkipCertificateCheck
    $settingsGuardBody=@{
        supportEmail=if($null -eq $settingsBaseline.supportEmail){''}else{$settingsBaseline.supportEmail}
        officialGitHubUrl=if($null -eq $settingsBaseline.officialGitHubUrl){''}else{$settingsBaseline.officialGitHubUrl}
        officialWebsiteUrl=if($null -eq $settingsBaseline.officialWebsiteUrl){''}else{$settingsBaseline.officialWebsiteUrl}
        platformName=if($null -eq $settingsBaseline.platformName){''}else{$settingsBaseline.platformName}
    }
    $memberAdminGuardCases=@(
        @{Method='GET';Path='account/admin/academy/catalog'},
        @{Method='PUT';Path='account/admin/academy/catalog'},
        @{Method='GET';Path=('account/admin/academy/progression/'+$fixtureId)},
        @{Method='POST';Path=('account/admin/achievements/'+$fixtureId)},
        @{Method='GET';Path='account/admin/forum/reports'},
        @{Method='PUT';Path='account/admin/forum/reports/1'},
        @{Method='PUT';Path='account/admin/forum/topics/1'},
        @{Method='GET';Path='account/admin/releases'},
        @{Method='POST';Path='account/admin/roadmap'},
        @{Method='PUT';Path='account/admin/roadmap/1'},
        @{Method='DELETE';Path='account/admin/roadmap/1'},
        @{Method='POST';Path='account/admin/releases'},
        @{Method='DELETE';Path='account/admin/releases/1'},
        @{Method='POST';Path='account/admin/status/incidents'},
        @{Method='PUT';Path='account/admin/status/incidents/1/resolve'},
        @{Method='POST';Path='account/admin/news'},
        @{Method='PUT';Path='account/admin/news/1'},
        @{Method='DELETE';Path='account/admin/news/1'},
        @{Method='PUT';Path='account/admin/community/channels/general'},
        @{Method='GET';Path='account/admin/community/reports'},
        @{Method='PUT';Path='account/admin/community/reports/1'},
        @{Method='GET';Path='account/admin/support/assignees'},
        @{Method='PUT';Path='account/admin/support/tickets/1'},
        @{Method='POST';Path='account/admin/roles';Body=@{userName=$username;role='Analyst'}},
        @{Method='GET';Path='account/admin/moderation/queue'},
        @{Method='POST';Path='account/admin/moderation';Body=@{userName=$username;action='warn';reason='isolated authorization test'}},
        @{Method='POST';Path='account/admin/reset';Body=@{userName=$username;reason='isolated authorization test'}},
        @{Method='POST';Path='account/admin/delete';Body=@{userName=$username;confirmation=$username;reason='isolated authorization test'}},
        @{Method='GET';Path=('account/admin/history?userName='+[uri]::EscapeDataString($username))},
        @{Method='GET';Path='account/admin/overview'},
        @{Method='GET';Path=('account/admin/users?query='+[uri]::EscapeDataString($username))},
        @{Method='GET';Path='account/admin/audit'},
        @{Method='PUT';Path='account/admin/platform-settings';Body=$settingsGuardBody}
    )
    $sourceAdminRoutes=@()
    foreach($sourceFile in @((Join-Path $root 'src/AstatRadon.Server/Program.cs'),(Join-Path $root 'src/AstatRadon.Server/CommunityEndpoints.cs'))){
        $sourceText=[IO.File]::ReadAllText($sourceFile)
        foreach($routeMatch in [regex]::Matches($sourceText,'app\.Map(Get|Post|Put|Delete)\(\s*"([^"]+)"')){
            if($routeMatch.Groups[2].Value.StartsWith('/account/admin/')){$sourceAdminRoutes+=($routeMatch.Groups[1].Value.ToUpperInvariant()+' '+$routeMatch.Groups[2].Value.TrimStart('/'))}
        }
    }
    $sourceAdminRoutes=@($sourceAdminRoutes|Sort-Object -Unique)
    if($memberAdminGuardCases.Count -ne $sourceAdminRoutes.Count){throw "Member admin-guard matrix has $($memberAdminGuardCases.Count) cases for $($sourceAdminRoutes.Count) source route shapes."}
    foreach($sourceRoute in $sourceAdminRoutes){
        $parts=$sourceRoute -split ' ',2;$routePattern='^'
        foreach($segment in [regex]::Split($parts[1],'(\{[^}]+\})')){if($segment -match '^\{[^}]+\}$'){$routePattern+='[^/]+'}else{$routePattern+=[regex]::Escape($segment)}}
        $routePattern+='$'
        $covered=@($memberAdminGuardCases|Where-Object{$_.Method -eq $parts[0] -and [regex]::IsMatch(($_.Path -split '\?')[0],$routePattern,[Text.RegularExpressions.RegexOptions]::IgnoreCase)})
        if($covered.Count -ne 1){throw "Source admin route '$sourceRoute' must have exactly one Member denial case; found $($covered.Count)."}
    }
    foreach($case in $memberAdminGuardCases){
        $request=@{Uri=($base+$case.Path);Method=$case.Method;SkipCertificateCheck=$true;Headers=$headers;SkipHttpErrorCheck=$true}
        if($case.Method -ne 'GET'){$request.ContentType='application/json';$request.Body=if($case.Body){$case.Body|ConvertTo-Json -Compress}else{'{}'}}
        $response=Invoke-WebRequest @request
        Assert-Status $response 403 ("Member denied $($case.Method) $($case.Path)")
    }
    Write-Output "PASS Member is denied across all $($memberAdminGuardCases.Count) administrative route shapes"
    $freshLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;deviceId=$deviceId;deviceName='Session rotation fixture'}|ConvertTo-Json -Compress)
    $freshHeaders=@{Authorization='Bearer '+$freshLogin.accessToken}
    $sessionInventory=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $freshHeaders
    if(@($sessionInventory).Count -lt 2 -or !(@($sessionInventory)|Where-Object {$_.isCurrent -and $_.deviceName -eq 'Session rotation fixture'})){throw 'New login was not represented in its session inventory.'}
    $oldRefresh=$freshLogin.refreshToken
    $rotated=Invoke-RestMethod ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$oldRefresh}|ConvertTo-Json -Compress)
    if(!$rotated.accessToken -or $rotated.refreshToken -eq $oldRefresh){throw 'Refresh token was not rotated.'}
    $replayed=Invoke-WebRequest ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$oldRefresh}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $replayed 401 'Previously used refresh token is rejected'
    $revokedSession=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$rotated.accessToken} -SkipHttpErrorCheck
    Assert-Status $revokedSession 401 'Refresh-token reuse revokes its session family'
    $otherSessionInventory=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    if(@($otherSessionInventory).Count -lt 1){throw 'Refresh-token replay affected a separate account session.'}
    Write-Output 'PASS session inventory, refresh rotation, replay detection, and family revocation'
    $otherLoginHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers $otherHeaders
    $otherLoginEvent=@($otherLoginHistory.items|Where-Object {$_.deviceName -eq 'Other security history fixture'}|Select-Object -First 1)
    if($otherLoginEvent.Count -ne 1 -or $otherLoginEvent[0].readAt){throw 'Other account login-history fixture was missing or already read.'}
    $foreignLoginHistoryRead=Invoke-WebRequest ($base+'account/security/login-history/'+$otherLoginEvent[0].id+'/read') -Method Put -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $foreignLoginHistoryRead 404 'Other-account login history cannot be marked read'
    $ownerLoginHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers $otherHeaders
    if(@($ownerLoginHistory.items|Where-Object {$_.id -eq $otherLoginEvent[0].id -and !$_.readAt}).Count -ne 1){throw 'Denied login-history mutation changed the other account event.'}
    $ownLoginHistoryRead=Invoke-WebRequest ($base+'account/security/login-history/'+$otherLoginEvent[0].id+'/read') -Method Put -SkipCertificateCheck -Headers $otherHeaders
    Assert-Status $ownLoginHistoryRead 204 'Login-history owner marks event read'
    Write-Output 'PASS login-history visibility and read-state ownership isolation'
    $otherTrustedDeviceId=[guid]::NewGuid().ToString()
    Invoke-Sql "INSERT INTO astatradon.trusted_devices(id,account,name,os,app_version,public_key,expires_at) VALUES('$otherTrustedDeviceId','$otherFixtureId','Other account trust fixture','Windows test','0.5.0',decode('00','hex'),now()+interval '30 days')"
    $foreignDeviceRevoke=Invoke-WebRequest ($base+'account/device-trust/revoke') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{deviceId=$otherTrustedDeviceId;password=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $foreignDeviceRevoke 404 'Other-account trusted device cannot be revoked'
    $otherTrustList=Invoke-RestMethod ($base+'account/device-trust') -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($otherTrustList)|Where-Object {$_.deviceId -eq $otherTrustedDeviceId -and !$_.revoked}).Count){throw 'Denied trusted-device revocation changed the other account device.'}
    Write-Output 'PASS trusted-device inventory and revocation ownership isolation'
    $enrollChallenge=Invoke-RestMethod ($base+'account/device-trust/challenges/enroll') -Method Post -SkipCertificateCheck -Headers $headers
    $ecdsa=[Security.Cryptography.ECDsa]::Create();$ecdsa.GenerateKey([Security.Cryptography.ECCurve]::CreateFromFriendlyName('nistP256'))
    try {
        $nonceBytes=[Convert]::FromBase64String(($enrollChallenge.challenge.Replace('-','+').Replace('_','/')+'====').Substring(0,[Math]::Ceiling($enrollChallenge.challenge.Length/4.0)*4))
        $sidPseudonym=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
        $installationId=[guid]::NewGuid().ToString('N')
        $enrollSignature=[Convert]::ToBase64String($ecdsa.SignData($nonceBytes,[Security.Cryptography.HashAlgorithmName]::SHA256))
        $enrollment=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$enrollChallenge.challengeId;password=$fixturePassword;publicKeySpki=[Convert]::ToBase64String($ecdsa.ExportSubjectPublicKeyInfo());signature=$enrollSignature;name='API integration device';operatingSystem='Windows test';appVersion='0.5.0';installationId=$installationId;sidPseudonym=$sidPseudonym}|ConvertTo-Json -Compress)
        $deviceList=Invoke-RestMethod ($base+'account/device-trust') -SkipCertificateCheck -Headers $headers
        if(!(@($deviceList)|Where-Object {$_.deviceId -eq $enrollment.deviceId -and !$_.revoked}).Count){throw 'Newly enrolled device was not listed.'}
        $loginChallenge=Invoke-RestMethod ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrollment.deviceId;trustToken=$enrollment.trustToken;installationId=$installationId;sidPseudonym=$sidPseudonym}|ConvertTo-Json -Compress)
        $canonical=([guid]$loginChallenge.challengeId).ToString('N')+':'+$loginChallenge.challenge
        $loginSignature=[Convert]::ToBase64String($ecdsa.SignData([Text.Encoding]::UTF8.GetBytes($canonical),[Security.Cryptography.HashAlgorithmName]::SHA256))
        $trustedLogin=Invoke-RestMethod ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$loginChallenge.challengeId;deviceId=$enrollment.deviceId;trustToken=$enrollment.trustToken;signature=$loginSignature;installationId=$installationId;sidPseudonym=$sidPseudonym}|ConvertTo-Json -Compress)
        if(!$trustedLogin.accessToken -or !$trustedLogin.trustToken -or $trustedLogin.trustToken -eq $enrollment.trustToken){throw 'Trusted login did not issue a session and rotate the trust token.'}
        $oldTokenReplay=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrollment.deviceId;trustToken=$enrollment.trustToken;installationId=$installationId;sidPseudonym=$sidPseudonym}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $oldTokenReplay 401 'Previously used device token is rejected'
        $revokedDevices=Invoke-RestMethod ($base+'account/device-trust') -SkipCertificateCheck -Headers $headers
        if(!(@($revokedDevices)|Where-Object {$_.deviceId -eq $enrollment.deviceId -and $_.revoked}).Count){throw 'Trust-token replay did not revoke the device.'}
        Write-Output 'PASS trusted-device challenge, proof, login, token rotation, and replay revocation'
    } finally { if($ecdsa){$ecdsa.Dispose()} }
    $dispatchOwnerInitial=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $headers
    $dispatchOtherInitial=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $otherHeaders
    if(@($dispatchOwnerInitial|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1 -or @($dispatchOtherInitial|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1){throw 'Dispatch fixture did not start unread for both accounts.'}
    $dispatchRead=Invoke-WebRequest ($base+'dispatch/'+$dispatchFixtureId+'/read') -Method Post -SkipCertificateCheck -Headers $headers
    Assert-Status $dispatchRead 204 'Dispatch read state is account-scoped'
    $dispatchOwnerAfter=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $headers
    $dispatchOtherAfter=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $otherHeaders
    if(@($dispatchOwnerAfter|Where-Object {$_.id -eq [long]$dispatchFixtureId -and $_.read}).Count -ne 1 -or @($dispatchOtherAfter|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1){throw 'Reading Dispatch as one account changed the other account read-state.'}
    Write-Output 'PASS Dispatch read-state isolation between accounts'

    $safeHealth=Invoke-RestMethod ($base+'api/health') -SkipCertificateCheck
    if($safeHealth.status -ne 'ready' -or $safeHealth.PSObject.Properties.Name -contains 'buildHash'){throw 'Public health check did not report readiness safely.'};Write-Output 'PASS public API health and information minimization'
    $incidents=Invoke-RestMethod ($base+'status/incidents') -SkipCertificateCheck
    if(@($incidents).Count -ne 0){throw 'Fixture database unexpectedly contains status incidents.'};Write-Output 'PASS status history is backend-backed'
    $incidentWrite=Invoke-WebRequest ($base+'account/admin/status/incidents') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{component='API';status='Maintenance';title='Fixture';message='Test';startsAt=$null;endsAt=$null}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $incidentWrite 403 'Status incident management Owner-only'
    $incidentResolve=Invoke-WebRequest ($base+'account/admin/status/incidents/1/resolve') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $incidentResolve 403 'Status incident resolution Owner-only'

    $channels=Invoke-WebRequest ($base+'community/channels') -SkipCertificateCheck -Headers $headers
    Assert-Status $channels 200 'Nexus channel list'
    $parsedChannels=@($channels.Content|ConvertFrom-Json)
    if(!$parsedChannels.slug.Contains('general')){throw 'General channel is missing from Nexus response.'}
    if($parsedChannels.slug.Contains('staff')){throw 'Member session unexpectedly received the Moderator-only channel.'}
    Write-Output 'PASS channel-role visibility'

    $before=Invoke-WebRequest ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
    Assert-Status $before 200 'Nexus history read'
    $messageText='Nexus integration fixture '+$suffix
    $payload=@{body=$messageText}|ConvertTo-Json
    $created=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $payload
    if(!$created.id){throw 'Nexus message create returned no id.'}
    Write-Output 'PASS Nexus message create'

    $foreignEdit=Invoke-WebRequest ($base+'community/messages/'+$created.id) -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Unauthorized cross-account edit'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $foreignEdit 403 'Nexus cross-account message edit denied'
    $foreignDelete=Invoke-WebRequest ($base+'community/messages/'+$created.id+'?reason=fixture') -Method Delete -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $foreignDelete 403 'Nexus cross-account message delete denied'
    $unchanged=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
    if(!(@($unchanged)|Where-Object {$_.id -eq $created.id -and $_.body -eq $messageText})){throw 'Denied cross-account message mutation changed the owner message.'}
    Write-Output 'PASS denied cross-account message mutations preserve owner content'

    $editedText='Nexus edited fixture '+$suffix
    $edit=Invoke-WebRequest ($base+'community/messages/'+$created.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body=$editedText}|ConvertTo-Json)
    Assert-Status $edit 204 'Nexus own-message edit'
    $history=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=Member') -SkipCertificateCheck -Headers $headers
    if(!(@($history)|Where-Object {$_.id -eq $created.id -and $_.body -eq $editedText})){throw 'Edited message did not return in Member history.'}
    Write-Output 'PASS Nexus role filter and edited history'

    $search=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($editedText)+'&channel=general') -SkipCertificateCheck -Headers $headers
    if(!(@($search)|Where-Object {$_.id -eq $created.id})){throw 'Nexus search did not find the edited message.'}
    Write-Output 'PASS Nexus authorized-channel search'

    $report=Invoke-WebRequest ($base+'community/messages/'+$created.id+'/reports') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{reason='integration fixture'}|ConvertTo-Json)
    Assert-Status $report 202 'Nexus report submission'
    $staff=Invoke-WebRequest ($base+'community/channels/staff/messages') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $staff 403 'Nexus restricted-channel read'
    $ownerWrite=Invoke-WebRequest ($base+'account/admin/news') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{title='test';summary='test';body='test';category='Announcement'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ownerWrite 403 'Owner-only newsroom write'
    $reports=Invoke-WebRequest ($base+'account/admin/community/reports') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $reports 403 'Moderator-only report queue'
    $deleted=Invoke-WebRequest ($base+'community/messages/'+$created.id+'?reason=fixture') -Method Delete -SkipCertificateCheck -Headers $headers
    Assert-Status $deleted 204 'Nexus own-message delete'

    $missing=Invoke-WebRequest ($base+'community/channels/does-not-exist/messages') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $missing 403 'Nexus unknown-channel access denial'
    $forgot=Invoke-WebRequest ($base+'auth/forgot') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body '{"email":"no-such-account@example.test"}'
    Assert-Status $forgot 202 'Password recovery generic response'
    $publishedReleases=Invoke-RestMethod ($base+'releases') -SkipCertificateCheck
    if(@($publishedReleases).Count -ne 0){throw 'Fixture database unexpectedly contains published releases.'};Write-Output 'PASS releases list contains only published entries'
    $roadmap=Invoke-RestMethod ($base+'roadmap/items') -SkipCertificateCheck
    if(@($roadmap).Count -ne 0){throw 'Fixture database unexpectedly contains roadmap entries.'};Write-Output 'PASS roadmap reads backend records only'
    $releaseWrite=Invoke-WebRequest ($base+'account/admin/releases') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{version='fixture';channel='Beta';title='fixture';notes='fixture';downloadUrl='https://example.invalid/test.zip';sha256=('a'*64);sizeBytes=100;minOs='Windows'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $releaseWrite 403 'Release publishing Owner-only'
    $roadmapWrite=Invoke-WebRequest ($base+'account/admin/roadmap') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{title='Fixture';description='Test';category='Test';status='Planned';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $roadmapWrite 403 'Roadmap editing Owner-only'
    $academyAdmin=Invoke-WebRequest ($base+'account/admin/academy/progression/'+$fixtureId) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $academyAdmin 403 'Academy admin progression Owner-only'

    $forumTopic=Invoke-RestMethod ($base+'forum/topics') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='OSINT Research';title='Forum integration '+$suffix;body='Fixture topic body'}|ConvertTo-Json)
    if(!$forumTopic.id){throw 'Forum topic create returned no id.'};Write-Output 'PASS forum topic creation'
    $forumTopicEdit=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='OSINT Research';title='Forum integration '+$suffix+' edited';body='Fixture topic edited body';tags=@('fixture','edit')}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumTopicEdit 204 'Forum topic owner can edit own topic'
    $forumTopicEditDenied=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id) -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{category='OSINT Research';title='Unauthorized edit '+$suffix;body='Should not persist'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumTopicEditDenied 404 'Other account cannot edit topic'
    $forumList=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $headers
    if(!(@($forumList)|Where-Object {$_.id -eq $forumTopic.id -and $_.own})){throw 'Forum topic missing from own filtered list.'};Write-Output 'PASS forum topic search and list'
    $forumOther=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($forumOther)|Where-Object {$_.id -eq $forumTopic.id -and $_.author -eq $username})){throw 'Shared forum topic was not visible to other members.'};Write-Output 'PASS shared forum topic visibility'
    $forumReply=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Member response fixture'}|ConvertTo-Json)
    Assert-Status $forumReply 201 'Forum reply create'
    $forumReplyId=($forumReply.Content|ConvertFrom-Json).id
    $forumReplyEditDenied=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts/'+$forumReplyId) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Unauthorized reply edit'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumReplyEditDenied 404 'Other account cannot edit forum reply'
    $forumReplyEdit=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts/'+$forumReplyId) -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Member response edited'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumReplyEdit 204 'Forum reply owner can edit own reply'
    $forumPosts=Invoke-RestMethod ($base+'forum/topics/'+$forumTopic.id+'/posts') -SkipCertificateCheck -Headers $headers
    if(!(@($forumPosts)|Where-Object {$_.id -eq $forumReplyId -and $_.body -eq 'Member response edited' -and $_.editedAt})){throw 'Edited forum reply body or edit timestamp was not returned.'};Write-Output 'PASS forum reply edit persists an edit timestamp'
    $forumSubscribe=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/subscription') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{subscribed=$true}|ConvertTo-Json)
    Assert-Status $forumSubscribe 204 'Forum topic subscription'
    $otherSubscribe=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/subscription') -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{subscribed=$true}|ConvertTo-Json)
    Assert-Status $otherSubscribe 204 'Second account forum subscription'
    $otherUnsubscribe=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/subscription') -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{subscribed=$false}|ConvertTo-Json)
    Assert-Status $otherUnsubscribe 204 'Second account removes only its subscription'
    $forumAfterUnsubscribe=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $headers
    if(!(@($forumAfterUnsubscribe)|Where-Object {$_.id -eq $forumTopic.id -and $_.subscribed})){throw 'Another account unsubscribe removed the original account subscription.'}
    $otherForumAfterUnsubscribe=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($otherForumAfterUnsubscribe)|Where-Object {$_.id -eq $forumTopic.id -and !$_.subscribed})){throw 'Unsubscribe did not clear the requesting account subscription.'}
    Write-Output 'PASS forum subscription ownership isolation between accounts'
    $forumReport=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/reports') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='fixture report'}|ConvertTo-Json)
    Assert-Status $forumReport 202 'Forum report submission'
    $forumReportId=($forumReport.Content|ConvertFrom-Json).id
    $forumQueue=Invoke-WebRequest ($base+'account/admin/forum/reports') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $forumQueue 403 'Forum report queue role enforcement'
    $forumResolveDenied=Invoke-WebRequest ($base+'account/admin/forum/reports/'+$forumReportId) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumResolveDenied 403 'Forum report resolution role enforcement'
    $forumModDenied=Invoke-WebRequest ($base+'account/admin/forum/topics/'+$forumTopic.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{pinned=$false;locked=$true;deleted=$false;reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumModDenied 403 'Forum moderation role enforcement'

    $ticket=Invoke-RestMethod ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='Technical';subject='Integration support fixture '+$suffix;body='Initial support message'}|ConvertTo-Json)
    if(!$ticket.id){throw 'Support ticket create returned no id.'};Write-Output 'PASS support ticket create'
    $otherTicket=Invoke-RestMethod ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{category='Technical';subject='Other support fixture '+$suffix;body='Other account support message'}|ConvertTo-Json)
    Invoke-Sql "UPDATE astatradon.accounts SET role='SupportAgent' WHERE id='$fixtureId'"
    $staffReply=Invoke-WebRequest ($base+'support/tickets/'+$otherTicket.id+'/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Staff notification fixture'}|ConvertTo-Json)
    Assert-Status $staffReply 201 'Support staff reply creates account notification'
    $ownerNotifications=Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $otherHeaders
    $ownerNotification=@($ownerNotifications|Where-Object {$_.ticketId -eq $otherTicket.id}|Select-Object -First 1)
    if($ownerNotification.Count -ne 1){throw 'Support reply notification was not delivered to its ticket owner.'}
    $foreignNotificationRead=Invoke-WebRequest ($base+'account/notifications/'+$ownerNotification[0].id+'/read') -Method Put -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $foreignNotificationRead 404 'Other-account support notification cannot be read or marked read'
    $ownerNotificationStillUnread=Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($ownerNotificationStillUnread)|Where-Object {$_.id -eq $ownerNotification[0].id})){throw 'Denied cross-account notification mutation changed its read state.'}
    $ownNotificationRead=Invoke-WebRequest ($base+'account/notifications/'+$ownerNotification[0].id+'/read') -Method Put -SkipCertificateCheck -Headers $otherHeaders
    Assert-Status $ownNotificationRead 204 'Notification owner marks support reply read'
    $unreadAfterOwnerRead=Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $otherHeaders
    if(@($unreadAfterOwnerRead|Where-Object {$_.id -eq $ownerNotification[0].id}).Count -ne 0){throw 'Read support notification remained in the unread list.'}
    Write-Output 'PASS support notification visibility and read-state ownership isolation'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    $ticketList=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($ticketList)|Where-Object {$_.id -eq $ticket.id -and $_.subject -like '*'+$suffix})){throw 'User ticket list did not contain its ticket.'};Write-Output 'PASS owner-only support ticket list'
    $otherTickets=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($otherTickets)|Where-Object {$_.id -eq $otherTicket.id}) -or @($otherTickets|Where-Object {$_.id -eq $ticket.id}).Count -ne 0){throw 'Support ticket list exposed another account ticket or omitted the member''s own ticket.'};Write-Output 'PASS support ticket isolation between accounts'
    $privateTicket=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $privateTicket 404 'Other-account support thread isolation'
    $ticketMessages=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $headers
    if(@($ticketMessages).Count -ne 1){throw 'Ticket history did not include initial message.'};Write-Output 'PASS support message history'
    $ticketReply=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Follow-up support fixture'}|ConvertTo-Json)
    Assert-Status $ticketReply 201 'Support ticket reply'
    $attachmentText='AstatRadon safe support attachment '+$suffix+"`n"
    $attachmentBytes=[Text.Encoding]::UTF8.GetBytes($attachmentText)
    $attachmentBody=@{fileName='diagnostic.txt';contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json
    $attachment=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $attachmentBody
    $attachmentSha=[Security.Cryptography.SHA256]::Create();$expectedAttachmentHash=([BitConverter]::ToString($attachmentSha.ComputeHash($attachmentBytes))).Replace('-','');$attachmentSha.Dispose()
    if($attachment.size -ne $attachmentBytes.Length -or $attachment.sha256 -ne $expectedAttachmentHash){throw 'Support attachment size/hash mismatch.'};Write-Output 'PASS safe text attachment upload and SHA-256'
    $unsupported=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName='payload.exe';contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $unsupported 400 'Support executable attachment rejection'
    $attachmentPath=Join-Path $env:TEMP ('astat-support-'+$suffix+'.txt')
    $attachmentDownload=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$attachment.id) -SkipCertificateCheck -Headers $headers -OutFile $attachmentPath -PassThru
    Assert-Status $attachmentDownload 200 'Support attachment download'
    if([IO.File]::ReadAllText($attachmentPath)-ne$attachmentText){throw 'Downloaded support attachment content differs.'};Remove-Item -LiteralPath $attachmentPath;Write-Output 'PASS support attachment round-trip'
    $privateAttachment=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$attachment.id) -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $privateAttachment 404 'Other-account attachment isolation'
    $ticketStatus=Invoke-WebRequest ($base+'account/admin/support/tickets/'+$ticket.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Resolved';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ticketStatus 403 'Support status staff-only'

    $achievementCatalog=Invoke-RestMethod ($base+'achievements/catalog') -SkipCertificateCheck
    $achievementCodes=@($achievementCatalog|ForEach-Object {$_.code})
    if(@($achievementCatalog).Count -lt 60 -or @($achievementCodes|Select-Object -Unique).Count -ne @($achievementCodes).Count){throw 'Achievement catalog must contain at least 60 unique entries.'}
    foreach($item in $achievementCatalog){if(!$item.code -or !$item.title -or !$item.category -or !$item.rarity -or !$item.icon -or !$item.scope -or $item.scope -ne 'ServerVerified'){throw 'Achievement catalog entry is missing required metadata or server verification scope.'}}
    if(@($achievementCatalog|Where-Object {$_.hidden -and ($_.title -ne 'Скрытое достижение' -or $_.description -ne 'Условие пока не раскрывается.' -or $_.criteria -or $_.icon -ne 'hidden' -or $_.code -match 'founder|responsible|partner|contribution|beta|developer')}).Count){throw 'Un-earned hidden achievement metadata was exposed.'}
    $rarities=@($achievementCatalog|ForEach-Object {$_.rarity}|Select-Object -Unique)
    if(@($rarities).Count -ne 7 -or @($achievementCatalog|Where-Object {$_.limited}).Count -eq 0){throw 'Achievement catalogue must cover all seven rarities and limited awards.'}
    Write-Output "PASS achievement catalogue metadata, rarity coverage, and unique count ($(@($achievementCatalog).Count))"
    $anonymousAchievementProgress=Invoke-WebRequest ($base+'account/achievements/progress') -SkipCertificateCheck -SkipHttpErrorCheck
    Assert-Status $anonymousAchievementProgress 401 'Achievement progress authentication'

    $progress=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    if($progress.xp -ne 0){throw 'Fixture progression did not start at zero XP.'};Write-Output 'PASS progression read'
    $course=Invoke-RestMethod ($base+'academy/complete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{courseId='osint-fundamentals';answerIndex=1}|ConvertTo-Json)
    if($course.xpAdded -ne 75 -or $course.level -ne 1 -or $course.rank -ne 'Recruit' -or @($course.newAchievements) -notcontains 'investigator' -or @($course.newAchievements) -notcontains 'first_trace'){throw 'OSINT completion did not award the expected XP and achievements.'};Write-Output 'PASS verified Academy completion and awards'
    $duplicate=Invoke-RestMethod ($base+'academy/complete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{courseId='osint-fundamentals';answerIndex=1}|ConvertTo-Json)
    if(!$duplicate.alreadyCompleted -or $duplicate.xpAdded -ne 0){throw 'Duplicate course completion awarded XP more than once.'};Write-Output 'PASS idempotent Academy completion'
    $wrong=Invoke-WebRequest ($base+'academy/complete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{courseId='network-security';answerIndex=1}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $wrong 400 'Academy wrong answer rejection'
    $network=Invoke-RestMethod ($base+'academy/complete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{courseId='network-security';answerIndex=0}|ConvertTo-Json)
    if($network.xpAdded -ne 75 -or $network.level -ne 2 -or @($network.newAchievements) -notcontains 'network_hunter'){throw 'Network course award was missing.'};Write-Output 'PASS Network Hunter course event'
    $wrongCtf=Invoke-WebRequest ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-source';answer='192.0.2.44'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $wrongCtf 400 'CTF incorrect answer rejected'
    $ctfEasy=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-source';answer='198.51.100.23'}|ConvertTo-Json)
    if($ctfEasy.xpAdded -ne 100 -or $ctfEasy.difficulty -ne 'Easy'){throw 'CTF Easy award was invalid.'};Write-Output 'PASS CTF Easy award'
    $ctfRepeat=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-source';answer='198.51.100.23'}|ConvertTo-Json)
    if(!$ctfRepeat.alreadyCompleted -or $ctfRepeat.xpAdded -ne 0){throw 'Repeated CTF award was not idempotent.'};Write-Output 'PASS CTF duplicate denied'
    $ctfMedium=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-evidence-sha256';answer='7C14DC8C50F0ECD91F49F037DFBF50101FAB322866029A3D4E49E3A655E6BA3B'}|ConvertTo-Json)
    if($ctfMedium.xpAdded -ne 250 -or $ctfMedium.difficulty -ne 'Medium'){throw 'CTF Medium award was invalid.'};Write-Output 'PASS CTF Medium award'
    $ctfHard=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-pattern';answer='password-spray'}|ConvertTo-Json)
    if($ctfHard.xpAdded -ne 500 -or $ctfHard.difficulty -ne 'Hard' -or $ctfHard.level -ne 11 -or $ctfHard.rank -ne 'Operator'){throw 'CTF Hard award or Rank threshold was invalid.'};Write-Output 'PASS CTF Hard award and Rank boundary'
    $finalProgress=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    if($finalProgress.xp -ne 1000 -or $finalProgress.level -ne 11 -or $finalProgress.rank -ne 'Operator' -or @($finalProgress.ctfCompletions).Count -ne 3 -or @($finalProgress.achievements).Count -ne 3 -or @($finalProgress.completions).Count -ne 2){throw 'Progression did not reflect persisted XP, Rank, CTF, course completions and achievements.'};Write-Output 'PASS synced Rank, CTF, course and achievement state'
    $evaluated=Invoke-RestMethod ($base+'account/achievements/evaluate') -Method Post -SkipCertificateCheck -Headers $headers
    $requiredAwards=@('rank_recruit','rank_operator','rank_analyst','ctf_first_flag','ctf_all_labs','ctf_auth_source','ctf_evidence_sha256','ctf_auth_pattern','ctf_difficulty_easy','ctf_difficulty_medium','ctf_difficulty_hard')
    foreach($code in $requiredAwards){if(@($evaluated.awarded) -notcontains $code){throw "Verified progression/CTF events did not award '$code'."}}
    $awardRepeat=Invoke-RestMethod ($base+'account/achievements/evaluate') -Method Post -SkipCertificateCheck -Headers $headers
    if(@($awardRepeat.awarded).Count -ne 0){throw 'Achievement evaluation is not idempotent.'}
    $achievementProgress=Invoke-RestMethod ($base+'account/achievements/progress') -SkipCertificateCheck -Headers $headers
    $allLabs=@($achievementProgress|Where-Object {$_.code -eq 'ctf_all_labs'}|Select-Object -First 1);$manualProgress=@($achievementProgress|Where-Object {$_.manual -and $_.progress -ne $null}).Count;$badPercent=@($achievementProgress|Where-Object {$null -ne $_.percent -and ($_.percent -lt 0 -or $_.percent -gt 100)}).Count; if(@($achievementProgress).Count -ne @($achievementCatalog).Count -or $manualProgress -ne 0 -or $allLabs.Count -ne 1 -or !$allLabs[0].earned -or $allLabs[0].progress -ne 3 -or $allLabs[0].target -ne 3 -or $allLabs[0].percent -ne 100 -or $badPercent -ne 0){throw ('Achievement progress mismatch: catalog='+@($achievementCatalog).Count+' progress='+@($achievementProgress).Count+' manualProgress='+$manualProgress+' badPercent='+$badPercent+' ctfAllLabs='+($allLabs|ConvertTo-Json -Compress))}
    $expectedPublicBadgeCount=@($achievementProgress|Where-Object {$_.earned}).Count;Write-Output "PASS verified achievement evaluation, progress, and idempotency ($expectedPublicBadgeCount earned)"
    $xpHistory=Invoke-RestMethod ($base+'account/progression/history') -SkipCertificateCheck -Headers $headers
    if(@($xpHistory).Count -ne 5 -or (@($xpHistory)|Measure-Object -Property xp -Sum).Sum -ne 1000){throw 'XP history did not return the account-specific awards.'};Write-Output 'PASS private idempotent XP history'
    $rankBoard=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($rankBoard).PSObject.Properties.Name -ccontains 'userName'){throw 'Rank leaderboard unexpectedly returned an unapproved identity property.'}
    if(@($rankBoard).username -notcontains $username){throw 'Rank leaderboard omitted the public account.'};Write-Output 'PASS privacy-aware Rank leaderboard'
    $publicProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($publicProfile.xp -ne 1000 -or $publicProfile.level -ne 11 -or $publicProfile.rank -ne 'Operator' -or @($publicProfile.achievements).Count -ne $expectedPublicBadgeCount -or $publicProfile.PSObject.Properties.Name -contains 'email'){throw 'Public profile did not expose only the configured public progression.'};Write-Output 'PASS public profile progression and email privacy'
    $privateProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{achievements=$false}}|ConvertTo-Json -Depth 6
    $savedPrivacy=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $privateProfile
    Assert-Status $savedPrivacy 204 'Profile achievements privacy save'
    $logoBytes=[IO.File]::ReadAllBytes((Join-Path $root 'Assets/Logo50.png'))
    $validPng='data:image/png;base64,'+[Convert]::ToBase64String($logoBytes)
    $imageProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$validPng;bannerData=$validPng;visibility=@{avatar=$true;banner=$true;achievements=$false}}|ConvertTo-Json -Depth 6
    $imageSave=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $imageProfile
    Assert-Status $imageSave 204 'Decoded profile PNG upload'
    $imageProfilePublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($imageProfilePublic.avatarData -ne $validPng -or $imageProfilePublic.bannerData -ne $validPng){throw 'Decoded profile images were not persisted and returned under their visibility settings.'};Write-Output 'PASS decoded avatar/banner persistence and visibility'
    $fakePng='data:image/png;base64,'+[Convert]::ToBase64String([byte[]]@(137,80,78,71,13,10,26,10))
    $invalidImageProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$fakePng;bannerData=$null;visibility=@{avatar=$true;banner=$true;achievements=$false}}|ConvertTo-Json -Depth 6
    $invalidImage=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $invalidImageProfile -SkipHttpErrorCheck
    Assert-Status $invalidImage 400 'Profile image must decode beyond a matching file signature'
    $hiddenProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($null -ne $hiddenProfile.xp -or $null -ne $hiddenProfile.achievements){throw 'Private achievements leaked through the public profile.'};Write-Output 'PASS profile achievement privacy enforcement'
    $otherViewerProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck -Headers $otherHeaders
    if($null -ne $otherViewerProfile.xp -or $null -ne $otherViewerProfile.achievements){throw 'Private achievements leaked to another authenticated account.'};Write-Output 'PASS profile privacy for another authenticated account'
    $privateRank=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($privateRank).username -contains $username){throw 'Private Rank entry was not removed from the leaderboard.'};Write-Output 'PASS private Rank leaderboard visibility'
    $dnsPost=Invoke-RestMethod ($base+'intel/dns') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com';types='A,AAAA,CNAME,MX,NS,TXT'}|ConvertTo-Json)
    if(@($dnsPost.records).Count -ne 6 -or @($dnsPost.records.type) -cnotcontains 'TXT' -or @($dnsPost.records.type) -cnotcontains 'MX'){throw 'DNS POST did not return all allowlisted record types.'};Write-Output 'PASS bounded DNS POST and six record types'
    $dnsInvalid=Invoke-WebRequest ($base+'intel/dns') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com';types='A,CAA'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $dnsInvalid 400 'DNS record type allowlist'
    $dnsLegacy=Invoke-RestMethod ($base+'intel/dns?domain=example.com&types=A,AAAA,CNAME') -SkipCertificateCheck
    if(@($dnsLegacy.records).Count -ne 3){throw 'Legacy DNS GET compatibility route failed.'};Write-Output 'PASS legacy DNS GET compatibility'
    Test-PublicIntelEndpoint 'intel/ripe/ip' @{address='8.8.8.8'} {param($payload) $payload.state -eq 'ready' -and $payload.queriedIp} 'RIPE IP POST route'
    Test-PublicIntelEndpoint 'intel/ripe/asn' @{asn='AS15169'} {param($payload) $payload.state -eq 'ready' -and $payload.resource -eq 'AS15169'} 'RIPE ASN POST route'
    Test-PublicIntelEndpoint 'intel/rdap/domain' @{domain='example.com'} {param($payload) $payload.state -eq 'ready' -and $payload.domain -and $payload.PSObject.Properties.Name -cnotcontains 'entities' -and $payload.PSObject.Properties.Name -cnotcontains 'vcardArray'} 'IANA-bootstrap RDAP POST with contact redaction'
    $certInvalid=Invoke-WebRequest ($base+'intel/certificates') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='invalid..domain'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $certInvalid 400 'Certificate lookup validates JSON POST domain'
    $manualAward=Invoke-WebRequest ($base+'account/admin/achievements/'+$fixtureId) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='bug_hunter';reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $manualAward 403 'Manual achievement Owner-only'
    $mfaEnrollment=Invoke-RestMethod ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers
    if($mfaEnrollment.secret -notmatch '^[A-Z2-7]{32,64}$' -or $mfaEnrollment.otpauthUri -notmatch '^otpauth://totp/'){throw 'MFA enrollment response was invalid.'}
    $badMfaConfirm=Invoke-WebRequest ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='000000'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $badMfaConfirm 400 'Invalid MFA enrollment proof'
    $confirmCode=Get-Totp $mfaEnrollment.secret
    $mfaConfirm=Invoke-RestMethod ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code=$confirmCode}|ConvertTo-Json -Compress)
    if(!$mfaConfirm.enabled -or @($mfaConfirm.recoveryCodes).Count -ne 10){throw 'MFA confirmation did not issue ten recovery codes.'}
    $passwordOnly=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    if([int]$passwordOnly.StatusCode -ne 401 -or $passwordOnly.Content -notmatch 'totp_required'){throw 'MFA-enabled login did not require a second factor.'}
    Write-Output 'PASS MFA enrollment and mandatory second-factor challenge'
    $wrongMfa=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode='000000'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongMfa 401 'Incorrect MFA login proof'
    $currentStep=[long][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30);$waitSeconds=[int](30-([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()%30)+1);Start-Sleep -Seconds $waitSeconds
    $freshCode=Get-Totp $mfaEnrollment.secret
    $mfaLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$freshCode}|ConvertTo-Json -Compress)
    $mfaHeaders=@{Authorization='Bearer '+$mfaLogin.accessToken}
    $replayedTotp=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$freshCode}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $replayedTotp 401 'Replayed TOTP proof'
    $mfaDeviceEnrollmentChallenge=Invoke-RestMethod ($base+'account/device-trust/challenges/enroll') -Method Post -SkipCertificateCheck -Headers $mfaHeaders
    $mfaDeviceKey=[Security.Cryptography.ECDsa]::Create();$mfaDeviceKey.GenerateKey([Security.Cryptography.ECCurve]::CreateFromFriendlyName('nistP256'))
    try {
        $mfaDeviceNonce=[Convert]::FromBase64String(($mfaDeviceEnrollmentChallenge.challenge.Replace('-','+').Replace('_','/')+'====').Substring(0,[Math]::Ceiling($mfaDeviceEnrollmentChallenge.challenge.Length/4.0)*4))
        $mfaDeviceSid=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
        $mfaDeviceInstall=[guid]::NewGuid().ToString('N')
        $mfaDeviceProof=[Convert]::ToBase64String($mfaDeviceKey.SignData($mfaDeviceNonce,[Security.Cryptography.HashAlgorithmName]::SHA256))
        $mfaDeviceEnrollment=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $mfaHeaders -ContentType 'application/json' -Body (@{challengeId=$mfaDeviceEnrollmentChallenge.challengeId;password=$fixturePassword;publicKeySpki=[Convert]::ToBase64String($mfaDeviceKey.ExportSubjectPublicKeyInfo());signature=$mfaDeviceProof;name='MFA trusted-device fixture';operatingSystem='Windows test';appVersion='0.5.0';installationId=$mfaDeviceInstall;sidPseudonym=$mfaDeviceSid}|ConvertTo-Json -Compress)
        $deviceMfaChallenge=Invoke-RestMethod ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$mfaDeviceEnrollment.deviceId;trustToken=$mfaDeviceEnrollment.trustToken;installationId=$mfaDeviceInstall;sidPseudonym=$mfaDeviceSid}|ConvertTo-Json -Compress)
        $deviceMfaCanonical=([guid]$deviceMfaChallenge.challengeId).ToString('N')+':'+$deviceMfaChallenge.challenge
        $deviceMfaSignature=[Convert]::ToBase64String($mfaDeviceKey.SignData([Text.Encoding]::UTF8.GetBytes($deviceMfaCanonical),[Security.Cryptography.HashAlgorithmName]::SHA256))
        $deviceMfaMissing=Invoke-WebRequest ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$deviceMfaChallenge.challengeId;deviceId=$mfaDeviceEnrollment.deviceId;trustToken=$mfaDeviceEnrollment.trustToken;signature=$deviceMfaSignature;installationId=$mfaDeviceInstall;sidPseudonym=$mfaDeviceSid}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $deviceMfaMissing 401 'Trusted-device login still requires TOTP'
        if($deviceMfaMissing.Content -notmatch 'totp_required'){throw 'Trusted-device login omitted the explicit TOTP challenge.'}
        $deviceChallengeRetry=Invoke-RestMethod ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$mfaDeviceEnrollment.deviceId;trustToken=$mfaDeviceEnrollment.trustToken;installationId=$mfaDeviceInstall;sidPseudonym=$mfaDeviceSid}|ConvertTo-Json -Compress)
        $deviceRetryCanonical=([guid]$deviceChallengeRetry.challengeId).ToString('N')+':'+$deviceChallengeRetry.challenge
        $deviceRetrySignature=[Convert]::ToBase64String($mfaDeviceKey.SignData([Text.Encoding]::UTF8.GetBytes($deviceRetryCanonical),[Security.Cryptography.HashAlgorithmName]::SHA256))
        $stepWait=[int](30-([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()%30)+1);Start-Sleep -Seconds $stepWait
        $deviceTotp=Get-Totp $mfaEnrollment.secret
        $mfaTrustedLogin=Invoke-RestMethod ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$deviceChallengeRetry.challengeId;deviceId=$mfaDeviceEnrollment.deviceId;trustToken=$mfaDeviceEnrollment.trustToken;signature=$deviceRetrySignature;installationId=$mfaDeviceInstall;sidPseudonym=$mfaDeviceSid;totpCode=$deviceTotp}|ConvertTo-Json -Compress)
        if(!$mfaTrustedLogin.accessToken -or !$mfaTrustedLogin.trustToken -or $mfaTrustedLogin.trustToken -eq $mfaDeviceEnrollment.trustToken){throw 'TOTP-protected trusted login did not issue a session and rotate the device token.'}
        Write-Output 'PASS trusted-device login requires and accepts fresh TOTP when MFA is enabled'
    } finally { if($mfaDeviceKey){$mfaDeviceKey.Dispose()} }
    $recoveryCode=$mfaConfirm.recoveryCodes[0]
    $recoveryLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$recoveryCode}|ConvertTo-Json -Compress)
    $recoveryHeaders=@{Authorization='Bearer '+$recoveryLogin.accessToken}
    $recoveryReplay=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$recoveryCode}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $recoveryReplay 401 'Replayed recovery code'
    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $mfaHeaders
    if(!$mfaStatus.enabled -or $mfaStatus.recoveryCodesRemaining -ne 9){throw 'Recovery code was not consumed exactly once.'}
    $disableCode=$mfaConfirm.recoveryCodes[1]
    $disable=Invoke-WebRequest ($base+'account/mfa/disable') -Method Post -SkipCertificateCheck -Headers $recoveryHeaders -ContentType 'application/json' -Body (@{password=$fixturePassword;code=$disableCode}|ConvertTo-Json -Compress)
    Assert-Status $disable 204 'MFA disable requires password and fresh recovery proof'
    Write-Output 'PASS TOTP replay protection, one-use recovery, and MFA disable'
}
finally {
    if($api -and !$api.HasExited){Stop-Process -Id $api.Id -Force;Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue}
    if($attachmentPath -and (Test-Path -LiteralPath $attachmentPath)){Remove-Item -LiteralPath $attachmentPath -ErrorAction SilentlyContinue}
    try {Invoke-Sql "DELETE FROM astatradon.forum_reports WHERE reporter IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.forum_subscriptions WHERE account IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.forum_topics WHERE author IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.chat_reports WHERE reporter='$fixtureId'; DELETE FROM astatradon.chat_messages WHERE author='$fixtureId'; DELETE FROM astatradon.news WHERE author IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.sessions WHERE account IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.accounts WHERE id IN ('$fixtureId','$otherFixtureId');"} catch {}
    Remove-Item Env:ConnectionStrings__Accounts,Env:PGPASSWORD,Env:Smtp__Password,Env:RateLimit__RequestsPerMinute,Env:AuthenticationRateLimit__RequestsPerMinute,Env:Security__TotpEncryptionKey -ErrorAction SilentlyContinue
}
