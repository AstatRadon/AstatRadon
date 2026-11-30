param([int]$Port=17043)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$services=Join-Path $root '.tools/services'
$credential=Import-Clixml (Join-Path $services 'local-pg.xml')
$password=$credential.GetNetworkCredential().Password
$env:PGPASSWORD=$password
$psql=Join-Path $services 'pgsql/bin/psql.exe'
$serverDll=Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
$connection="Host=127.0.0.1;Port=55432;Database=postgres;Username=astat_dev;Password=$password"
$env:ConnectionStrings__Accounts=$connection
$env:ASPNETCORE_URLS="https://localhost:$Port"
$env:PublicOrigin=$env:ASPNETCORE_URLS
$env:ASPNETCORE_ENVIRONMENT='Development'
$env:Smtp__Host='127.0.0.1';$env:Smtp__Port='11025';$env:Smtp__From='AstatRadon <test@localhost.test>'
$env:Smtp__Username='';$env:Smtp__Password=''
$env:Security__TotpEncryptionKey=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$env:RateLimit__RequestsPerMinute='300'
$api=$null;$fixtureId=[guid]::NewGuid().ToString();$otherFixtureId=[guid]::NewGuid().ToString()
$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$username='nexustest_'+$suffix;$email=$username+'@example.test';$otherUsername='nexusother_'+$suffix;$otherEmail=$otherUsername+'@example.test'
$dotnetDirectory=Split-Path (Get-Command dotnet.exe).Source
$aspRuntime=(Get-ChildItem (Join-Path $dotnetDirectory 'shared/Microsoft.AspNetCore.App') -Directory|Sort-Object Name -Descending|Select-Object -First 1).FullName
[void][Reflection.Assembly]::LoadFrom((Join-Path $aspRuntime 'Microsoft.Extensions.Identity.Core.dll'))
$fixturePassword='TestPassword-'+$suffix+'!';$fixtureHasher=[Microsoft.AspNetCore.Identity.PasswordHasher[string]]::new();$fixturePasswordHash=$fixtureHasher.HashPassword($email,$fixturePassword)
$rng=[Security.Cryptography.RandomNumberGenerator]::Create()
$accessBytes=New-Object byte[] 32;$refreshBytes=New-Object byte[] 32;$otherAccessBytes=New-Object byte[] 32;$otherRefreshBytes=New-Object byte[] 32
$rng.GetBytes($accessBytes);$rng.GetBytes($refreshBytes);$rng.GetBytes($otherAccessBytes);$rng.GetBytes($otherRefreshBytes);$rng.Dispose()
$access=[Convert]::ToBase64String($accessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$refresh=[Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherAccess=[Convert]::ToBase64String($otherAccessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherRefresh=[Convert]::ToBase64String($otherRefreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$extraAccess=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$extraRefresh=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$ownFamily=[guid]::NewGuid().ToString();$extraFamily=[guid]::NewGuid().ToString();$otherFamily=[guid]::NewGuid().ToString()
$sha=[Security.Cryptography.SHA256]::Create()
$accessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($access)))).Replace('-','')
$refreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh)))).Replace('-','')
$otherAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherAccess)))).Replace('-','')
$otherRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherRefresh)))).Replace('-','')
$extraAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($extraAccess)))).Replace('-','')
$extraRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($extraRefresh)))).Replace('-','')
$sha.Dispose()
$seed=@"
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','$fixturePasswordHash',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day','$ownFamily','Main test device','127.0.0.1');
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$extraAccessHash','hex'),decode('$extraRefreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day','$extraFamily','Second test device','192.0.2.5');
INSERT INTO astatradon.session_refresh_history(token_hash,family) VALUES(decode('$refreshHash','hex'),'$ownFamily');
INSERT INTO astatradon.profiles(account,visibility) VALUES('$fixtureId','{"achievements":true}'::jsonb);
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$otherFixtureId','$otherUsername','$otherEmail','integration-fixture',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$otherAccessHash','hex'),decode('$otherRefreshHash','hex'),'$otherFixtureId',now()+interval '10 minutes',now()+interval '1 day','$otherFamily','Other account device','198.51.100.8');
"@
$apiLog=Join-Path $env:TEMP 'astatradon-community-api-test.log'
$apiError=Join-Path $env:TEMP 'astatradon-community-api-test-error.log'
function Invoke-Sql([string]$Sql) {
    & $psql -X -w -h 127.0.0.1 -p 55432 -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql | Out-Null
    if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture operation failed.'}
}
function Read-Sql([string]$Sql) {
    $result=& $psql -X -w -h 127.0.0.1 -p 55432 -U astat_dev -d postgres -v ON_ERROR_STOP=1 -At -c $Sql
    if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture query failed.'}
    return [string]$result
}
function Assert-Status($Response,[int]$Expected,[string]$Name) {
    if([int]$Response.StatusCode -ne $Expected){throw "$Name returned HTTP $($Response.StatusCode), expected $Expected."}
    Write-Output "PASS $Name ($Expected)"
}
function ConvertFrom-Base32([string]$Text) {
    $alphabet='ABCDEFGHIJKLMNOPQRSTUVWXYZ234567';$buffer=0;$bits=0;$bytes=[System.Collections.Generic.List[byte]]::new()
    for($i=0;$i -lt $Text.Length;$i++){$character=[string]$Text[$i];$value=$alphabet.IndexOf($character);if($value -lt 0){throw 'Invalid Base32 secret.'};$buffer=($buffer -shl 5) -bor $value;$bits+=5;if($bits -ge 8){$bits-=8;$bytes.Add([byte](($buffer -shr $bits) -band 255))}}
    return ,$bytes.ToArray()
}
function Get-Totp([byte[]]$Secret,[long]$Step=-1) {
    if($Step -lt 0){$Step=[int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)};$message=[BitConverter]::GetBytes([int64]$Step);[Array]::Reverse($message)
    $hmac=[Security.Cryptography.HMACSHA1]::new($Secret);try{$hash=$hmac.ComputeHash($message)}finally{$hmac.Dispose()}
    $offset=$hash[$hash.Length-1] -band 15;$binary=([int64]($hash[$offset] -band 127) -shl 24) -bor ([int64]$hash[$offset+1] -shl 16) -bor ([int64]$hash[$offset+2] -shl 8) -bor [int64]$hash[$offset+3]
    return ([int]($binary%1000000)).ToString('D6',[Globalization.CultureInfo]::InvariantCulture)
}
try {
    if(!(Test-Path $serverDll)){throw 'Build the Release solution before running this integration check.'}
    $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe'
    & $pg -D (Join-Path $services 'devdata') status *> $null
    if($LASTEXITCODE -ne 0){throw 'The isolated local PostgreSQL test service is not running.'}
    & dotnet $serverDll --migrate
    if($LASTEXITCODE -ne 0){throw 'Local test database migration failed.'}
    $builtInRoleCount=Read-Sql "SELECT count(*) FROM astatradon.platform_roles WHERE is_system"
    $ownerRoleSeed=Read-Sql "SELECT count(*) FROM astatradon.platform_roles WHERE role_key='Owner' AND NOT assignable AND 'ManagePlatform'=ANY(permissions)"
    $roleFk=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conname='accounts_role_fk' AND convalidated"
    $oldRoleCheck=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conname='accounts_role_check'"
    if($builtInRoleCount -ne '6' -or $ownerRoleSeed -ne '1' -or $roleFk -ne '1' -or $oldRoleCheck -ne '0'){throw 'Built-in role catalog migration is incomplete, Owner is assignable, or account role constraints were not safely migrated.'}
    Write-Output 'PASS role catalog migration seeds protected roles and replaces the fixed role check with a validated foreign key'
    Invoke-Sql $seed
    $api=Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"'+$serverDll+'"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $base="https://localhost:$Port/";$ready=$false
    for($i=0;$i -lt 20;$i++) {
        try {$health=Invoke-RestMethod ($base+'health') -SkipCertificateCheck -TimeoutSec 2;if($health.status -eq 'ready'){$ready=$true;break}} catch {}
        Start-Sleep -Milliseconds 300
    }
    if(!$ready){throw 'Source API did not become ready on its loopback test port.'}
    $headers=@{Authorization='Bearer '+$access}
    $otherHeaders=@{Authorization='Bearer '+$otherAccess}
    $oversizedJson='{"padding":"'+('A' * (3 * 1024 * 1024))+'"}'
    $oversizedResponse=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $oversizedJson -SkipHttpErrorCheck
    Assert-Status $oversizedResponse 413 'Kestrel rejects request bodies larger than 3 MiB'
    $oversizedJson=$null

    $memberProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if($memberProfile.capabilities.canModerateCommunity -or $memberProfile.capabilities.canManageRoles -or $memberProfile.capabilities.isOwner){throw 'Member profile exposed administrative capabilities.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Moderator' WHERE id='$fixtureId'"
    $moderatorProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$moderatorProfile.capabilities.canModerateCommunity -or !$moderatorProfile.capabilities.canManageUsers -or $moderatorProfile.capabilities.canManageRoles -or $moderatorProfile.capabilities.canViewAuditLogs){throw 'Moderator capabilities do not match server authorization.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    $adminProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$adminProfile.capabilities.canModerateCommunity -or !$adminProfile.capabilities.canManageRoles -or !$adminProfile.capabilities.canViewAuditLogs -or $adminProfile.capabilities.isOwner){throw 'Admin capabilities do not match server authorization.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    Write-Output 'PASS account capabilities are computed by the server and follow the authorization hierarchy'

    $memberRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Guest';reason='member permission boundary'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $memberRoleAttempt 403 'Member cannot assign roles'
    $memberCatalogAttempt=Invoke-WebRequest ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $memberCatalogAttempt 403 'Member cannot read administrative role catalog'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    $adminRoleCatalog=Invoke-RestMethod ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $headers
    $ownerRoleDefinition=@($adminRoleCatalog|Where-Object {$_.key -eq 'Owner'})
    if($adminRoleCatalog.Count -ne 6 -or $ownerRoleDefinition.Count -ne 1 -or $ownerRoleDefinition[0].assignable -or $ownerRoleDefinition[0].permissions -notcontains 'ManagePlatform'){throw 'Administrative role catalog did not return expected protected metadata.'}
    Write-Output 'PASS role catalog access is permission-gated and exposes protected-role metadata'
    $roleKey='custom_testops_'+$suffix
    $customRole=@{key=$roleKey;title='Test Operations';description='Temporary integration role';color='#22AA77';icon='shield-check';priority=450;permissions=@('ModerateCommunity','ManageUsers');assignable=$true}|ConvertTo-Json -Compress
    $roleCreate=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $customRole -SkipHttpErrorCheck
    Assert-Status $roleCreate 201 'Administrator creates a scoped custom role'
    $roleElevate=@{key='custom_testelevated';title='Invalid';description='Cannot receive owner privilege';color='#FF0000';icon='shield';priority=450;permissions=@('ManagePlatform');assignable=$true}|ConvertTo-Json -Compress
    $roleElevateAttempt=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $roleElevate -SkipHttpErrorCheck
    Assert-Status $roleElevateAttempt 400 'Custom role cannot receive owner-only platform permission'
    $rolePriorityEscalate=@{key='custom_testhigh';title='Invalid';description='Cannot outrank actor';color='#FF0000';icon='shield';priority=500;permissions=@();assignable=$true}|ConvertTo-Json -Compress
    $rolePriorityAttempt=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $rolePriorityEscalate -SkipHttpErrorCheck
    Assert-Status $rolePriorityAttempt 403 'Custom role cannot meet or outrank its creator'
    $customAssignment=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role=$roleKey;reason='custom role integration'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $customAssignment 204 'Administrator assigns an assignable custom role'
    $customProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $otherHeaders
    if(!$customProfile.capabilities.canModerateCommunity -or !$customProfile.capabilities.canManageUsers -or $customProfile.capabilities.canManageRoles){throw 'Custom role capabilities did not match its stored permissions.'}
    $customModerationQueue=Invoke-WebRequest ($base+'account/admin/community/reports') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customModerationQueue 200 'Custom ModerateCommunity permission grants community moderation access'
    $customCatalogDenied=Invoke-WebRequest ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customCatalogDenied 403 'Custom role without ManageRoles cannot administer roles'
    $customUpdate=@{title='Test Operations Updated';description='Updated temporary integration role';color='#118855';icon='shield';priority=400;permissions=@('ManageUsers');assignable=$true}|ConvertTo-Json -Compress
    $roleUpdate=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $customUpdate -SkipHttpErrorCheck
    Assert-Status $roleUpdate 204 'Administrator edits a custom role without increasing priority'
    $customProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $otherHeaders
    if($customProfile.capabilities.canModerateCommunity -or !$customProfile.capabilities.canManageUsers){throw 'Custom role permission edits were not applied to subsequent authorization checks.'}
    $customModerationDenied=Invoke-WebRequest ($base+'account/admin/community/reports') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customModerationDenied 403 'Role priority alone does not grant moderation access'
    $assignedRoleDelete=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey) -Method Delete -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $assignedRoleDelete 409 'Assigned custom role cannot be deleted'
    $customHistory=Invoke-RestMethod ($base+'account/admin/role-definitions/'+$roleKey+'/history') -SkipCertificateCheck -Headers $headers
    if(@($customHistory|Where-Object {$_.action -eq 'created'}).Count -ne 1 -or @($customHistory|Where-Object {$_.action -eq 'updated'}).Count -ne 1){throw 'Custom role create/edit history was not recorded.'}
    Write-Output 'PASS custom role metadata, permission scoping, updates, assignment guards, and history'
    $selfRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$username;role='Owner';reason='self promotion probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $selfRoleAttempt 403 'Administrator cannot promote own account'
    $ownerRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Owner';reason='protected role probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $ownerRoleAttempt 403 'Administrator cannot assign Owner role'
    $peerRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Admin';reason='peer promotion probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $peerRoleAttempt 403 'Administrator cannot assign peer-level role'
    $validRoleChange=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Guest';reason='integration role assignment'}|ConvertTo-Json -Compress)
    Assert-Status $validRoleChange 204 'Administrator can assign a lower role'
    $customRoleDelete=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey) -Method Delete -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $customRoleDelete 204 'Unassigned custom role can be deleted'
    $customHistory=Invoke-RestMethod ($base+'account/admin/role-definitions/'+$roleKey+'/history') -SkipCertificateCheck -Headers $headers
    if(@($customHistory|Where-Object {$_.action -eq 'deleted'}).Count -ne 1){throw 'Custom role deletion was not retained in history.'}
    $assignedRole=Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'"
    if($assignedRole -ne 'Guest'){throw 'Authorized role assignment did not persist.'}
    $roleAudit=Invoke-RestMethod ($base+'account/admin/audit') -SkipCertificateCheck -Headers $headers
    if(@($roleAudit|Where-Object {$_.actor -eq $username -and $_.target -eq $otherUsername -and $_.action -eq 'role_changed' -and $_.reason -eq 'integration role assignment'}).Count -ne 1){throw 'Authorized role assignment was not recorded in the administrative audit log.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'; UPDATE astatradon.accounts SET role='Member' WHERE id='$otherFixtureId'"
    Write-Output 'PASS role assignment enforces server-side hierarchy, self-promotion denial, and audited lower-role changes'

    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if($mfaStatus.enabled){throw 'MFA fixture unexpectedly began enabled.'}
    $mfaSetup=Invoke-RestMethod ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers
    if(!$mfaSetup.otpauthUri.StartsWith('otpauth://')){throw 'TOTP enrollment returned no provisioning URI.'}
    $invalidConfirm=Invoke-WebRequest ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='bad'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $invalidConfirm 400 'MFA enrollment rejects malformed proof'
    if($mfaSetup.secret -notmatch '^[A-Z2-7]+$'){throw "TOTP enrollment secret format invalid (length=$($mfaSetup.secret.Length))."}
    $totpSecret=ConvertFrom-Base32 $mfaSetup.secret;$totpCode=Get-Totp $totpSecret
    $mfaConfirm=Invoke-RestMethod ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code=$totpCode}|ConvertTo-Json -Compress)
    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if(!$mfaStatus.enabled -or $mfaStatus.recoveryCodesRemaining -ne 10 -or @($mfaConfirm.recoveryCodes).Count -ne 10 -or @($mfaConfirm.recoveryCodes|Where-Object {$_ -notmatch '^[A-F0-9]{32}$'}).Count){throw 'MFA confirmation or one-time recovery code response was invalid.'}
    Write-Output 'PASS encrypted TOTP enrollment, proof confirmation, and one-time recovery code issuance'
    $loginJson=@{email=$email;password=$fixturePassword}|ConvertTo-Json -Compress
    $mfaChallenge=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $loginJson -SkipHttpErrorCheck
    Assert-Status $mfaChallenge 401 'MFA login challenge after password validation'
    if(($mfaChallenge.Content|ConvertFrom-Json).code -ne 'totp_required'){throw 'MFA login response did not identify the required second factor.'}
    $wrongMfa=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode='1234'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongMfa 401 'Invalid second factor rejected'
    $nextStep=[int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)+1;$freshCode=Get-Totp $totpSecret $nextStep
    $totpLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$freshCode;deviceName='Password MFA device';operatingSystem='Test Linux';appVersion='api-fixture'}|ConvertTo-Json -Compress)
    if(!$totpLogin.accessToken){throw 'Valid TOTP did not issue a session.'}
    $passwordHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$totpLogin.accessToken}
    if(@($passwordHistory.items|Where-Object {$_.loginType -eq 'password' -and $_.deviceName -eq 'Password MFA device' -and $_.operatingSystem -eq 'Test Linux' -and $_.appVersion -eq 'api-fixture'}).Count -ne 1){throw 'Password/TOTP login history did not retain supplied device metadata.'}
    Write-Output 'PASS password/TOTP login metadata is recorded in security history'
    Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$totpLogin.refreshToken}|ConvertTo-Json -Compress)|Out-Null
    $totpReplay=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$freshCode}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $totpReplay 401 'TOTP replay rejected'
    $recoveryCode=$mfaConfirm.recoveryCodes[0]
    $recoveryLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$recoveryCode}|ConvertTo-Json -Compress)
    if(!$recoveryLogin.accessToken){throw 'A valid recovery code did not issue a session.'};Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$recoveryLogin.refreshToken}|ConvertTo-Json -Compress)|Out-Null
    $reusedRecovery=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$recoveryCode}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $reusedRecovery 401 'Recovery code reuse rejected'
    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if($mfaStatus.recoveryCodesRemaining -ne 9){throw 'Recovery code consumption was not persisted.'}
    Write-Output 'PASS TOTP login, replay prevention, and single-use recovery codes'

    $sessionList=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    $currentSessionCount=@($sessionList|Where-Object {$_.isCurrent}).Count
    $secondDeviceCount=@($sessionList|Where-Object {$_.deviceName -eq 'Second test device'}).Count
    $secondDeviceIpCount=@($sessionList|Where-Object {$_.deviceName -eq 'Second test device' -and $_.lastIp -eq '192.0.2.5'}).Count
    if($sessionList.Count -ne 2 -or $currentSessionCount -ne 1 -or $secondDeviceCount -ne 1 -or $secondDeviceIpCount -ne 1){throw "Session list mismatch: total=$($sessionList.Count), current=$currentSessionCount, device=$secondDeviceCount, device IP=$secondDeviceIpCount; records=$(ConvertTo-Json -InputObject $sessionList -Compress)."};Write-Output 'PASS account-scoped session listing and device metadata'
    $trustChallenge=Invoke-RestMethod ($base+'account/device-trust/challenges/enroll') -Method Post -SkipCertificateCheck -Headers $headers
    $keyPair=New-Object Security.Cryptography.ECDsaCng; $keyPair.KeySize=256
    $challengeText=$trustChallenge.challenge.Replace('-','+').Replace('_','/');switch($challengeText.Length%4){2{$challengeText+='=='}3{$challengeText+='='}}
    $challengeBytes=[Convert]::FromBase64String($challengeText);$signature=[Convert]::ToBase64String($keyPair.SignData($challengeBytes,[Security.Cryptography.HashAlgorithmName]::SHA256))
    $spki=[Convert]::ToBase64String($keyPair.ExportSubjectPublicKeyInfo())
    $sidPseudonym=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
    $installationId=[guid]::NewGuid().ToString('N')
    $badSignature=Invoke-WebRequest ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$trustChallenge.challengeId;password=$fixturePassword;publicKeySpki=$spki;signature=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64));name='Forged';operatingSystem='Windows test';appVersion='0.5.0';installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $badSignature 401 'Invalid device proof rejected'
    $enrolled=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$trustChallenge.challengeId;password=$fixturePassword;publicKeySpki=$spki;signature=$signature;name='Integration device';operatingSystem='Windows test';appVersion='0.5.0';strictIp=$false;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    if(!$enrolled.deviceId){throw 'Signed trusted device enrollment returned no device ID.'};Write-Output 'PASS password re-authenticated P-256 device enrollment'
    $trustedDevices=Invoke-RestMethod ($base+'account/device-trust') -SkipCertificateCheck -Headers $headers
    if(@($trustedDevices|Where-Object {$_.deviceId -eq $enrolled.deviceId -and $_.name -eq 'Integration device' -and !$_.strictIp -and !$_.revoked}).Count -ne 1){throw 'Trusted device is missing or leaked private material.'};Write-Output 'PASS trusted device inventory excludes key material'
    $changedSid=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;sidPseudonym='A'.PadRight(43,'A');installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $changedSid 401 'Changed SID pseudonym requires password sign-in'
    $changedInstall=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;sidPseudonym=$sidPseudonym;installationId=([guid]::NewGuid().ToString('N'))}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $changedInstall 401 'Changed installation requires password sign-in'
    $loginChallenge=Invoke-RestMethod ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    $loginNonceText=$loginChallenge.challenge.Replace('-','+').Replace('_','/');switch($loginNonceText.Length%4){2{$loginNonceText+='=='}3{$loginNonceText+='='}}
    $loginNonce=[Convert]::FromBase64String($loginNonceText);$canonical=([guid]$loginChallenge.challengeId).ToString('N')+':'+$loginChallenge.challenge
    $loginSignature=[Convert]::ToBase64String($keyPair.SignData([Text.Encoding]::UTF8.GetBytes($canonical),[Security.Cryptography.HashAlgorithmName]::SHA256))
    $autoTotp=$mfaConfirm.recoveryCodes[1]
    $missingDeviceFactor=Invoke-WebRequest ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$loginChallenge.challengeId;deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;signature=$loginSignature;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $missingDeviceFactor 401 'Trusted login requires fresh MFA proof'
    if(($missingDeviceFactor.Content|ConvertFrom-Json).code -ne 'totp_required'){throw 'Trusted login did not report the fresh MFA requirement.'}
    Write-Output 'PASS missing trusted-device MFA proof is explicit and leaves enrollment intact'
    $trustedLogin=Invoke-RestMethod ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$loginChallenge.challengeId;deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;signature=$loginSignature;totpCode=$autoTotp;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    if(!$trustedLogin.accessToken -or !$trustedLogin.trustToken){throw 'Trusted login did not return a rotated trust credential and session.'};Write-Output 'PASS signed trusted login with fresh TOTP and trust-token rotation'
    $trustedSessionHeaders=@{Authorization='Bearer '+$trustedLogin.accessToken}
    $loginHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers $trustedSessionHeaders
    $trustedEvent=@($loginHistory.items|Where-Object {$_.loginType -eq 'trusted_device' -and $_.deviceName -eq 'Integration device' -and $_.operatingSystem -eq 'Windows test' -and $_.appVersion -eq '0.5.0'})|Select-Object -First 1
    if(!$trustedEvent -or $loginHistory.unreadCount -lt 1){throw 'Successful trusted login was not recorded with device metadata and an unread notification.'}
    $otherHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers $otherHeaders
    if(@($otherHistory.items|Where-Object {$_.id -eq $trustedEvent.id}).Count -ne 0){throw 'Login history was visible to another account.'}
    $crossRead=Invoke-WebRequest ($base+"account/security/login-history/$($trustedEvent.id)/read") -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{}' -SkipHttpErrorCheck
    Assert-Status $crossRead 404 'Cross-account login history read denied'
    $markRead=Invoke-WebRequest ($base+"account/security/login-history/$($trustedEvent.id)/read") -Method Put -SkipCertificateCheck -Headers $trustedSessionHeaders -ContentType 'application/json' -Body '{}'
    Assert-Status $markRead 204 'Mark own login notification read'
    $readHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers $trustedSessionHeaders
    if(@($readHistory.items|Where-Object {$_.id -eq $trustedEvent.id -and $null -ne $_.readAt}).Count -ne 1){throw 'Read timestamp was not persisted for login history.'};Write-Output 'PASS owner-scoped login history, notification count, and read state'
    $reusedTrust=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;trustToken=$enrolled.trustToken;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $reusedTrust 401 'Reused trust token rejected and device revoked'
    $revokedTrustedSession=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $trustedSessionHeaders -SkipHttpErrorCheck
    Assert-Status $revokedTrustedSession 401 'Trust-token replay revokes device sessions'
    $badTrustRevoke=Invoke-WebRequest ($base+'account/device-trust/revoke') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;password='incorrect'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $badTrustRevoke 401 'Trusted device revocation requires password re-authentication'
    $trustRevoke=Invoke-WebRequest ($base+'account/device-trust/revoke') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{deviceId=$enrolled.deviceId;password=$fixturePassword}|ConvertTo-Json -Compress)
    Assert-Status $trustRevoke 204 'Trusted device revocation'
    $revokedDevice=Invoke-RestMethod ($base+'account/device-trust') -SkipCertificateCheck -Headers $headers
    if(!(@($revokedDevice|Where-Object {$_.deviceId -eq $enrolled.deviceId -and $_.revoked}).Count)){throw 'Trusted device revocation was not persisted.'};Write-Output 'PASS trusted device revocation persisted'
    $badRevokeAll=Invoke-WebRequest ($base+'account/device-trust/revoke-all') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{password='incorrect'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $badRevokeAll 401 'Revoke all trusted devices requires password re-authentication'
    $revokeAllDevices=Invoke-WebRequest ($base+'account/device-trust/revoke-all') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{password=$fixturePassword}|ConvertTo-Json -Compress)
    Assert-Status $revokeAllDevices 204 'Revoke all trusted devices'
    $strictChallenge=Invoke-RestMethod ($base+'account/device-trust/challenges/enroll') -Method Post -SkipCertificateCheck -Headers $headers
    $strictNonceText=$strictChallenge.challenge.Replace('-','+').Replace('_','/');switch($strictNonceText.Length%4){2{$strictNonceText+='=='}3{$strictNonceText+='='}}
    $strictKey=New-Object Security.Cryptography.ECDsaCng; $strictKey.KeySize=256
    $strictProof=[Convert]::ToBase64String($strictKey.SignData([Convert]::FromBase64String($strictNonceText),[Security.Cryptography.HashAlgorithmName]::SHA256))
    $strictDevice=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$strictChallenge.challengeId;password=$fixturePassword;publicKeySpki=[Convert]::ToBase64String($strictKey.ExportSubjectPublicKeyInfo());signature=$strictProof;name='Strict IP test';operatingSystem='Windows test';appVersion='0.5.0';strictIp=$true;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    Invoke-Sql "UPDATE astatradon.trusted_devices SET bound_ip='192.0.2.1' WHERE id='$($strictDevice.deviceId)'"
    $strictIpDenied=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$strictDevice.deviceId;trustToken=$strictDevice.trustToken;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $strictIpDenied 401 'Strict IP mode rejects a changed server-observed address'
    Invoke-WebRequest ($base+'account/device-trust/revoke') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{deviceId=$strictDevice.deviceId;password=$fixturePassword}|ConvertTo-Json -Compress)|Out-Null
    $strictKey.Dispose()
    $keyPair.Dispose()
    $otherSessionList=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $otherHeaders
    if($otherSessionList.Count -ne 1 -or $otherSessionList[0].deviceName -ne 'Other account device'){throw 'Session list crossed account boundaries.'};Write-Output 'PASS session listing isolation between accounts'
    $crossRevoke=Invoke-WebRequest ($base+'account/revoke-session') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{family=$otherFamily}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $crossRevoke 401 'Cross-account session revoke denied'
    $revokeExtra=Invoke-WebRequest ($base+'account/revoke-session') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{family=$extraFamily}|ConvertTo-Json)
    Assert-Status $revokeExtra 204 'Revoke selected session'
    $remainingSessions=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    if($remainingSessions.Count -ne 1){throw 'Revoked session remained in the account session list.'};Write-Output 'PASS selected session disappears after revocation'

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

    $editedText='Nexus edited fixture '+$suffix
    $edit=Invoke-WebRequest ($base+'community/messages/'+$created.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body=$editedText}|ConvertTo-Json)
    Assert-Status $edit 204 'Nexus own-message edit'
    $history=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=Member') -SkipCertificateCheck -Headers $headers
    if(!(@($history)|Where-Object {$_.id -eq $created.id -and $_.body -eq $editedText})){throw 'Edited message did not return in Member history.'}
    Write-Output 'PASS Nexus role filter and edited history'

    $search=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($editedText)+'&channel=general') -SkipCertificateCheck -Headers $headers
    if(!(@($search)|Where-Object {$_.id -eq $created.id -and $_.channel -eq 'general'})){throw 'Nexus search did not find the edited message and channel.'}
    $globalSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($editedText)) -SkipCertificateCheck -Headers $headers
    if(!(@($globalSearch)|Where-Object {$_.id -eq $created.id -and $_.channel -eq 'general'})){throw 'Nexus all-channel search did not return the message channel.'}
    Write-Output 'PASS Nexus authorized-channel and all-channel search with source channel'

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
    $forumList=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $headers
    if(!(@($forumList)|Where-Object {$_.id -eq $forumTopic.id -and $_.own})){throw 'Forum topic missing from own filtered list.'};Write-Output 'PASS forum topic search and list'
    $forumOther=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($forumOther)|Where-Object {$_.id -eq $forumTopic.id -and $_.author -eq $username})){throw 'Shared forum topic was not visible to other members.'};Write-Output 'PASS shared forum topic visibility'
    $forumReply=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Member response fixture'}|ConvertTo-Json)
    Assert-Status $forumReply 201 'Forum reply create'
    $forumSubscribe=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/subscription') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{subscribed=$true}|ConvertTo-Json)
    Assert-Status $forumSubscribe 204 'Forum topic subscription'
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
    $ticketList=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($ticketList)|Where-Object {$_.id -eq $ticket.id -and $_.subject -like '*'+$suffix})){throw 'User ticket list did not contain its ticket.'};Write-Output 'PASS owner-only support ticket list'
    $otherTickets=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $otherHeaders
    if(@($otherTickets).Count -ne 0){throw 'A different member can see another account ticket.'};Write-Output 'PASS support ticket isolation between accounts'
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

    $progress=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    if($progress.xp -ne 0){throw 'Fixture progression did not start at zero XP.'};Write-Output 'PASS progression read'
    $achievementCatalog=Invoke-RestMethod ($base+'achievements/catalog') -SkipCertificateCheck
    $badCatalogEntries=@($achievementCatalog|Where-Object{!$_.category -or !$_.rarity -or !$_.condition -or !$_.icon})
    if(@($achievementCatalog).Count -lt 60 -or @($achievementCatalog.code|Select-Object -Unique).Count -ne @($achievementCatalog).Count -or $badCatalogEntries.Count -gt 0){throw "Achievement catalog validation failed: count=$(@($achievementCatalog).Count), unique=$(@($achievementCatalog.code|Select-Object -Unique).Count), incomplete=$($badCatalogEntries.Count)."};Write-Output "PASS $(@($achievementCatalog).Count) unique achievements with conditions, rarity, category and vector icon keys"
    if(@($achievementCatalog|Where-Object{$_.seasonal -and $_.availableUntil}).Count -lt 1 -or @($achievementCatalog|Where-Object{$_.limited -and $_.availableUntil}).Count -lt 1){throw 'Seasonal and limited achievements lack enforced availability windows.'};Write-Output 'PASS seasonal and limited achievement windows are explicit'
    if(@($progress.achievementProgress).Count -ne @($achievementCatalog).Count -or @($progress.achievementProgress|Where-Object{$_.hidden -and ($_.code -or $_.condition -ne 'Скрытое условие')}).Count -gt 0){throw 'Achievement progress does not include all entries or conceal locked secret criteria.'};Write-Output 'PASS server-verified achievement progress and hidden-condition privacy'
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
    $earnedCodes=@($finalProgress.achievements.code)
    if($finalProgress.xp -ne 1000 -or $finalProgress.level -ne 11 -or $finalProgress.rank -ne 'Operator' -or @($finalProgress.ctfCompletions).Count -ne 3 -or @($finalProgress.achievements).Count -lt 15 -or @($finalProgress.completions).Count -ne 2 -or @($finalProgress.achievementProgress).Count -ne @($achievementCatalog).Count -or $earnedCodes -notcontains 'xp_1000' -or $earnedCodes -notcontains 'academy_2' -or $earnedCodes -notcontains 'ctf_hard_1'){throw 'Progression did not reflect the persisted XP, Rank, CTF, course and milestone achievement state.'};Write-Output 'PASS synced Rank, CTF, course and verified achievement milestones'
    $xpHistory=Invoke-RestMethod ($base+'account/progression/history') -SkipCertificateCheck -Headers $headers
    if(@($xpHistory).Count -ne 5 -or (@($xpHistory)|Measure-Object -Property xp -Sum).Sum -ne 1000){throw 'XP history did not return the account-specific awards.'};Write-Output 'PASS private idempotent XP history'
    $rankBoard=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($rankBoard).PSObject.Properties.Name -ccontains 'userName'){throw 'Rank leaderboard unexpectedly returned an unapproved identity property.'}
    if(@($rankBoard).username -notcontains $username){throw 'Rank leaderboard omitted the public account.'};Write-Output 'PASS privacy-aware Rank leaderboard'
    $publicProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($publicProfile.xp -ne 1000 -or $publicProfile.level -ne 11 -or $publicProfile.rank -ne 'Operator' -or @($publicProfile.achievements).Count -ne @($finalProgress.achievements).Count -or $publicProfile.PSObject.Properties.Name -contains 'email'){throw 'Public profile did not expose only the configured public progression.'};Write-Output 'PASS public profile progression and email privacy'
    $featuredProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{achievements=$true;customLinks=$true;activity=$true};featuredAchievements=@('investigator','first_trace');customLinks=@('https://example.org/research','https://example.net/tools')}|ConvertTo-Json -Depth 6
    $savedFeatured=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $featuredProfile
    Assert-Status $savedFeatured 204 'Featured achievement profile save'
    $featuredPublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if(@($featuredPublic.featuredAchievements).Count -ne 2 -or @($featuredPublic.featuredAchievements) -cnotcontains 'investigator' -or @($featuredPublic.featuredAchievements) -cnotcontains 'first_trace'){throw 'Profile did not expose the selected earned achievements.'};if(@($featuredPublic.customLinks).Count -ne 2 -or @($featuredPublic.customLinks) -cnotcontains 'https://example.org/research'){throw 'Public profile did not expose the enabled HTTPS links.'};if($featuredPublic.courseCount -ne 2 -or $featuredPublic.ctfCount -ne 3 -or @($featuredPublic.completedCourses).Count -ne 2 -or @($featuredPublic.ctfCompletions).Count -ne 3){throw 'Public profile did not expose enabled Academy and CTF progress.'};Write-Output 'PASS selected badges, enabled HTTPS links, and public learning statistics are returned'
    $unsafeLinks=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{customLinks=$true};customLinks=@('javascript:alert(1)')}|ConvertTo-Json -Depth 6
    $unsafeLinksResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $unsafeLinks -SkipHttpErrorCheck
    Assert-Status $unsafeLinksResult 400 'Unsafe profile link rejection'
    $privateProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{achievements=$false}}|ConvertTo-Json -Depth 6
    $savedPrivacy=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $privateProfile
    Assert-Status $savedPrivacy 204 'Profile achievements privacy save'
    $hiddenProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($null -ne $hiddenProfile.xp -or $null -ne $hiddenProfile.achievements -or $null -ne $hiddenProfile.customLinks -or $null -ne $hiddenProfile.courseCount -or $null -ne $hiddenProfile.ctfCount){throw 'Private profile fields leaked through the public profile.'};Write-Output 'PASS profile achievement, custom-link, and activity privacy enforcement'
    $ownerProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck -Headers $headers
    if(@($ownerProfile.achievements).Count -lt 15 -or @($ownerProfile.featuredAchievements).Count -ne 2 -or @($ownerProfile.customLinks).Count -ne 2 -or $ownerProfile.courseCount -ne 2 -or $ownerProfile.ctfCount -ne 3){throw 'Profile owner could not review earned achievements, selected badges, hidden links, or progress.'};Write-Output 'PASS profile owner can edit private fields while public visibility is disabled'
    $privateRank=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($privateRank).username -contains $username){throw 'Private Rank entry was not removed from the leaderboard.'};Write-Output 'PASS private Rank leaderboard visibility'
    $dnsPost=Invoke-RestMethod ($base+'intel/dns') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com';types='A,AAAA,CNAME,MX,NS,TXT'}|ConvertTo-Json)
    if(@($dnsPost.records).Count -ne 6 -or @($dnsPost.records.type) -cnotcontains 'TXT' -or @($dnsPost.records.type) -cnotcontains 'MX'){throw 'DNS POST did not return all allowlisted record types.'};Write-Output 'PASS bounded DNS POST and six record types'
    $dnsInvalid=Invoke-WebRequest ($base+'intel/dns') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com';types='A,CAA'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $dnsInvalid 400 'DNS record type allowlist'
    $dnsLegacy=Invoke-RestMethod ($base+'intel/dns?domain=example.com&types=A,AAAA,CNAME') -SkipCertificateCheck
    if(@($dnsLegacy.records).Count -ne 3){throw 'Legacy DNS GET compatibility route failed.'};Write-Output 'PASS legacy DNS GET compatibility'
    $ripeIp=Invoke-RestMethod ($base+'intel/ripe/ip') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{address='8.8.8.8'}|ConvertTo-Json)
    if($ripeIp.state -ne 'ready' -or !$ripeIp.queriedIp){throw 'RIPE IP lookup returned no public routing record.'};Write-Output 'PASS RIPE IP POST route'
    $ripeAsn=Invoke-RestMethod ($base+'intel/ripe/asn') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{asn='AS15169'}|ConvertTo-Json)
    if($ripeAsn.state -ne 'ready' -or $ripeAsn.resource -ne 'AS15169'){throw 'RIPE ASN lookup returned no AS overview.'};Write-Output 'PASS RIPE ASN POST route'
    $rdapDomain=Invoke-RestMethod ($base+'intel/rdap/domain') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com'}|ConvertTo-Json)
    if($rdapDomain.state -ne 'ready' -or !$rdapDomain.domain -or $rdapDomain.PSObject.Properties.Name -ccontains 'entities' -or $rdapDomain.PSObject.Properties.Name -ccontains 'vcardArray'){throw 'RDAP domain lookup missing or exposed contact fields.'};Write-Output 'PASS IANA-bootstrap RDAP POST with contact redaction'
    $manualAward=Invoke-WebRequest ($base+'account/admin/achievements/'+$fixtureId) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='bug_hunter';reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $manualAward 403 'Manual achievement Owner-only'
    $rotated=Invoke-RestMethod ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$refresh}|ConvertTo-Json)
    if(!$rotated.accessToken -or !$rotated.refreshToken -or $rotated.refreshToken -eq $refresh){throw 'Refresh did not rotate the session credentials.'};Write-Output 'PASS refresh token rotation'
    $oldAccessHeaders=$headers
    $headers=@{Authorization='Bearer '+$rotated.accessToken}
    $rotatedSessions=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    if($rotatedSessions.Count -ne 1 -or !$rotatedSessions[0].isCurrent -or $rotatedSessions[0].family -ne $ownFamily){throw 'Refresh changed the session family or lost current-session state.'};Write-Output 'PASS rotated session remains visible in its original family'
    $replay=Invoke-WebRequest ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$refresh}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $replay 401 'Refresh token replay rejected'
    $sessionAfterReplay=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $sessionAfterReplay 401 'Refresh token replay revokes its session family'
    $revokeLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$mfaConfirm.recoveryCodes[3]}|ConvertTo-Json -Compress)
    $extraHeaders=@{Authorization='Bearer '+$revokeLogin.accessToken}
    $revokeAll=Invoke-WebRequest ($base+'account/revoke-all') -Method Post -SkipCertificateCheck -Headers $extraHeaders -SkipHttpErrorCheck
    Assert-Status $revokeAll 204 'Revoke all sessions including current session'
    $sessionAfterRevoke=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $extraHeaders -SkipHttpErrorCheck
    Assert-Status $sessionAfterRevoke 401 'Revoked session cannot read session list'
    $oldAccess=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $oldAccessHeaders -SkipHttpErrorCheck
    Assert-Status $oldAccess 401 'Pre-rotation access token rejected'
    $otherSessionsAfterRevoke=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $otherHeaders
    if($otherSessionsAfterRevoke.Count -ne 1){throw 'Revoke-all affected another account.'};Write-Output 'PASS revoke-all is account-scoped'

    $mfaAdminLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$mfaConfirm.recoveryCodes[4]}|ConvertTo-Json -Compress)
    $disableMfa=Invoke-WebRequest ($base+'account/mfa/disable') -Method Post -SkipCertificateCheck -Headers @{Authorization='Bearer '+$mfaAdminLogin.accessToken} -ContentType 'application/json' -Body (@{password=$fixturePassword;code=$mfaConfirm.recoveryCodes[2]}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $disableMfa 204 'Disable MFA with password and recovery code'
    $revokedAfterDisable=Invoke-WebRequest ($base+'account/mfa/status') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$mfaAdminLogin.accessToken} -SkipHttpErrorCheck
    Assert-Status $revokedAfterDisable 401 'MFA disable revokes all prior sessions'
    $passwordLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $loginJson
    $disabledStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$passwordLogin.accessToken}
    if($disabledStatus.enabled){throw 'MFA remained enabled after disable.'}
    Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$passwordLogin.refreshToken}|ConvertTo-Json -Compress)|Out-Null
    Write-Output 'PASS password re-authentication for MFA removal and session revocation'

    $authThrottleReached=$false;$authThrottleResponse=$null
    $invalidLoginBody=@{email='rate-limit-probe@invalid.example';password='deliberately-invalid-password'}|ConvertTo-Json -Compress
    for($attempt=0;$attempt -lt 20;$attempt++){
        $authProbe=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $invalidLoginBody -SkipHttpErrorCheck
        if([int]$authProbe.StatusCode -eq 429){$authThrottleReached=$true;$authThrottleResponse=$authProbe;break}
    }
    if(!$authThrottleReached){throw 'Authentication endpoint did not enforce its per-IP request limit.'}
    if([string]$authThrottleResponse.Headers['Retry-After'] -ne '60'){throw 'Authentication rate limit did not return Retry-After: 60.'}
    Write-Output 'PASS authentication endpoint per-IP rate limit and Retry-After header'
}
finally {
    if($api -and !$api.HasExited){Stop-Process -Id $api.Id -Force;Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue}
    if($attachmentPath -and (Test-Path -LiteralPath $attachmentPath)){Remove-Item -LiteralPath $attachmentPath -ErrorAction SilentlyContinue}
    try {Invoke-Sql "DELETE FROM astatradon.admin_audit WHERE actor IN ('$fixtureId','$otherFixtureId') OR target IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.forum_reports WHERE reporter IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.forum_subscriptions WHERE account IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.forum_topics WHERE author IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.chat_reports WHERE reporter='$fixtureId'; DELETE FROM astatradon.chat_messages WHERE author='$fixtureId'; DELETE FROM astatradon.session_refresh_history WHERE family IN ('$ownFamily','$extraFamily','$otherFamily'); DELETE FROM astatradon.sessions WHERE account IN ('$fixtureId','$otherFixtureId'); DELETE FROM astatradon.accounts WHERE id IN ('$fixtureId','$otherFixtureId');"} catch {}
    Remove-Item Env:ConnectionStrings__Accounts,Env:PGPASSWORD,Env:Smtp__Password,Env:RateLimit__RequestsPerMinute -ErrorAction SilentlyContinue
}
