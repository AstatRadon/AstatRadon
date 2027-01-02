param([int]$Port=17043,[int]$PgPort=55432,[string]$ServicesPath='',[string]$PgDataDirectory='',[string]$ServerDll='',[switch]$ExternalPostgres)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$services=if([string]::IsNullOrWhiteSpace($ServicesPath)){Join-Path $root '.tools/services'}else{[IO.Path]::GetFullPath($ServicesPath)}
$pgData=if([string]::IsNullOrWhiteSpace($PgDataDirectory)){Join-Path $services 'devdata'}else{[IO.Path]::GetFullPath($PgDataDirectory)}
$password=if(-not [string]::IsNullOrWhiteSpace($env:ASTAT_TEST_DATABASE_PASSWORD)){$env:ASTAT_TEST_DATABASE_PASSWORD}else{(Import-Clixml (Join-Path $services 'local-pg.xml')).GetNetworkCredential().Password}
$env:PGPASSWORD=$password
$env:PGCLIENTENCODING='UTF8'
$psql=Join-Path $services 'pgsql/bin/psql.exe'
if(!(Test-Path -LiteralPath $psql)){$psqlCommand=Get-Command psql.exe -ErrorAction SilentlyContinue;if(!$psqlCommand){$psqlCommand=Get-Command psql -ErrorAction Stop};$psql=$psqlCommand.Source}
$serverDll=if([string]::IsNullOrWhiteSpace($ServerDll)){Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'}else{[IO.Path]::GetFullPath($ServerDll)}
$dotnetCommand=Get-Command dotnet.exe -ErrorAction SilentlyContinue;if(!$dotnetCommand){$dotnetCommand=Get-Command dotnet -ErrorAction Stop}
$connection="Host=127.0.0.1;Port=$PgPort;Database=postgres;Username=astat_dev;Password=$password"
$env:ConnectionStrings__Accounts=$connection
$env:ASPNETCORE_URLS="https://127.0.0.1:$Port"
$env:PublicOrigin=$env:ASPNETCORE_URLS
$env:ASPNETCORE_ENVIRONMENT='Development'
$env:Smtp__Host='127.0.0.1';$env:Smtp__Port='11025';$env:Smtp__From='AstatRadon <test@localhost.test>'
$env:Smtp__Username='';$env:Smtp__Password=''
$env:Security__TotpEncryptionKey=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$blackVaultKeyA=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$blackVaultKeyB=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$env:Security__BlackVault__ActiveKeyId='key-b'
Set-Item -Path 'Env:Security__BlackVault__Keys__key-a' -Value $blackVaultKeyA
Set-Item -Path 'Env:Security__BlackVault__Keys__key-b' -Value $blackVaultKeyB
$env:RateLimit__RequestsPerMinute='1200'
$env:AuthenticationRateLimit__RequestsPerMinute='60'
$api=$null;$oversizedClient=$null;$oversizedRequest=$null;$oversizedHttpResponse=$null;$roleKey=$null;$releaseFixtureIds=[System.Collections.Generic.List[long]]::new();$fixtureId=[guid]::NewGuid().ToString();$otherFixtureId=[guid]::NewGuid().ToString();$outsiderFixtureId=[guid]::NewGuid().ToString();$legacyAnalystId=[guid]::NewGuid().ToString()
$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$username='nexustest_'+$suffix;$email=$username+'@example.test';$otherUsername='nexusother_'+$suffix;$otherEmail=$otherUsername+'@example.test';$outsiderUsername='nexusoutsider_'+$suffix;$outsiderEmail=$outsiderUsername+'@example.test'
$dotnetDirectory=Split-Path $dotnetCommand.Source
$aspRuntimeRoot=Join-Path $dotnetDirectory 'shared/Microsoft.AspNetCore.App'
if(!(Test-Path -LiteralPath $aspRuntimeRoot)){$runtimeLine=& $dotnetCommand.Source --list-runtimes|Where-Object {$_ -like 'Microsoft.AspNetCore.App *'}|Select-Object -Last 1;$runtimeMatch=[regex]::Match([string]$runtimeLine,'Microsoft\.AspNetCore\.App ([^ ]+) \[(.+)\]');if(!$runtimeMatch.Success){throw 'Could not locate the ASP.NET Core runtime for the integration test.'};$aspRuntime=Join-Path $runtimeMatch.Groups[2].Value $runtimeMatch.Groups[1].Value}else{$aspRuntime=(Get-ChildItem $aspRuntimeRoot -Directory|Sort-Object Name -Descending|Select-Object -First 1).FullName}
[void][Reflection.Assembly]::LoadFrom((Join-Path $aspRuntime 'Microsoft.Extensions.Identity.Core.dll'))
$fixturePassword='TestPassword-'+$suffix+'!';$fixtureHasher=[Microsoft.AspNetCore.Identity.PasswordHasher[string]]::new();$fixturePasswordHash=$fixtureHasher.HashPassword($email,$fixturePassword)
$rng=[Security.Cryptography.RandomNumberGenerator]::Create()
$accessBytes=New-Object byte[] 32;$refreshBytes=New-Object byte[] 32;$otherAccessBytes=New-Object byte[] 32;$otherRefreshBytes=New-Object byte[] 32
$rng.GetBytes($accessBytes);$rng.GetBytes($refreshBytes);$rng.GetBytes($otherAccessBytes);$rng.GetBytes($otherRefreshBytes);$rng.Dispose()
$access=[Convert]::ToBase64String($accessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$refresh=[Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherAccess=[Convert]::ToBase64String($otherAccessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$otherRefresh=[Convert]::ToBase64String($otherRefreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$outsiderAccess=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$outsiderRefresh=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$extraAccess=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$extraRefresh=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$expiredAccess=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$expiredRefresh=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$expiredRefreshAccess=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$expiredRefreshToken=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
$ownFamily=[guid]::NewGuid().ToString();$extraFamily=[guid]::NewGuid().ToString();$otherFamily=[guid]::NewGuid().ToString();$outsiderFamily=[guid]::NewGuid().ToString()
$sha=[Security.Cryptography.SHA256]::Create()
$accessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($access)))).Replace('-','')
$refreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh)))).Replace('-','')
$otherAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherAccess)))).Replace('-','')
$outsiderAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($outsiderAccess)))).Replace('-','')
$outsiderRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($outsiderRefresh)))).Replace('-','')
$otherRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($otherRefresh)))).Replace('-','')
$extraAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($extraAccess)))).Replace('-','')
$extraRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($extraRefresh)))).Replace('-','')
$expiredAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($expiredAccess)))).Replace('-','')
$expiredRefreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($expiredRefresh)))).Replace('-','')
$expiredRefreshAccessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($expiredRefreshAccess)))).Replace('-','')
$expiredRefreshTokenHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($expiredRefreshToken)))).Replace('-','')
$sha.Dispose()
$fixtureCreatedBeforeMigration=$false
$seedAccountInsert="INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','$fixturePasswordHash',true);"
$seed=@"
$seedAccountInsert
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day','$ownFamily','Main test device','127.0.0.1');
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$extraAccessHash','hex'),decode('$extraRefreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day','$extraFamily','Second test device','192.0.2.5');
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$expiredAccessHash','hex'),decode('$expiredRefreshHash','hex'),'$fixtureId',now()-interval '1 minute',now()+interval '1 day',gen_random_uuid(),'Expired access test','127.0.0.1');
INSERT INTO astatradon.session_refresh_history(token_hash,family) VALUES(decode('$refreshHash','hex'),'$ownFamily');
INSERT INTO astatradon.profiles(account,visibility) VALUES('$fixtureId','{"achievements":true}'::jsonb);
INSERT INTO astatradon.forum_topics(author,category,title,body) VALUES('$fixtureId','Research','Authorization probe $suffix','Test-only forum topic for unauthenticated moderation checks.');
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$otherFixtureId','$otherUsername','$otherEmail','integration-fixture',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$otherAccessHash','hex'),decode('$otherRefreshHash','hex'),'$otherFixtureId',now()+interval '10 minutes',now()+interval '1 day','$otherFamily','Other account device','198.51.100.8');
INSERT INTO astatradon.account_login_history(account,session_family,login_type,device_name,operating_system,app_version,ip_address) VALUES('$otherFixtureId','$otherFamily','password','Other security history fixture','Windows test','0.5.0','198.51.100.8'::inet);
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$outsiderFixtureId','$outsiderUsername','$outsiderEmail','integration-fixture',true);
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$outsiderAccessHash','hex'),decode('$outsiderRefreshHash','hex'),'$outsiderFixtureId',now()+interval '10 minutes',now()+interval '1 day','$outsiderFamily','Outsider device','203.0.113.8');
"@
$tempDirectory=if($env:TEMP){$env:TEMP}elseif($env:RUNNER_TEMP){$env:RUNNER_TEMP}else{[IO.Path]::GetTempPath()}
$apiLog=Join-Path $tempDirectory 'astatradon-community-api-test.log'
$apiError=Join-Path $tempDirectory 'astatradon-community-api-test-error.log'
function Invoke-Sql([string]$Sql) {
    $sqlFile=Join-Path $tempDirectory ('astatradon-community-api-sql-'+[guid]::NewGuid().ToString('N')+'.sql')
    try {
        [IO.File]::WriteAllText($sqlFile,$Sql,[Text.UTF8Encoding]::new($false))
        & $psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -f $sqlFile | Out-Null
        if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture operation failed.'}
    } finally { Remove-Item -LiteralPath $sqlFile -Force -ErrorAction SilentlyContinue }
}
function Read-Sql([string]$Sql) {
    $sqlFile=Join-Path $tempDirectory ('astatradon-community-api-query-'+[guid]::NewGuid().ToString('N')+'.sql')
    try {
        [IO.File]::WriteAllText($sqlFile,$Sql,[Text.UTF8Encoding]::new($false))
        $result=& $psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -At -f $sqlFile
        if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture query failed.'}
        return [string]$result
    } finally { Remove-Item -LiteralPath $sqlFile -Force -ErrorAction SilentlyContinue }
}
function Add-FixtureTaskVersion([string]$Uri,[string]$Json) {
    $match=[regex]::Match($Uri,'/tasks/([0-9a-fA-F-]{36})/(?:status|dependencies)')
    if(!$match.Success){throw 'Task version fixture requires a task URI.'}
    $task=$match.Groups[1].Value
    $version=Read-Sql "SELECT replace(to_char(updated_at AT TIME ZONE 'UTC','YYYY-MM-DD HH24:MI:SS.US'),' ','T') || 'Z' FROM astatradon.black_ops_operation_tasks WHERE id='$task'"
    if(!$version){$version='2026-01-01T00:00:00Z'}
    $body=ConvertFrom-Json -InputObject $Json -AsHashtable
    $body['expectedUpdatedAt']=$version
    return ConvertTo-Json -InputObject $body -Depth 20 -Compress
}

function New-OperationStatusBody([string]$Status,[string]$Reason,[string]$Version = '') {
    if (!$Version) {
        $Version=Read-Sql "SELECT replace(to_char(updated_at AT TIME ZONE 'UTC','YYYY-MM-DD HH24:MI:SS.US'),' ','T') || 'Z' FROM astatradon.black_ops_operations WHERE id='$operationId'"
    }
    return @{status=$Status;reason=$Reason;expectedUpdatedAt=$Version}|ConvertTo-Json -Compress
}

function Assert-Status($Response,[int]$Expected,[string]$Name) {
    if([int]$Response.StatusCode -ne $Expected){throw "$Name returned HTTP $($Response.StatusCode), expected $Expected."}
    Write-Output "PASS $Name ($Expected)"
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
function Test-PublicIntelGetEndpoint([string]$Route,[scriptblock]$Validate,[string]$Name) {
    $response=Invoke-WebRequest ($base+$Route) -SkipCertificateCheck -SkipHttpErrorCheck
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
function Start-TestApi {
    $startArgs=if($IsWindows){@('"'+$serverDll+'"')}else{@($serverDll)}
    $startParameters=@{FilePath=$dotnetCommand.Source;ArgumentList=$startArgs;WorkingDirectory=(Join-Path $root 'src/AstatRadon.Server');PassThru=$true;RedirectStandardOutput=$apiLog;RedirectStandardError=$apiError}
    if($IsWindows){$startParameters.WindowStyle='Hidden'}
    $process=Start-Process @startParameters
    $ready=$false
    for($i=0;$i -lt 20;$i++) {
        try {$health=Invoke-RestMethod ($base+'health') -SkipCertificateCheck -TimeoutSec 2;if($health.status -eq 'ready'){$ready=$true;break}} catch {}
        if($process.HasExited){break}
        Start-Sleep -Milliseconds 300
    }
    if(!$ready){
        if(!$process.HasExited){$process.Kill();$process.WaitForExit()}
        throw 'Source API did not become ready on its loopback test port.'
    }
    return $process
}
function Stop-TestApi($process) {
    if($null -ne $process -and !$process.HasExited){$process.Kill();$process.WaitForExit()}
}
try {
    if(!(Test-Path $serverDll)){throw 'Build the Release solution before running this integration check.'}
    if(-not $ExternalPostgres){
        $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe'
        & $pg -D $pgData status *> $null
        if($LASTEXITCODE -ne 0){throw 'The isolated local PostgreSQL test service is not running.'}
    }elseif($PgPort -lt 1 -or $PgPort -gt 65535){throw 'External PostgreSQL requires a valid test port.'}
    $ctfTableBefore=Read-Sql "SELECT count(*) FROM information_schema.tables WHERE table_schema='astatradon' AND table_name='academy_ctf_completions'"
    $ctfRowStateSql="SELECT count(*)::text||':'||md5(COALESCE(string_agg(account::text||'|'||challenge||'|'||difficulty||'|'||score::text||'|'||completed_at::text,E'\n' ORDER BY account,challenge),'')) FROM astatradon.academy_ctf_completions"
    if($ctfTableBefore -eq '1'){
        Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','$fixturePasswordHash',true); INSERT INTO astatradon.academy_ctf_completions(account,challenge,difficulty,score) VALUES('$fixtureId','legacy-migration-preservation-probe','Easy',100)"
        $fixtureCreatedBeforeMigration=$true
        $seed=$seed.Replace($seedAccountInsert,'')
        $seedAccountInsert=''
    }
    $legacyCtfRows=if($ctfTableBefore -eq '1'){Read-Sql $ctfRowStateSql}else{$null}
    & dotnet $serverDll --migrate
    if($LASTEXITCODE -ne 0){throw 'Local test database migration failed.'}
    if($null -ne $legacyCtfRows){$ctfRowsAfter=Read-Sql $ctfRowStateSql;if($ctfRowsAfter -cne $legacyCtfRows){throw "Five-tier migration changed existing CTF completion rows ($legacyCtfRows -> $ctfRowsAfter)."};Write-Output "PASS five-tier migration preserved all existing CTF rows ($($legacyCtfRows.Split(':')[0]))"}
    if($fixtureCreatedBeforeMigration){Invoke-Sql "DELETE FROM astatradon.academy_ctf_completions WHERE account='$fixtureId' AND challenge='legacy-migration-preservation-probe'"}
    $ctfTierMarker=Read-Sql "SELECT count(*) FROM astatradon.schema_migrations WHERE version='ctf-five-tiers-v1'"
    $ctfTierConstraint=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conrelid='astatradon.academy_ctf_completions'::regclass AND conname='academy_ctf_completions_tier_score_check' AND convalidated"
    if($ctfTierMarker -ne '1' -or $ctfTierConstraint -ne '1'){throw 'Five-tier CTF migration marker or validated tier/XP database constraint is missing.'}
    Write-Output 'PASS additive five-tier CTF migration marker and validated PostgreSQL constraint'
    $releaseChannels=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conrelid='astatradon.releases'::regclass AND conname='releases_channel_check' AND pg_get_constraintdef(oid) LIKE '%Alpha%' AND pg_get_constraintdef(oid) LIKE '%Experimental%'"
    if($releaseChannels -ne '1'){throw 'Release catalog must preserve Alpha and legacy Experimental channels.'}
    Write-Output 'PASS release catalog schema accepts Alpha and preserves Experimental compatibility'
    $directTables=Read-Sql "SELECT count(*) FROM information_schema.tables WHERE table_schema='astatradon' AND table_name IN ('community_dialogs','community_direct_messages')"
    $directPairUnique=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conrelid='astatradon.community_dialogs'::regclass AND contype='u' AND convalidated"
    $directHistoryIndex=Read-Sql "SELECT count(*) FROM pg_indexes WHERE schemaname='astatradon' AND indexname IN ('community_dialogs_participant_high','community_direct_messages_history')"
    if($directTables -ne '2' -or $directPairUnique -ne '1' -or $directHistoryIndex -ne '2'){throw 'Additive Nexus direct-message schema, unique participant pair, or history indexes are missing.'}
    Write-Output 'PASS additive Nexus direct-message schema, unique dialog pairs, and history indexes'
    $builtInRoleCount=Read-Sql "SELECT count(*) FROM astatradon.platform_roles WHERE is_system"
    $professionalStatusCount=Read-Sql "SELECT count(*) FROM astatradon.professional_statuses"
    $ownerRoleSeed=Read-Sql "SELECT count(*) FROM astatradon.platform_roles WHERE role_key='Owner' AND NOT assignable AND 'ManagePlatform'=ANY(permissions)"
    $roleFk=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conname='accounts_role_fk' AND convalidated"
    $oldRoleCheck=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conname='accounts_role_check'"
    $professionalStatusFk=Read-Sql "SELECT count(*) FROM pg_constraint WHERE conname='accounts_professional_status_fk' AND convalidated"
    $supportRatingColumn=Read-Sql "SELECT count(*) FROM information_schema.columns WHERE table_schema='astatradon' AND table_name='support_tickets' AND column_name='rating' AND data_type='smallint'"
    if([int]$builtInRoleCount -lt 19 -or [int]$professionalStatusCount -lt 12 -or $professionalStatusFk -ne '1' -or $ownerRoleSeed -ne '1' -or $roleFk -ne '1' -or $oldRoleCheck -ne '0'){throw 'Role/status catalogs, protected Owner metadata, or validated account foreign keys are incomplete.'}
    Write-Output 'PASS separate administrative role and professional status catalogs with validated account foreign keys'
    if($supportRatingColumn -ne '1'){throw 'The additive support-ticket rating migration is missing or has the wrong PostgreSQL type.'}
    Write-Output 'PASS additive support-ticket satisfaction rating migration'
    Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,role) VALUES('$legacyAnalystId','legacyanalyst_$suffix','legacyanalyst_$suffix@example.test','fixture',true,'Analyst')"
    & dotnet $serverDll --migrate
    if($LASTEXITCODE -ne 0){throw 'Repeat local database migration failed.'}
    $legacyMigration=Read-Sql "SELECT role||':'||professional_status FROM astatradon.accounts WHERE id='$legacyAnalystId'"
    if($legacyMigration -ne 'Member:Analyst'){throw 'Legacy Analyst role was not migrated to a non-administrative Member role plus Analyst professional status.'}
    Invoke-Sql "DELETE FROM astatradon.professional_status_audit WHERE account_id='$legacyAnalystId'; DELETE FROM astatradon.accounts WHERE id='$legacyAnalystId'"
    Write-Output 'PASS legacy Analyst assignment migrates to Member account role plus Analyst professional status'
    Invoke-Sql $seed
    $forumTopicFixtureId=Read-Sql "SELECT id FROM astatradon.forum_topics WHERE author='$fixtureId' AND title='Authorization probe $suffix'"
    $invalidCtfProbe=@'
DO $probe$
BEGIN
    BEGIN
        INSERT INTO astatradon.academy_ctf_completions(account,challenge,difficulty,score)
        VALUES('{FIXTURE_ID}','invalid-tier-score-probe','Beginner',750);
        RAISE EXCEPTION 'Five-tier constraint accepted an invalid XP pair.';
    EXCEPTION WHEN check_violation THEN
        NULL;
    END;
END
$probe$;
'@
    $invalidCtfProbe=$invalidCtfProbe.Replace('{FIXTURE_ID}',$fixtureId)
    Invoke-Sql $invalidCtfProbe
    Write-Output 'PASS PostgreSQL rejects tier and XP mismatches'
    Invoke-Sql "INSERT INTO astatradon.news(title,summary,body,category,author) VALUES('Dispatch ownership fixture $suffix','Per-account read-state fixture','Test-only announcement body','Announcement','$fixtureId')"
    $dispatchFixtureId=Read-Sql "SELECT id FROM astatradon.news WHERE title='Dispatch ownership fixture $suffix' AND author='$fixtureId'"
    $configuredOwnerCount=Read-Sql "SELECT count(*) FROM astatradon.accounts WHERE role='Owner' AND confirmed AND deleted_at IS NULL"
    if($configuredOwnerCount -ne '0'){throw 'Owner-identity probes require an isolated database without a preconfigured Owner account.'}
    $base="https://127.0.0.1:$Port/"
    $api=Start-TestApi
    Invoke-Sql "INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_name,last_ip) VALUES(decode('$expiredRefreshAccessHash','hex'),decode('$expiredRefreshTokenHash','hex'),'$fixtureId',now()-interval '1 minute',now()-interval '1 minute',gen_random_uuid(),'Expired refresh test','127.0.0.1')"
    $confirmPage=Invoke-WebRequest ($base+'confirm') -SkipCertificateCheck
    if($confirmPage.Content -notmatch '<script\s+src="/confirm\.js"\s+defer></script>' -or $confirmPage.Content -match '<script(?:\s[^>]*)?>\s*[^<]') {throw 'Email confirmation page must use an external deferred script without inline JavaScript.'}
    $confirmScript=Invoke-WebRequest ($base+'confirm.js') -SkipCertificateCheck
    if([int]$confirmScript.StatusCode -ne 200 -or $confirmScript.Content -notmatch '/auth/confirm' -or $confirmScript.Headers['Content-Type'] -notmatch 'javascript') {throw 'Email confirmation script route is missing or invalid.'}
    if((Get-FileHash (Join-Path $root 'src/AstatRadon.Server/wwwroot/confirm.js') -Algorithm SHA256).Hash -ne (Get-FileHash (Join-Path $root 'sites/astatradon/src/confirm.js') -Algorithm SHA256).Hash) {throw 'Website and API email confirmation scripts have drifted.'}
    Write-Output 'PASS email confirmation uses the external same-origin script on both website and API sources'
    $anonymousRating=Invoke-WebRequest ($base+'support/tickets/1/rating') -Method Put -SkipCertificateCheck -ContentType 'application/json' -Body '{"rating":5}' -SkipHttpErrorCheck
    Assert-Status $anonymousRating 401 'Unauthenticated support ticket rating is denied'
    $adminReadRoutes=@(
        'account/admin/academy/catalog',
        "account/admin/academy/progression/$fixtureId",
        'account/admin/audit',
        'account/admin/black-ops/access',
        'account/admin/community/channels',
        "account/admin/community/channels/general/members",
        'account/admin/community/reports',
        'account/admin/forum/reports',
        'account/admin/history?userName=fixture',
        "account/admin/black-ops/access-history/$fixtureId",
        'account/admin/moderation/queue',
        'account/admin/moderation/appeals',
        'account/admin/overview',
        'account/admin/professional-statuses',
        'account/admin/professional-statuses/custom_fixture_status/history',
        'account/admin/professional-statuses/users?query=fixture',
        'account/admin/releases',
        'account/admin/role-catalog',
        'account/admin/security-policies',
        'account/admin/role-hierarchy',
        'account/admin/role-definitions/custom_missing/history',
        'account/admin/support/assignees',
        'account/admin/users',
        "account/admin/users/$fixtureId/detail",
        "account/admin/users/$fixtureId/notes",
        "account/admin/users/$fixtureId/professional-status-history"
    )
    foreach($route in $adminReadRoutes){
        $unauthenticated=Invoke-WebRequest ($base+$route) -SkipCertificateCheck -SkipHttpErrorCheck
        Assert-Status $unauthenticated 401 "Unauthenticated admin read is denied: $route"
    }
    Write-Output "PASS all $($adminReadRoutes.Count) administrative read routes require an active session"
    $probeMemberId=[guid]::NewGuid().ToString()
    $blackOpsRoutes=@(
        @{method='Get';route='black-ops/operations'},
        @{method='Post';route='black-ops/operations';body='{"title":"Probe operation","objective":"Authorization boundary probe","authorizedScope":"Owned lab only; no external targets","authorizationBasis":"Owner-approved local test fixture","priority":2}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/history'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/draft-revisions'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/transfer';body='{"destinationOperation":"00000000-0000-0000-0000-000000000003","reason":"Authorization boundary probe"}'},
        @{method='Put';route='black-ops/operations/00000000-0000-0000-0000-000000000001';body='{"title":"Probe edit","objective":"Authorization boundary probe","authorizedScope":"Owned lab only","authorizationBasis":"Owner-approved local fixture","priority":2,"reason":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/report-versions/compare?before=1&after=2'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/report-versions'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/terminal-authorizations';body='{"commandKey":"sha256","scopeFingerprint":"AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/report-versions';body='{"content":"fixture report","reason":"Authorization probe reason"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/status';body='{"status":"active","reason":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/members'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/members';body=(@{accountIdentifier=$probeMemberId;role='analyst';reason='Authorization boundary probe'}|ConvertTo-Json -Compress)},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/task-templates';body='{"templateId":"evidence_intake_v1"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/dependencies/00000000-0000-0000-0000-000000000003/remove';body='{"dependsOn":"00000000-0000-0000-0000-000000000003","reason":"Authorization boundary probe","expectedUpdatedAt":"2026-01-01T00:00:00Z"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/dependencies';body='{"dependsOn":"00000000-0000-0000-0000-000000000003","reason":"Authorization boundary probe","expectedUpdatedAt":"2026-01-01T00:00:00Z"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/approvals'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/approvals';body='{"reason":"Authorization boundary probe"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/approvals/00000000-0000-0000-0000-000000000002/decision';body='{"decision":"approved","reason":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/comments'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/comments';body='{"body":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/retention-reviews'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/retention-unconfigured'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/retention'},
        @{method='Put';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/retention';body='{"reviewDueAt":"2020-01-01T00:00:00Z","legalHold":false,"reason":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/transfers'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/custody'},
        @{method='Get';route='black-ops/vault/key-usage'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/file'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/file';body='{"fileName":"evidence.txt","contentBase64":"Ynl0ZXM="}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/file/rekey';body='{"reason":"Authorized key rotation test"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials';body='{"title":"Probe material","sourceLabel":"Authorization fixture","sourceReference":"fixture-1","summary":"Authorization boundary probe material","confidence":3,"classification":"fact","sha256":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/materials/00000000-0000-0000-0000-000000000002/review';body='{"decision":"accepted","reason":"Authorization boundary probe"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/matrix'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/matrix/entities';body='{"label":"fixture.example","kind":"domain","summary":"Authorization boundary test entity","classification":"hypothesis","confidence":3,"sourceReference":"fixture"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/matrix/entities/00000000-0000-0000-0000-000000000002/review';body='{"decision":"accepted","reason":"Authorization boundary review fixture"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/matrix/links';body='{"fromEntity":"00000000-0000-0000-0000-000000000002","toEntity":"00000000-0000-0000-0000-000000000003","relation":"resolves to","explanation":"Authorization boundary fixture relation","classification":"hypothesis","confidence":2}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/matrix/links/00000000-0000-0000-0000-000000000004/review';body='{"decision":"accepted","reason":"Authorization boundary review fixture"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/surface'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/recon/dns';body='{"domain":"example.org","type":"A"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/history'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/schedules'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/schedules';body=(@{domain="example.org";type="A";intervalMinutes=15;expiresAt=[DateTimeOffset]::UtcNow.AddHours(1).ToString("O");confirmedExternalLookup=$true}|ConvertTo-Json -Compress)},
        @{method='Delete';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/schedules/00000000-0000-0000-0000-000000000002'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/dns-snapshots';body='{"domain":"example.org","type":"A","confirmedExternalLookup":true}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/shadow/certificate-snapshots';body='{"domain":"example.org","confirmedExternalLookup":true}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/ioc/threatfox';body='{"ioc":"198.51.100.10","confirmedExternalLookup":true}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/ioc/urlhaus';body='{"ioc":"https://example.org/sample","confirmedExternalLookup":true}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/ioc/virustotal';body='{"ioc":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","confirmedExternalLookup":true}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/messages'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/messages/general/events'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/messages';body='{"body":"Authorization boundary probe message"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/recon/rdap/domain';body='{"domain":"example.org"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/recon/certificates';body='{"domain":"example.org"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/recon/ripe/ip';body='{"address":"1.1.1.1"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/recon/ptr';body='{"address":"1.1.1.1"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/surface';body='{"assetType":"domain","identifier":"fixture.example","details":"Authorization boundary inventory observation","scopeReference":"fixture.example","classification":"fact","confidence":3,"sourceReference":"fixture"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/surface/00000000-0000-0000-0000-000000000002/cpe-vulnerabilities';body='{"confirmedExternalLookup":true}'},
        @{method='Patch';route='black-ops/operations/00000000-0000-0000-0000-000000000001/surface/00000000-0000-0000-0000-000000000002';body='{"details":"Scoped asset revision fixture description.","classification":"hypothesis","confidence":3,"sourceReference":"fixture:revision"}'},
        @{method='Get';route='black-ops/operations/00000000-0000-0000-0000-000000000001/surface/00000000-0000-0000-0000-000000000002/revisions'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks';body='{"title":"Probe task","description":"Check access boundaries","priority":2,"assignedTo":null,"dueAt":"2026-12-24T12:00:00Z"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/status';body='{"status":"in_progress","reason":"Authorization boundary probe"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/assignee';body='{"assignedTo":null,"reason":"Authorization boundary probe"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/priority';body='{"priority":1,"reason":"Authorization boundary probe"}'},
        @{method='Post';route='black-ops/operations/00000000-0000-0000-0000-000000000001/tasks/00000000-0000-0000-0000-000000000002/due-date';body='{"dueAt":null,"reason":"Authorization boundary probe"}'}
    )
    foreach($route in $blackOpsRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true}
        if($route.ContainsKey('body')){$request.ContentType='application/json';$request.Body=$route.body}
        $response=Invoke-WebRequest @request
        Assert-Status $response 401 "Unauthenticated BLACK OPS route is denied: $($route.method)"
    }
    Write-Output 'PASS BLACK OPS Operation Center routes require an active session'
    $academyProbeCourses=@(Get-Content (Join-Path $root 'sites/astatradon/src/academy/courses.json') -Raw | ConvertFrom-Json)
    foreach($course in $academyProbeCourses){$course|Add-Member -NotePropertyName correct -NotePropertyValue 0 -Force}
    $academyCatalogAuthorizationProbe=ConvertTo-Json -InputObject @{courses=$academyProbeCourses} -Depth 30 -Compress
    $adminWriteRoutes=@(
        @{method='Put';route="account/admin/users/$fixtureId/professional-status";body='{"status":"Member","reason":"authorization probe"}'},
        @{method='Post';route="account/admin/users/$fixtureId/notes";body='{"note":"authorization probe"}'},
        @{method='Post';route='account/admin/professional-statuses';body='{"key":"custom_fixture_status","title":"Fixture status","description":"Probe","color":"#ff5500","icon":"badge-check","displayPriority":10}'},
        @{method='Put';route='account/admin/professional-statuses/custom_fixture_status';body='{"key":"custom_fixture_status","title":"Fixture status","description":"Probe","color":"#ff5500","icon":"badge-check","displayPriority":10}'},
        @{method='Delete';route='account/admin/professional-statuses/custom_fixture_status'},
        @{method='Post';route='account/admin/role-definitions';body='{"key":"custom_fixture_role","title":"Fixture","description":"Probe","color":"#ff5500","icon":"shield","priority":10,"permissions":[],"assignable":true}'},
        @{method='Put';route='account/admin/role-definitions/custom_fixture_role';body='{"key":"custom_fixture_role","title":"Fixture","description":"Probe","color":"#ff5500","icon":"shield","priority":10,"permissions":[],"assignable":true}'},
        @{method='Post';route='account/admin/role-definitions/custom_fixture_role/delete';body='{}'},
        @{method='Post';route='account/admin/roles';body='{"userName":"fixture","role":"Member","reason":"authorization probe"}'},
        @{method='Post';route='account/admin/black-ops/access';body=(ConvertTo-Json -Compress -Depth 4 -InputObject @{accountId=$fixtureId;enabled=$false;reason='authorization probe';reauthPassword='fixture-only';reauthTotpCode='000000'})},
        @{method='Post';route='account/admin/black-ops/permissions';body=(ConvertTo-Json -Compress -Depth 4 -InputObject @{accountId=$fixtureId;permissions=@();reason='authorization probe';reauthPassword='fixture-only';reauthTotpCode='000000'})},
        @{method='Post';route='account/admin/moderation';body='{"userName":"fixture","action":"warn","reason":"authorization probe"}'},
        @{method='Post';route='account/admin/moderation/appeals/1/review';body='{"decision":"declined","response":"authorization probe"}'},
        @{method='Post';route='account/admin/reset';body='{"userName":"fixture","reason":"authorization probe","password":"authorization probe"}'},
        @{method='Post';route='account/admin/delete';body='{"userName":"fixture","confirmation":"fixture","reason":"authorization probe","password":"authorization probe"}'},
        @{method='Put';route='account/admin/platform-settings';body='{"supportEmail":"","officialGitHubUrl":"","officialWebsiteUrl":"","platformName":""}'},
        @{method='Put';route='account/admin/academy/catalog';body=$academyCatalogAuthorizationProbe},
        @{method='Put';route='account/admin/forum/reports/1';body='{"reason":"authorization probe"}'},
        @{method='Put';route="account/admin/forum/topics/$forumTopicFixtureId";body='{"pinned":false,"locked":false,"deleted":false,"reason":"authorization probe"}'},
        @{method='Post';route='account/admin/roadmap';body='{"title":"Fixture","description":"Probe","category":"Platform","status":"Planned","priority":"Normal"}'},
        @{method='Put';route='account/admin/roadmap/1';body='{"title":"Fixture","description":"Probe","category":"Platform","status":"Planned","priority":"Normal"}'},
        @{method='Delete';route='account/admin/roadmap/1'},
        @{method='Post';route='account/admin/releases';body='{"version":"0.5.0","channel":"Beta","title":"Fixture","notes":"Probe","downloadUrl":"https://example.invalid/test.zip","sha256":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","sizeBytes":1,"minOs":"Windows"}'},
        @{method='Put';route='account/admin/releases/1';body='{"version":"0.5.0","channel":"Beta","title":"Fixture","notes":"Probe","downloadUrl":"https://example.invalid/test.zip","sha256":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","sizeBytes":1,"minOs":"Windows"}'},
        @{method='Delete';route='account/admin/releases/1'},
        @{method='Post';route='account/admin/status/incidents';body='{"component":"API","status":"Operational","title":"Fixture","message":"Probe","startsAt":null,"endsAt":null}'},
        @{method='Put';route='account/admin/status/incidents/1/resolve';body='{"reason":"authorization probe"}'},
        @{method='Post';route='account/admin/news';body='{"title":"Fixture","summary":"Probe","body":"Probe","category":"Announcement"}'},
        @{method='Put';route='account/admin/news/1';body='{"title":"Fixture","summary":"Probe","body":"Probe","category":"Announcement"}'},
        @{method='Post';route='account/admin/news/1/delete';body='{}'},
        @{method='Put';route='account/admin/community/channels/general';body='{"postMode":"Everyone","allowedRoles":["Member"]}'},
        @{method='Put';route='account/admin/community/channels/general/members/1';body='{}'},
        @{method='Delete';route='account/admin/community/channels/general/members/1';body=''},
        @{method='Put';route='account/admin/community/reports/1';body='{"reason":"authorization probe"}'},
        @{method='Put';route='account/admin/support/tickets/1';body='{"status":"Resolved","priority":"Normal"}'},
        @{method='Post';route="account/admin/achievements/$fixtureId";body='{"code":"bug_hunter","reason":"authorization probe"}'}
    )
    $declaredAdminRouteCount=0
    $serverSourceFiles=Get-ChildItem (Join-Path $root 'src/AstatRadon.Server') -Filter '*.cs' -File -Recurse
    foreach($sourceFile in $serverSourceFiles){
        $source=Get-Content -Raw $sourceFile.FullName
        $declaredAdminRouteCount += [regex]::Matches($source,'app\.Map(?:Get|Post|Put|Delete|Patch)\("/account/admin/').Count
    }
    if($declaredAdminRouteCount -ne ($adminReadRoutes.Count+$adminWriteRoutes.Count)){throw "Administrative route authorization matrix is incomplete: source declares $declaredAdminRouteCount routes; tests cover $($adminReadRoutes.Count+$adminWriteRoutes.Count)."}
    $adminProbes=[System.Collections.Generic.List[object]]::new()
    foreach($route in $adminReadRoutes){$adminProbes.Add([pscustomobject]@{Method='Get';Path='/'+(($route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $adminWriteRoutes){$adminProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    $declaredAdminRoutes=[System.Collections.Generic.List[object]]::new()
    foreach($sourceFile in $serverSourceFiles){
        $source=Get-Content -Raw $sourceFile.FullName
        foreach($match in [regex]::Matches($source,'app\.Map(Get|Post|Put|Patch|Delete)\("(/account/admin/[^"]+)"')){
            $declaredAdminRoutes.Add([pscustomobject]@{Method=$match.Groups[1].Value;Template=$match.Groups[2].Value})
        }
    }
    foreach($declared in $declaredAdminRoutes){
        $patternParts=[System.Collections.Generic.List[string]]::new()
        foreach($part in $declared.Template.Trim('/').Split('/')){
            if($part -match '^\{[^}:]+:long\}$'){$patternParts.Add('\d+')}
            elseif($part -match '^\{[^}:]+:guid\}$'){$patternParts.Add('[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}')}
            elseif($part -match '^\{[^}]+\}$'){$patternParts.Add('[^/]+')}
            else{$patternParts.Add([regex]::Escape($part))}
        }
        $routePattern='^/'+($patternParts -join '/')+'$'
        $probeIndexes=[System.Collections.Generic.List[int]]::new()
        for($index=0;$index -lt $adminProbes.Count;$index++){
            if($adminProbes[$index].Method -ieq $declared.Method -and $adminProbes[$index].Path -match $routePattern){$probeIndexes.Add($index)}
        }
        if($probeIndexes.Count -ne 1){throw "Administrative route $($declared.Method) $($declared.Template) maps to $($probeIndexes.Count) authorization probes; expected exactly one."}
        $adminProbes.RemoveAt($probeIndexes[0])
    }
    if($adminProbes.Count -ne 0){throw "Authorization matrix contains $($adminProbes.Count) probes that do not map to a declared administrative route."}
    Write-Output "PASS authorization matrix maps all $declaredAdminRouteCount declared administrative routes one-to-one by method and path"
    foreach($route in $adminWriteRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true}
        if($route.method -ne 'Delete'){$request.ContentType='application/json';$request.Body=$route.body}
        $unauthenticated=Invoke-WebRequest @request
        Assert-Status $unauthenticated 401 "Unauthenticated admin write is denied: $($route.method) $($route.route)"
    }
    Write-Output "PASS all $($adminWriteRoutes.Count) administrative write routes require an active session"
    $headers=@{Authorization='Bearer '+$access}
    $foreignAccessHistory=Invoke-WebRequest ($base+"account/admin/black-ops/access-history/${fixtureId}?beforeId=1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $foreignAccessHistory 403 'Non-owner cannot page BLACK OPS access history'
    $otherHeaders=@{Authorization='Bearer '+$otherAccess}
    $outsiderHeaders=@{Authorization='Bearer '+$outsiderAccess}
    $memberBlackOpsAccess=Invoke-RestMethod ($base+'account/black-ops/access') -SkipCertificateCheck -Headers $headers
    if($memberBlackOpsAccess.enabled -or $memberBlackOpsAccess.role){throw 'An unassigned member received BLACK OPS access.'}
    Write-Output 'PASS unassigned member can inspect only their own BLACK OPS access state'
    foreach($route in $blackOpsRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true;Headers=$headers}
        if($route.ContainsKey('body')){$request.ContentType='application/json';$request.Body=$route.body}
        $response=Invoke-WebRequest @request
        Assert-Status $response 403 "Unassigned account cannot use Operation Center: $($route.method) $($route.route)"
    }
    Write-Output 'PASS Operation Center denies valid sessions without BLACK OPS membership'
    $blackOpsPermissionsSql="ARRAY['ViewOperations','ManageOperations','ManageMembers','ReadMaterials','SubmitMaterials','ReviewMaterials','ReadMatrix','EditMatrix','ReviewMatrix','ReadSurface','EditSurface','ReadTasks','ManageTasks','UpdateAssignedTasks','ManageApprovals','UseTools','Communicate']"
    Invoke-Sql "INSERT INTO astatradon.account_mfa(account,secret,enabled_at) VALUES('$otherFixtureId',decode('00','hex'),now()) ON CONFLICT(account) DO UPDATE SET enabled_at=now(); INSERT INTO astatradon.black_ops_access(account,enabled,granted_by,reason,permissions) VALUES('$otherFixtureId',true,'$otherFixtureId','Isolated integration fixture',$blackOpsPermissionsSql) ON CONFLICT(account) DO UPDATE SET enabled=true,reason=EXCLUDED.reason,permissions=EXCLUDED.permissions"
    $roleSeed=Read-Sql "SELECT count(*) FROM astatradon.black_ops_roles WHERE role_key='BlackOperationsSpecialist' AND title='Специалист BLACK OPS' AND title_en='Black Operations Specialist' AND abbreviation='BOS' AND color='#C1121F' AND icon='black-ops-insignia' AND permissions @> ARRAY['AccessBlackOperations'] AND is_system AND NOT assignable"
    if($roleSeed -ne '1' -or (Read-Sql "SELECT count(*) FROM astatradon.platform_roles WHERE role_key='BlackOperationsSpecialist'") -ne '0'){throw 'BLACK OPS specialist role metadata must be protected and separate from account administration roles.'}
    $unverifiedAccess=Invoke-RestMethod ($base+'account/black-ops/access') -SkipCertificateCheck -Headers $otherHeaders
    if($unverifiedAccess.enabled){throw 'A session without MFA proof exposed BLACK OPS access.'}
    Invoke-Sql "UPDATE astatradon.sessions SET mfa_verified_at=now() WHERE account IN ('$otherFixtureId','$outsiderFixtureId','$fixtureId')"
    $specialistAccess=Invoke-RestMethod ($base+'account/black-ops/access') -SkipCertificateCheck -Headers $otherHeaders
    if($specialistAccess.role -ne 'BlackOperationsSpecialist' -or !$specialistAccess.enabled -or $specialistAccess.roleMetadata.abbreviation -ne 'BOS' -or $specialistAccess.roleMetadata.color -ne '#C1121F' -or @($specialistAccess.roleMetadata.permissions) -notcontains 'AccessBlackOperations' -or (Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'") -ne 'Member') {throw 'Protected BLACK OPS role assignment or scoped role metadata did not resolve without changing the administrative account role.'}
    Write-Output 'PASS protected BlackOperationsSpecialist assignment resolves its metadata and scoped permission without changing the account admin role'
    $terminalFingerprint='A' * 64
    $operationBody=@{title='Integration operation';objective='Verify the authorized operation workflow';authorizedScope="Loopback test container only`r`nno external targets; local-folder-sha256:$terminalFingerprint";authorizationBasis='Disposable automated integration fixture';priority=2}|ConvertTo-Json -Compress
    $createdOperation=Invoke-WebRequest ($base+'black-ops/operations') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $operationBody
    Assert-Status $createdOperation 201 'BLACK OPS lead can create a scoped draft operation'
    $operationId=([string]($createdOperation.Content|ConvertFrom-Json).id)
    $operationList=@(Invoke-RestMethod ($base+'black-ops/operations') -SkipCertificateCheck -Headers $otherHeaders)
    $operationIndex=Read-Sql "SELECT count(*) FROM pg_indexes WHERE schemaname='astatradon' AND indexname='black_ops_operations_updated_id' AND indexdef LIKE '%updated_at DESC, id%'"
    if($operationIndex -ne '1'){throw 'Operation cursor index missing.'}
    $cursorResponse=Invoke-WebRequest ($base+'black-ops/operations') -SkipCertificateCheck -Headers $otherHeaders
    $cursorItem=(ConvertFrom-Json -InputObject $cursorResponse.Content -DateKind String -NoEnumerate)[0]
    $cursorTime=([DateTimeOffset]::Parse($cursorItem.updatedAt)).ToUniversalTime().ToString('O',[Globalization.CultureInfo]::InvariantCulture)
    $cursorId=$operationList[0].id
    $cursorPage=@(Invoke-RestMethod ($base+'black-ops/operations?beforeTime='+[Uri]::EscapeDataString($cursorTime)+'&beforeId='+$cursorId) -SkipCertificateCheck -Headers $otherHeaders)
    if(@($cursorPage | Where-Object {$_.id -eq $cursorId}).Count -ne 0){throw 'Operation cursor repeated its boundary.'}
    $invalidCursor=Invoke-WebRequest ($base+'black-ops/operations?beforeId='+$cursorId) -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidCursor 400 'Incomplete operation cursor is rejected'
    if(@($operationList|Where-Object{$_.id -eq $operationId}).Count -ne 1){throw 'Authorized BLACK OPS lead did not receive the operation they created.'}
    Invoke-Sql "INSERT INTO astatradon.account_mfa(account,secret,enabled_at) VALUES('$outsiderFixtureId',decode('00','hex'),now()) ON CONFLICT(account) DO UPDATE SET enabled_at=now(); INSERT INTO astatradon.black_ops_access(account,enabled,granted_by,reason,permissions) VALUES('$outsiderFixtureId',true,'$otherFixtureId','Isolated integration fixture',$blackOpsPermissionsSql) ON CONFLICT(account) DO UPDATE SET enabled=true,reason=EXCLUDED.reason,permissions=EXCLUDED.permissions"
    Invoke-Sql "INSERT INTO astatradon.account_mfa(account,secret,enabled_at) VALUES('$fixtureId',decode('00','hex'),now()) ON CONFLICT(account) DO UPDATE SET enabled_at=now(); INSERT INTO astatradon.black_ops_access(account,enabled,granted_by,reason,permissions) VALUES('$fixtureId',true,'$otherFixtureId','Isolated integration fixture',$blackOpsPermissionsSql) ON CONFLICT(account) DO UPDATE SET enabled=true,reason=EXCLUDED.reason,permissions=EXCLUDED.permissions"
    Invoke-Sql "UPDATE astatradon.sessions SET mfa_verified_at=now() WHERE account IN ('$outsiderFixtureId','$fixtureId')"
    # Invalid review reasons must be rejected before any database mutation.
    foreach($reviewPath in @(
        "black-ops/operations/$operationId/materials/$fixtureId/review",
        "black-ops/operations/$operationId/matrix/entities/$fixtureId/review",
        "black-ops/operations/$operationId/matrix/links/$fixtureId/review"
    )){
        foreach($badReason in @("short","Review`nsecond line","Review$([char]0x202E)hidden")){
            $body=@{decision='accepted';reason=$badReason}|ConvertTo-Json -Compress
            $response=Invoke-WebRequest ($base+$reviewPath) -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $body
            Assert-Status $response 400 'Invalid independent review reason is rejected'
        }
    }
    $nonmemberRoster=Invoke-WebRequest ($base+"black-ops/operations/$operationId/members") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberRoster 403 'A BLACK OPS specialist not assigned to an operation cannot read its roster'
    $nonmemberReports=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberReports 403 'A nonmember cannot read operation report versions'
    $memberBody=@{accountIdentifier=$outsiderFixtureId;role='analyst';reason='Approved assignment for the isolated integration operation'}|ConvertTo-Json -Compress
    $memberResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/members") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $memberBody
    Assert-Status $memberResponse 201 'BLACK OPS lead can assign an already-authorized specialist to an open operation'
    $operationMembers=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/members") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($operationMembers|Where-Object{$_.accountId -eq $outsiderFixtureId -and $_.role -eq 'analyst'}).Count -ne 1){throw 'Operation member assignment did not resolve with the expected role.'}
    $historyPageResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders
    $historyPage=ConvertFrom-Json -InputObject $historyPageResponse.Content -NoEnumerate
    if($historyPage.Count -gt 0){
        $cursor=$historyPage[-1].id
        $olderResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/history?before=$cursor") -SkipCertificateCheck -Headers $otherHeaders
        $older=ConvertFrom-Json -InputObject $olderResponse.Content -NoEnumerate
        if(@($older|Where-Object {$_.id -ge $cursor}).Count -ne 0){throw 'History cursor returned overlapping events.'}
    }
    $invalidHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/history?before=0") -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $invalidHistory 400 'Operation history rejects invalid cursor'
    $assignmentHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($assignmentHistory|Where-Object{$_.action -eq 'member_assigned' -and $_.detail -like '*Approved assignment for the isolated integration operation*'}).Count -ne 1){throw 'Operation member assignment reason was not recorded in operation history.'}
    $memberOperations=@(Invoke-RestMethod ($base+'black-ops/operations') -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($memberOperations|Where-Object{$_.id -eq $operationId -and $_.memberRole -eq 'analyst'}).Count -ne 1){throw 'Assigned BLACK OPS specialist could not see the operation with its scoped role.'}
    $notificationKey="blackops:visibility-test:$operationId"
    Invoke-Sql "INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary) VALUES('$outsiderFixtureId',NULL,'$operationId','$notificationKey','Private operation fixture')"
    try {
        $visibleNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $outsiderHeaders)
        if(@($visibleNotifications|Where-Object{$_.operationId -eq $operationId -and $_.summary -eq 'Private operation fixture'}).Count -ne 1){throw 'Authorized member cannot see operation notification.'}
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'ReadSurface') WHERE account='$outsiderFixtureId'"
        $revokedNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $outsiderHeaders)
        if(@($revokedNotifications|Where-Object{$_.operationId -eq $operationId}).Count -ne 0){throw 'Operation notification disclosed after capability revocation.'}
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql,enabled=false WHERE account='$outsiderFixtureId'"
        $disabledNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $outsiderHeaders)
        if(@($disabledNotifications|Where-Object{$_.operationId -eq $operationId}).Count -ne 0){throw 'Operation notification disclosed after access revocation.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql,enabled=true WHERE account='$outsiderFixtureId'; DELETE FROM astatradon.support_notifications WHERE account='$outsiderFixtureId' AND event_key='$notificationKey'"
    }
    Write-Output 'PASS BLACK OPS notifications require current operation access and ReadSurface'
    $nonLeadAssignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/members") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{accountIdentifier=$fixtureId;role='specialist';reason='Nonlead assignment probe'}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadAssignment 403 'Assigned analyst cannot add members to an operation'
    Write-Output 'PASS BLACK OPS team assignment is lead-only, requires active specialist access and MFA, and scopes the operation to the assigned member'
    $secondOperationBody=@{title='Cross-operation isolation fixture';objective='Verify identifiers remain bound to their operation';authorizedScope='Loopback test container only; no external targets';authorizationBasis='Disposable automated integration fixture';priority=1}|ConvertTo-Json -Compress
    $secondOperationResponse=Invoke-WebRequest ($base+'black-ops/operations') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $secondOperationBody
    Assert-Status $secondOperationResponse 201 'BLACK OPS lead can create a second isolation fixture operation'
    $secondOperationId=[string]($secondOperationResponse.Content|ConvertFrom-Json).id
    $operationsResponse=Invoke-WebRequest ($base+'black-ops/operations') -SkipCertificateCheck -Headers $otherHeaders
    $operationsDocument=[System.Text.Json.JsonDocument]::Parse([string]$operationsResponse.Content)
    try {
        $secondDraft=@($operationsDocument.RootElement.EnumerateArray() | Where-Object { $_.GetProperty('id').GetString() -eq $secondOperationId })
        if($secondDraft.Count -ne 1){throw 'Second draft was not found uniquely.'}
        $secondDraftUpdatedAt=$secondDraft[0].GetProperty('updatedAt').GetString()
    } finally { $operationsDocument.Dispose() }
    $draftEditBody=@{title='Cross-operation isolation fixture';objective='Verify identifiers remain bound to their operation';authorizedScope='Loopback test container only; no external targets';authorizationBasis='Disposable automated integration fixture';priority=2;reason='Verify optimistic draft concurrency';expectedUpdatedAt=$secondDraftUpdatedAt}
    $missingDraftVersion=$draftEditBody.Clone()
    $missingDraftVersion.Remove('expectedUpdatedAt')
    $missingDraftResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId") -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body ($missingDraftVersion|ConvertTo-Json -Compress)
    Assert-Status $missingDraftResponse 400 'Draft edits require an expected version'
    $draftEdit=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId") -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body ($draftEditBody|ConvertTo-Json -Compress)
    Assert-Status $draftEdit 200 'Current draft version can be edited'
    $staleDraftEdit=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId") -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body ($draftEditBody|ConvertTo-Json -Compress)
    Assert-Status $staleDraftEdit 409 'Stale draft version cannot overwrite a newer edit'
    if(($staleDraftEdit.Content|ConvertFrom-Json).error -ne 'draft_changed_reload_required'){throw 'Unexpected stale draft conflict.'}
    $secondMemberResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/members") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{accountIdentifier=$fixtureId;role='analyst';reason='Separate-operation isolation fixture'}|ConvertTo-Json -Compress)
    Assert-Status $secondMemberResponse 201 'BLACK OPS lead can assign a specialist to the second isolation fixture operation'
    foreach($operationRead in @(
        @{Path='messages/general';Label='communications'},
,
        @{Path='members';Label='member roster'},
        @{Path='materials';Label='materials'},
        @{Path='matrix';Label='Target Matrix'},
        @{Path='surface';Label='Attack Surface'},
        @{Path='tasks';Label='tasks'},
        @{Path='history';Label='operation history'},
        @{Path='report-versions';Label='report versions'},
        @{Path='approvals';Label='approvals'}
    )){
        $operationReadResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/$($operationRead.Path)") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
        Assert-Status $operationReadResponse 403 "A BLACK OPS specialist assigned only to another operation cannot read this operation's $($operationRead.Label)"
    }
    Write-Output 'PASS all operation-scoped read collections deny a specialist who is not assigned to the requested operation'
    $secondTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Second-operation task';description='Must not be rebound through another operation URL';priority=1;assignedTo=$fixtureId}|ConvertTo-Json -Compress)
    Assert-Status $secondTaskResponse 201 'BLACK OPS lead can create a task in the second isolation fixture operation'
    $secondTaskId=[string]($secondTaskResponse.Content|ConvertFrom-Json).id
    $secondTaskDependencyResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Second-operation prerequisite';description='Foreign prerequisite for operation-binding checks';priority=2;assignedTo=$fixtureId}|ConvertTo-Json -Compress)
    Assert-Status $secondTaskDependencyResponse 201 'BLACK OPS lead can create a second task in the isolation fixture operation'
    $secondTaskDependencyId=[string]($secondTaskDependencyResponse.Content|ConvertFrom-Json).id
    $missingFactSource=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/matrix/entities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{label='Unsourced fact';kind='domain';summary='A fact must identify its source.';classification='fact';confidence=3;sourceReference=' '}|ConvertTo-Json -Compress)
    Assert-Status $missingFactSource 400 'Target Matrix requires a source reference for facts'
    $foreignEntityOne=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/matrix/entities") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{label='Foreign entity one';kind='domain';summary='First entity exists only in operation B.';classification='fact';confidence=3;sourceReference='fixture:entity-one'}|ConvertTo-Json -Compress)
    Assert-Status $foreignEntityOne 201 'BLACK OPS lead can create a matrix entity in the second isolation fixture operation'
    $foreignEntityOneId=[string]($foreignEntityOne.Content|ConvertFrom-Json).id
    $foreignEntityTwo=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/matrix/entities") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{label='Foreign entity two';kind='ip';summary='Second entity exists only in operation B.';classification='hypothesis';confidence=2;sourceReference='fixture:entity-two'}|ConvertTo-Json -Compress)
    Assert-Status $foreignEntityTwo 201 'BLACK OPS lead can create another matrix entity in the second isolation fixture operation'
    $foreignEntityTwoId=[string]($foreignEntityTwo.Content|ConvertFrom-Json).id
    $foreignLinkResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/matrix/links") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{fromEntity=$foreignEntityOneId;toEntity=$foreignEntityTwoId;relation='related-to';explanation='A link scoped only to operation B.';classification='hypothesis';confidence=1}|ConvertTo-Json -Compress)
    Assert-Status $foreignLinkResponse 201 'BLACK OPS lead can create a relationship in its own second operation'
    $foreignLinkId=[string]($foreignLinkResponse.Content|ConvertFrom-Json).id
    $crossOperationLinkReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links/$foreignLinkId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='A foreign operation link must remain inaccessible'}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationLinkReview 403 'A link from another operation cannot be independently reviewed through a different operation URL'
    $crossOperationEntityReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities/$foreignEntityOneId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='A foreign operation entity must remain inaccessible'}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationEntityReview 403 'An entity from another operation cannot be reviewed through a different operation URL'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_entities WHERE operation='$secondOperationId' AND id='$foreignEntityOneId' AND review_status='pending' AND reviewed_by IS NULL") -ne '1'){throw 'Cross-operation entity review probe changed a foreign operation entity.'}
    $crossOperationLink=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fromEntity=$foreignEntityOneId;toEntity=$foreignEntityTwoId;relation='related-to';explanation='Cross-operation matrix entity binding probe.';classification='hypothesis';confidence=1}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationLink 403 'A member cannot link matrix entities from another operation'
    $localEntityResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{label='Local isolation entity';kind='domain';summary='Entity belonging only to operation A.';classification='lead';confidence=1;sourceReference='fixture:local-entity'}|ConvertTo-Json -Compress)
    Assert-Status $localEntityResponse 201 'Create a local entity for mixed-operation link checks'
    $localEntityId=[string]($localEntityResponse.Content|ConvertFrom-Json).id
    foreach($endpoints in @(
        @{fromEntity=$localEntityId;toEntity=$foreignEntityOneId},
        @{fromEntity=$foreignEntityOneId;toEntity=$localEntityId}
    )){
        $mixedLink=@{fromEntity=$endpoints.fromEntity;toEntity=$endpoints.toEntity;relation='related-to';explanation='Mixed operation endpoint binding check.';classification='lead';confidence=1}|ConvertTo-Json -Compress
        $mixedResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $mixedLink
        Assert-Status $mixedResponse 403 'Neither endpoint of a matrix link may belong to another operation'
    }
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_entity_links WHERE operation='$operationId' AND (from_entity='$localEntityId' OR to_entity='$localEntityId')") -ne '0' -or
       (Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_entity_links WHERE operation='$secondOperationId' AND (from_entity='$localEntityId' OR to_entity='$localEntityId')") -ne '0'){
        throw 'Mixed-operation link probe persisted a cross-operation relationship.'
    }
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_entity_links WHERE operation='$operationId' AND from_entity IN ('$foreignEntityOneId','$foreignEntityTwoId')") -ne '0'){throw 'Cross-operation matrix link probe created a link in operation A.'}
    Write-Output 'PASS cross-operation matrix entities cannot be linked through another operation URL'
    $secondApprovalResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/approvals") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Isolated second-operation approval binding fixture'}|ConvertTo-Json -Compress)
    Assert-Status $secondApprovalResponse 201 'BLACK OPS lead can create an approval in the second isolation fixture operation'
    $secondApprovalId=[string]($secondApprovalResponse.Content|ConvertFrom-Json).id
    $crossOperationApproval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$secondApprovalId/decision") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Cross-operation approval binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationApproval 403 'A member cannot decide an approval from another operation'
    if((Read-Sql "SELECT status FROM astatradon.black_ops_operation_approvals WHERE operation='$secondOperationId' AND id='$secondApprovalId'") -ne 'requested'){throw 'Cross-operation approval probe changed the foreign approval.'}
    Write-Output 'PASS cross-operation approval identifiers cannot be rebound through another operation URL'
    foreach($crossTaskMutation in @(
        @{Path="tasks/$secondTaskId/status";Body=@{status='cancelled';reason='Cross-operation task status binding probe'};Expected=403;Label='status'},
        @{Path="tasks/$secondTaskId/assignee";Body=@{assignedTo=$null;reason='Cross-operation task assignee binding probe'};Expected=403;Label='assignee'},
        @{Path="tasks/$secondTaskId/due-date";Body=@{dueAt='2027-01-15T12:00:00Z';reason='Cross-operation task deadline binding probe'};Expected=403;Label='deadline'},
        @{Path="tasks/$secondTaskId/dependencies";Body=@{dependsOn=$secondTaskDependencyId;reason='Cross-operation task dependency binding probe';expectedUpdatedAt='2026-01-01T00:00:00Z'};Expected=409;Label='dependency'}
    )){
        $crossTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/$($crossTaskMutation.Path)") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body ($crossTaskMutation.Body|ConvertTo-Json -Compress)
        Assert-Status $crossTaskResponse $crossTaskMutation.Expected "A task identifier from another operation cannot be rebound through the $($crossTaskMutation.Label) route, even for a lead in both operations"
    }
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$secondOperationId' AND id='$secondTaskId' AND status='open' AND assigned_to='$fixtureId' AND due_at IS NULL") -ne '1' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task='$secondTaskId' OR depends_on='$secondTaskDependencyId')") -ne '0'){throw 'Cross-operation task routes changed a foreign task or created a dependency in the wrong operation.'}
    Write-Output 'PASS cross-operation task status, assignment, deadline, and dependency routes leave foreign task records unchanged for a lead in both operations'
    $secondMaterialResponse=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/materials") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Second-operation material';sourceLabel='Isolated fixture';sourceReference='fixture:second-operation';summary='Must remain bound to its creating operation.';confidence=3;classification='lead';sha256=$null}|ConvertTo-Json -Compress)
    Assert-Status $secondMaterialResponse 201 'BLACK OPS lead can create material in the second isolation fixture operation'
    $secondMaterialId=[string]($secondMaterialResponse.Content|ConvertFrom-Json).id
    $foreignBytes=[Text.Encoding]::UTF8.GetBytes('encrypted foreign-operation attachment')
    $secondMaterialFile=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/materials/$secondMaterialId/file") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{fileName='foreign-fixture.txt';contentBase64=[Convert]::ToBase64String($foreignBytes);sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($foreignBytes))}|ConvertTo-Json -Compress)
    Assert-Status $secondMaterialFile 201 'BLACK OPS lead can attach a file to the second isolation fixture material'
    $foreignRetentionUrl=$base+"black-ops/operations/$operationId/materials/$secondMaterialId/retention"
    $foreignRetentionRead=Invoke-WebRequest $foreignRetentionUrl -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $foreignRetentionRead 403 'A lead cannot read retention for a foreign material through the current operation'
    $foreignRetentionWrite=Invoke-WebRequest $foreignRetentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reviewDueAt='2027-01-15T12:00:00Z';legalHold=$true;reason='Cross-operation retention binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $foreignRetentionWrite 403 'A lead cannot change retention for a foreign material through the current operation'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_retention WHERE material='$secondMaterialId'") -ne '0'){throw 'Cross-operation retention probe changed the foreign material.'}
    Write-Output 'PASS cross-operation retention reads and writes leave foreign material unchanged'
    foreach($foreignRead in @(
        @{Path="materials/$secondMaterialId/comments";Label='comments'},
        @{Path="materials/$secondMaterialId/custody";Label='custody'},
        @{Path="materials/$secondMaterialId/file";Label='encrypted attachment'}
    )){
        $foreignReadResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/$($foreignRead.Path)") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
        Assert-Status $foreignReadResponse 404 "A $($foreignRead.Label) identifier from another operation cannot be read through the current operation URL, even by a member of both operations"
    }
    Write-Output 'PASS cross-operation reads do not disclose material comments, custody history, or encrypted attachments when the caller belongs to both operations'
    $crossOperationMaterial=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/comments") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $crossOperationMaterial 404 'A material identifier from another operation cannot be rebound through an operation-member URL'
    $crossMaterialComment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/comments") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Cross-operation comment binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossMaterialComment 403 'A member cannot add a comment to material from another operation'
    $crossMaterialCustody=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/custody") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $crossMaterialCustody 404 'A member cannot read custody events for material from another operation'
    $crossMaterialFileRead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/file") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $crossMaterialFileRead 404 'A member cannot download material file from another operation'
    $crossBytes=[Text.Encoding]::UTF8.GetBytes('must not attach')
    $crossMaterialFileWrite=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/file") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fileName='cross-operation.txt';contentBase64=[Convert]::ToBase64String($crossBytes);sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($crossBytes))}|ConvertTo-Json -Compress)
    Assert-Status $crossMaterialFileWrite 409 'A member cannot attach a file to material from another operation'
    $crossMaterialReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Cross-operation material review binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossMaterialReview 403 'A member cannot review material from another operation'
    $crossMaterialRekey=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$secondMaterialId/file/rekey") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Cross-operation file rekey binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossMaterialRekey 403 'A member cannot rekey a file on material from another operation'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_comments WHERE operation='$secondOperationId' AND material='$secondMaterialId'") -ne '0' -or (Read-Sql "SELECT review_status FROM astatradon.black_ops_operation_materials WHERE operation='$secondOperationId' AND id='$secondMaterialId'") -ne 'pending' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_files WHERE material='$secondMaterialId'") -ne '1'){throw 'Cross-operation material probes changed comments, review state, or attachment data.'}
    Write-Output 'PASS cross-operation material comment, custody, attachment, review, and rekey routes deny rebound identifiers without changing foreign records'
    Write-Output 'PASS BLACK OPS cross-operation task and material identifiers remain bound to their owning operation'
    $historyBefore=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($historyBefore|Where-Object{$_.action -eq 'operation_created'}).Count -ne 1){throw 'Operation creation was not recorded in its history.'}
    $blockedActivation=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Attempt without approval')
    Assert-Status $blockedActivation 409 'BLACK OPS draft activation requires an independent approval'
    if(($blockedActivation.Content|ConvertFrom-Json).error -ne 'approval_required'){throw 'Unapproved activation returned the wrong conflict reason.'}
    $approvalCreated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Review the scope and authorization evidence before activation'}|ConvertTo-Json -Compress)
    Assert-Status $approvalCreated 201 'BLACK OPS lead can request a separate member review'
    $approvalId=[string]($approvalCreated.Content|ConvertFrom-Json).id
    $pendingApprovalDuplicate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Duplicate review must wait for the pending decision'}|ConvertTo-Json -Compress)
    Assert-Status $pendingApprovalDuplicate 409 'BLACK OPS prevents concurrent pending approval requests'
    if(($pendingApprovalDuplicate.Content|ConvertFrom-Json).error -ne 'approval_already_pending'){throw 'A duplicate pending approval returned the wrong conflict reason.'}
    $selfDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$approvalId/decision") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Lead self-approval probe'}|ConvertTo-Json -Compress)
    Assert-Status $selfDecision 403 'BLACK OPS lead cannot decide their own approval request'
    $approvalPageResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals?offset=0") -SkipCertificateCheck -Headers $outsiderHeaders
    $approvalPage=@(ConvertFrom-Json -InputObject $approvalPageResponse.Content)
    if(!($approvalPage|Where-Object {$_.id -eq $approvalId})){throw 'Approval page omitted the requested approval.'}
    $approvalEmpty=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals?offset=$($approvalPage.Count)") -SkipCertificateCheck -Headers $outsiderHeaders
    if(@(ConvertFrom-Json -InputObject $approvalEmpty.Content).Count){throw 'Approval page beyond fixture should be empty.'}
    $approvalBad=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $approvalBad 400 'BLACK OPS approvals reject negative offsets'
    $memberApprovals=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/approvals") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($memberApprovals|Where-Object{$_.id -eq $approvalId -and $_.status -eq 'requested' -and $_.canDecide}).Count -ne 1){throw 'Independent reviewer could not read and decide the approval request.'}
    Invoke-Sql "UPDATE astatradon.black_ops_access SET changed_at=changed_at+interval '1 day' WHERE account=(SELECT requested_by FROM astatradon.black_ops_operation_approvals WHERE id='$approvalId')"
    try {
        $staleDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$approvalId/decision") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Requester access changed after request'}|ConvertTo-Json -Compress)
        Assert-Status $staleDecision 403 'Reviewer cannot decide a request after requester access changes'
    } finally { Invoke-Sql "UPDATE astatradon.black_ops_access SET changed_at=changed_at-interval '1 day' WHERE account=(SELECT requested_by FROM astatradon.black_ops_operation_approvals WHERE id='$approvalId')" }
    $approvalDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$approvalId/decision") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Scope and authorization basis reviewed'}|ConvertTo-Json -Compress)
    Assert-Status $approvalDecision 200 'BLACK OPS separate member can approve an operation'
    $duplicateApproval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='A second pending approval must not be opened'}|ConvertTo-Json -Compress)
    Assert-Status $duplicateApproval 201 'BLACK OPS may request a new review after the previous review is decided'
    $rejectedApprovalId=[string]($duplicateApproval.Content|ConvertFrom-Json).id
    $rejectedApproval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$rejectedApprovalId/decision") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='rejected';reason='Scope needs narrower and clearer boundaries'}|ConvertTo-Json -Compress)
    Assert-Status $rejectedApproval 200 'BLACK OPS reviewer can reject a subsequent approval request'
    $staleApprovalActivation=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Must not rely on an older approval')
    Assert-Status $staleApprovalActivation 409 'BLACK OPS activation cannot rely on an older approval after the latest request was rejected'
    if(($staleApprovalActivation.Content|ConvertFrom-Json).error -ne 'approval_required'){throw 'Activation accepted or misclassified a stale approval after the latest review was rejected.'}
    $finalApproval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Revised boundaries have now been reviewed for activation'}|ConvertTo-Json -Compress)
    Assert-Status $finalApproval 201 'BLACK OPS lead can request a fresh approval after rejection'
    $finalApprovalId=[string]($finalApproval.Content|ConvertFrom-Json).id
    $finalDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$finalApprovalId/decision") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Revised scope is clear and authorization is documented'}|ConvertTo-Json -Compress)
    Assert-Status $finalDecision 200 'BLACK OPS reviewer can approve the latest request'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET changed_at=changed_at+interval '1 day' WHERE account=(SELECT requested_by FROM astatradon.black_ops_operation_approvals WHERE id='$finalApprovalId')"
    try {
        $staleRequester=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Requester authorization changed')
        Assert-Status $staleRequester 409 'Activation rejects a request made before an access change'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET changed_at=changed_at-interval '1 day' WHERE account=(SELECT requested_by FROM astatradon.black_ops_operation_approvals WHERE id='$finalApprovalId')"
    }
    Invoke-Sql "UPDATE astatradon.black_ops_access SET enabled=false WHERE account='$outsiderFixtureId'"
    try {
        $revokedReviewerActivation=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Reviewer access was revoked')
        Assert-Status $revokedReviewerActivation 409 'Activation rejects a reviewer whose access was revoked'
        if(($revokedReviewerActivation.Content|ConvertFrom-Json).error -ne 'approval_required'){throw 'Revoked reviewer approval was misclassified.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET enabled=true WHERE account='$outsiderFixtureId'"
    }
    $statusBody=@{status='active';reason='Approved test transition'}|ConvertTo-Json -Compress
    $beforeStatusVersion=Read-Sql "SELECT extract(epoch from updated_at) FROM astatradon.black_ops_operations WHERE id='$operationId'"
    $statusChanged=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Approved test transition')
    Assert-Status $statusChanged 200 'BLACK OPS lead can move a draft operation to active'
    $afterStatusVersion=Read-Sql "SELECT extract(epoch from updated_at) FROM astatradon.black_ops_operations WHERE id='$operationId'"
    if ([decimal]::Parse($afterStatusVersion,[Globalization.CultureInfo]::InvariantCulture) -le [decimal]::Parse($beforeStatusVersion,[Globalization.CultureInfo]::InvariantCulture)) { throw 'Operation version did not advance.' }

    $staleStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'paused' 'Reject stale operation version' '2000-01-01T00:00:00Z')
    Assert-Status $staleStatus 409 'Operation status rejects stale versions'
    if (($staleStatus.Content|ConvertFrom-Json).error -ne 'operation_changed_reload_required') { throw 'Unexpected stale operation conflict.' }
    $pausedStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'paused' 'Pause for reviewer access regression')
    Assert-Status $pausedStatus 200 'Operation can be paused'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET enabled=false WHERE account='$outsiderFixtureId'"
    try {
        $resumeDenied=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Reviewer no longer authorized')
        Assert-Status $resumeDenied 409 'Resumption rejects revoked reviewer'
        if(($resumeDenied.Content|ConvertFrom-Json).error -ne 'approval_required'){throw 'Unexpected resume conflict.'}
    } finally { Invoke-Sql "UPDATE astatradon.black_ops_access SET enabled=true,changed_at=clock_timestamp() WHERE account='$outsiderFixtureId'" }
    $oldApprovalResume=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Old approval must remain invalid after access changes')
    Assert-Status $oldApprovalResume 409 'Restoring access does not revive old approval'
    $resumeApproval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Request fresh review before resumption'}|ConvertTo-Json -Compress)
    Assert-Status $resumeApproval 201 'Paused operation accepts a fresh approval request'
    $resumeApprovalId=[string]($resumeApproval.Content|ConvertFrom-Json).id
    $resumeDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/approvals/$resumeApprovalId/decision") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='approved';reason='Review after access restoration completed'}|ConvertTo-Json -Compress)
    Assert-Status $resumeDecision 200 'Reviewer can approve resumption'
    $resumedStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Reviewer access restored for fixture')
    Assert-Status $resumedStatus 200 'Operation resumes with eligible reviewer'
    $terminalAuthorizationBody=@{commandKey='sha256';scopeFingerprint=$terminalFingerprint}|ConvertTo-Json -Compress
    $terminalAuthorized=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $terminalAuthorizationBody
    Assert-Status $terminalAuthorized 201 'ASTAT Terminal authorizes a supported local command for an active operation member'
    $terminalAuthorizationPayload=$terminalAuthorized.Content|ConvertFrom-Json
    if(!$terminalAuthorizationPayload.authorized -or $terminalAuthorizationPayload.commandKey -ne 'sha256' -or $terminalAuthorizationPayload.scopeFingerprint -ne $terminalFingerprint){throw 'ASTAT Terminal authorization did not return the exact bounded command and folder fingerprint.'}
    $terminalAuditDetail="Local read-only command sha256; approved scope token local-folder-sha256:$terminalFingerprint. Server authorized the attempt; execution and results remain local."
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND actor='$outsiderFixtureId' AND action='terminal_command_authorized' AND detail='$terminalAuditDetail'") -ne '1'){throw 'ASTAT Terminal did not append only the authorized command and folder digest to operation audit.'}
    Invoke-Sql "DO `$audit`$ BEGIN BEGIN UPDATE astatradon.black_ops_operation_audit SET detail='tampered' WHERE operation='$operationId' AND action='terminal_command_authorized' AND actor='$outsiderFixtureId'; RAISE EXCEPTION 'audit UPDATE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; BEGIN DELETE FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='terminal_command_authorized' AND actor='$outsiderFixtureId'; RAISE EXCEPTION 'audit DELETE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; BEGIN TRUNCATE astatradon.black_ops_operation_audit; RAISE EXCEPTION 'audit TRUNCATE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; END `$audit`$"
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND actor='$outsiderFixtureId' AND action='terminal_command_authorized' AND detail='$terminalAuditDetail'") -ne '1'){throw 'BLACK OPS operation audit changed after a direct UPDATE, DELETE, or TRUNCATE attempt.'}
    Write-Output 'PASS BLACK OPS operation audit rejects direct UPDATE, DELETE and TRUNCATE while preserving the original row'
    $terminalInvalidFingerprint=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{commandKey='ls';scopeFingerprint='not-a-digest'}|ConvertTo-Json -Compress)
    Assert-Status $terminalInvalidFingerprint 400 'ASTAT Terminal rejects malformed local-scope fingerprints'
    $terminalUnapprovedScope=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{commandKey='ls';scopeFingerprint=('B' * 64)}|ConvertTo-Json -Compress)
    Assert-Status $terminalUnapprovedScope 403 'ASTAT Terminal rejects a folder fingerprint absent from the approved operation scope'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND actor='$outsiderFixtureId' AND action='terminal_command_authorized'") -ne '1'){throw 'ASTAT Terminal audited a folder outside the approved local scope.'}
    $terminalUnsupportedCommand=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{commandKey='powershell';scopeFingerprint=$terminalFingerprint}|ConvertTo-Json -Compress)
    Assert-Status $terminalUnsupportedCommand 400 'ASTAT Terminal denies shell commands at the server boundary'
    $terminalNonmember=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers -ContentType 'application/json' -Body $terminalAuthorizationBody
    Assert-Status $terminalNonmember 403 'ASTAT Terminal denies local commands to users outside the active operation'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'UseTools') WHERE account='$outsiderFixtureId'"
    $terminalMissingCapability=Invoke-WebRequest ($base+"black-ops/operations/$operationId/terminal-authorizations") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $terminalAuthorizationBody
    Assert-Status $terminalMissingCapability 403 'ASTAT Terminal requires the server-side UseTools capability'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$outsiderFixtureId'"
    Write-Output 'PASS ASTAT Terminal command authorization validates allowlist, digest, active operation membership and UseTools before an append-only operation audit entry'
    $terminalRevocationProcess=$null;$terminalRaceJob=$null
    $terminalRevocationSqlPath=Join-Path $tempDirectory ('astatradon-terminal-permission-revoke-'+$suffix+'.sql')
    try {
        Set-Content -LiteralPath $terminalRevocationSqlPath -Value "BEGIN; UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'UseTools'),changed_at=now(),reason='ASTAT Terminal in-flight permission revocation probe' WHERE account='$outsiderFixtureId'; SELECT pg_sleep(3); COMMIT;" -Encoding ascii
        $terminalRevokeParameters=@{FilePath=$psql;ArgumentList=@('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f',$terminalRevocationSqlPath);PassThru=$true}
        if($IsWindows){$terminalRevokeParameters.WindowStyle='Hidden'}
        $terminalRevocationProcess=Start-Process @terminalRevokeParameters
        $terminalRevocationReady=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($terminalRevocationProcess.HasExited){throw 'ASTAT Terminal permission revocation ended before its row lock could be verified.'}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND state='active' AND left(query,18)='SELECT pg_sleep(3)'") -gt 0){$terminalRevocationReady=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$terminalRevocationReady){throw 'Could not confirm the ASTAT Terminal UseTools revocation transaction.'}
        $terminalRaceJob=Start-Job -ScriptBlock {param($uri,$requestHeaders,$requestBody);$response=Invoke-WebRequest $uri -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $requestHeaders -ContentType 'application/json' -Body $requestBody;[int]$response.StatusCode} -ArgumentList ($base+"black-ops/operations/$operationId/terminal-authorizations"),$outsiderHeaders,$terminalAuthorizationBody
        $terminalRequestAtLock=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($terminalRaceJob.State -in @('Failed','Completed','Stopped')){break}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND wait_event_type='Lock' AND query LIKE '%FROM astatradon.black_ops_access access%' AND query LIKE '%FOR SHARE OF access, account, mfa%'") -gt 0){$terminalRequestAtLock=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$terminalRequestAtLock){throw 'ASTAT Terminal did not wait for the in-flight UseTools revocation lock.'}
        Wait-Process -Id $terminalRevocationProcess.Id -Timeout 10 -ErrorAction Stop
        Wait-Job -Job $terminalRaceJob -Timeout 10 | Out-Null
        if($terminalRaceJob.State -ne 'Completed'){throw "ASTAT Terminal revocation-race request did not complete: $($terminalRaceJob.State)."}
        $terminalRaceStatus=[int](Receive-Job -Job $terminalRaceJob -ErrorAction Stop | Select-Object -Last 1)
        if($terminalRaceStatus -ne 403){throw "ASTAT Terminal must deny a command waiting for UseTools revocation to commit; received HTTP $terminalRaceStatus."}
        if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND actor='$outsiderFixtureId' AND action='terminal_command_authorized'") -ne '1'){throw 'ASTAT Terminal recorded a command authorization after UseTools was revoked.'}
    }
    finally {
        if($terminalRevocationProcess -and !$terminalRevocationProcess.HasExited){Wait-Process -Id $terminalRevocationProcess.Id -Timeout 15 -ErrorAction SilentlyContinue}
        if($terminalRaceJob){Remove-Job -Job $terminalRaceJob -Force -ErrorAction SilentlyContinue}
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql,changed_at=now(),reason='restored after ASTAT Terminal race probe' WHERE account='$outsiderFixtureId'"
        Remove-Item -LiteralPath $terminalRevocationSqlPath -Force -ErrorAction SilentlyContinue
    }
    Write-Output 'PASS ASTAT Terminal waits for an in-flight UseTools revocation and denies execution after the revocation commits'
    $messageBody=@{body='The approved operation begins with a passive review of the declared scope.'}|ConvertTo-Json -Compress
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'Communicate') WHERE account='$outsiderFixtureId'"
    $missingCommunicate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $missingCommunicate 403 'BLACK OPS operation member without Communicate cannot read tactical messages'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$outsiderFixtureId'"
    $invalidStream=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/private/events") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidStream 400 'BLACK OPS event stream rejects unknown rooms'
    $foreignStream=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/general/events") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $foreignStream 403 'BLACK OPS event stream rejects nonmembers'
    $messageSent=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $messageBody
    Assert-Status $messageSent 201 'BLACK OPS operation member with Communicate can send an audited message'
    $roomNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $otherHeaders)
    $messageNotification=@($roomNotifications|Where-Object{$_.type -eq 'black_ops' -and $_.operationId -eq $operationId})
    if($messageNotification.Count -ne 1 -or $messageNotification[0].summary -notmatch 'Общая' -or $messageNotification[0].summary -match 'approved operation begins'){throw 'BLACK OPS room notification was missing, duplicated, or exposed message content.'}
    Write-Output 'PASS BLACK OPS message notifications are operation-linked, member-scoped, and omit message content'
    $roomHandler=[Net.Http.HttpClientHandler]::new()
    $roomHandler.ServerCertificateCustomValidationCallback=[Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $roomClient=[Net.Http.HttpClient]::new($roomHandler)
    $roomClient.Timeout=[Threading.Timeout]::InfiniteTimeSpan
    $roomRequest=[Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::Get,($base+"black-ops/operations/$operationId/messages/coordination/events"))
    $roomRequest.Headers.Authorization=[Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer',$outsiderAccess)
    $roomResponse=$null
    $roomReader=$null
    try {
        $roomResponse=$roomClient.SendAsync($roomRequest,[Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
        if([int]$roomResponse.StatusCode -ne 200){throw "Room stream returned HTTP $([int]$roomResponse.StatusCode)."}
        $roomReader=[IO.StreamReader]::new($roomResponse.Content.ReadAsStream())
        if($roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne 'retry: 5000' -or $roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne ''){throw 'Room stream initial marker missing.'}
        $liveMessage=Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages/coordination") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Room stream integration fixture.'}|ConvertTo-Json -Compress)
        if($roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne 'event: message' -or $roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne "data: $($liveMessage.id)"){throw 'Room stream did not deliver the expected message.'}
        $roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() | Out-Null
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'Communicate') WHERE account='$outsiderFixtureId'"
        $nextLine=$roomReader.ReadLineAsync()
        if(!$nextLine.Wait(25000) -or $null -ne $nextLine.Result){throw 'Room stream did not close after permission revocation.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$outsiderFixtureId'"
        if($roomReader){$roomReader.Dispose()}
        if($roomResponse){$roomResponse.Dispose()}
        $roomRequest.Dispose();$roomClient.Dispose();$roomHandler.Dispose()
    }
    Write-Output 'PASS BLACK OPS room stream delivers events and closes after permission revocation'
    # Membership can be revoked independently of the account capability.
    $roomHandler=[Net.Http.HttpClientHandler]::new()
    $roomHandler.ServerCertificateCustomValidationCallback=[Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $roomClient=[Net.Http.HttpClient]::new($roomHandler)
    $roomClient.Timeout=[Threading.Timeout]::InfiniteTimeSpan
    $roomRequest=[Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::Get,($base+"black-ops/operations/$operationId/messages/general/events"))
    $roomRequest.Headers.Authorization=[Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer',$outsiderAccess)
    $roomResponse=$null; $roomReader=$null; $removedMember=$false
    try {
        $roomResponse=$roomClient.SendAsync($roomRequest,[Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
        if([int]$roomResponse.StatusCode -ne 200){throw 'Membership revocation stream did not open.'}
        $roomReader=[IO.StreamReader]::new($roomResponse.Content.ReadAsStream())
        if($roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne 'retry: 5000' -or $roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne ''){throw 'Membership stream marker missing.'}
        Invoke-Sql "DELETE FROM astatradon.black_ops_operation_members WHERE operation='$operationId' AND account='$outsiderFixtureId'"
        $removedMember=$true
        $line=$roomReader.ReadLineAsync()
        if(!$line.Wait(25000) -or $null -ne $line.Result){throw 'Room stream did not close after membership removal.'}
    } finally {
        if($removedMember){Invoke-Sql "INSERT INTO astatradon.black_ops_operation_members(operation,account,member_role,added_by) VALUES('$operationId','$outsiderFixtureId','analyst','$otherFixtureId')"}
        if($roomReader){$roomReader.Dispose()}
        if($roomResponse){$roomResponse.Dispose()}
        $roomRequest.Dispose(); $roomClient.Dispose(); $roomHandler.Dispose()
    }
    Write-Output 'PASS BLACK OPS room stream closes after operation membership removal'
    # Expire only this fixture session while the stream is open, then restore it.
    $streamDigest=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($outsiderAccess))).ToLowerInvariant()
    $roomHandler=[Net.Http.HttpClientHandler]::new()
    $roomHandler.ServerCertificateCustomValidationCallback=[Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $roomClient=[Net.Http.HttpClient]::new($roomHandler)
    $roomClient.Timeout=[Threading.Timeout]::InfiniteTimeSpan
    $roomRequest=[Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::Get,($base+"black-ops/operations/$operationId/messages/general/events"))
    $roomRequest.Headers.Authorization=[Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer',$outsiderAccess)
    $roomResponse=$null; $roomReader=$null; $expiredSession=$false
    try {
        $roomResponse=$roomClient.SendAsync($roomRequest,[Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
        if([int]$roomResponse.StatusCode -ne 200){throw 'Session expiry stream did not open.'}
        $roomReader=[IO.StreamReader]::new($roomResponse.Content.ReadAsStream())
        if($roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne 'retry: 5000' -or $roomReader.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(10)).GetAwaiter().GetResult() -ne ''){throw 'Session stream marker missing.'}
        Invoke-Sql "UPDATE astatradon.sessions SET expires=now()-interval '1 minute' WHERE access=decode('$streamDigest','hex')"
        $expiredSession=$true
        $line=$roomReader.ReadLineAsync()
        if(!$line.Wait(25000) -or $null -ne $line.Result){throw 'Room stream did not close after session expiry.'}
    } finally {
        if($expiredSession){Invoke-Sql "UPDATE astatradon.sessions SET expires=now()+interval '1 hour' WHERE access=decode('$streamDigest','hex')"}
        if($roomReader){$roomReader.Dispose()}
        if($roomResponse){$roomResponse.Dispose()}
        $roomRequest.Dispose(); $roomClient.Dispose(); $roomHandler.Dispose()
    }
    Write-Output 'PASS BLACK OPS room stream closes after session expiry'
    $messageList=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages") -SkipCertificateCheck -Headers $otherHeaders)
    $messageId=[long]($messageSent.Content|ConvertFrom-Json).id
    if(@($messageList|Where-Object{$_.id -eq $messageId -and $_.author -and $_.body -eq 'The approved operation begins with a passive review of the declared scope.'}).Count -ne 1){throw 'Operation member could not read the sent message with author attribution.'}
    $secondMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/general") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Second history fixture message.'}|ConvertTo-Json -Compress)
    Assert-Status $secondMessage 201 'BLACK OPS second history fixture'
    $secondId=[long]($secondMessage.Content|ConvertFrom-Json).id
    $olderMessages=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages/general?before=$secondId") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($olderMessages|Where-Object{$_.id -eq $messageId}).Count -ne 1 -or @($olderMessages|Where-Object{$_.id -ge $secondId}).Count){throw 'BLACK OPS history cursor returned incorrect messages.'}
    $invalidCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/general?before=0") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidCursor 400 'BLACK OPS history rejects invalid cursor'
    $roomMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/intelligence") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Passive intelligence notes remain isolated in their operation room.';room='intelligence'}|ConvertTo-Json -Compress)
    Assert-Status $roomMessage 201 'BLACK OPS operation member can post to an explicit operation room'
    $intelligenceMessages=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages/intelligence") -SkipCertificateCheck -Headers $otherHeaders)
    $coordinationMessages=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages/coordination") -SkipCertificateCheck -Headers $otherHeaders)
    $roomMessageId=[long]($roomMessage.Content|ConvertFrom-Json).id
    if(@($intelligenceMessages|Where-Object{$_.id -eq $roomMessageId}).Count -ne 1 -or @($coordinationMessages|Where-Object{$_.id -eq $roomMessageId}).Count -ne 0){throw 'Operation messages leaked between distinct rooms.'}
    Write-Output 'PASS BLACK OPS operation rooms keep messages isolated by operation and room'
    $invalidRoom=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/private") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidRoom 400 'BLACK OPS tactical communications reject unknown rooms'
    $nonmemberMessages=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberMessages 403 'Nonmember cannot read private BLACK OPS operation messages'
    $invalidMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"body":"  "}'
    Assert-Status $invalidMessage 400 'BLACK OPS tactical messages reject empty content'
    $unconfirmedThreatFox=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/threatfox") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"198.51.100.10"}'
    Assert-Status $unconfirmedThreatFox 400 'BLACK OPS scoped ThreatFox requires explicit external-query confirmation'
    $unconfirmedUrlhaus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/urlhaus") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"https://example.org/sample"}'
    Assert-Status $unconfirmedUrlhaus 400 'BLACK OPS scoped URLhaus requires explicit external-query confirmation'
    $unconfirmedVirusTotal=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/virustotal") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}'
    Assert-Status $unconfirmedVirusTotal 400 'BLACK OPS VirusTotal hash lookup requires explicit external-query confirmation'
    $invalidVirusTotal=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/virustotal") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"not-a-sha256","confirmedExternalLookup":true}'
    Assert-Status $invalidVirusTotal 400 'BLACK OPS VirusTotal accepts SHA-256 only'
    $outOfScopeDns=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/dns") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org","type":"A"}'
    Assert-Status $outOfScopeDns 403 'BLACK OPS scoped DNS denies a valid public domain outside the active operation scope before making a provider request'
    $unconfirmedShadowDns=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/dns-snapshots") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org","type":"A","confirmedExternalLookup":false}'
    $scheduleBody=@{domain='example.org';type='A';intervalMinutes=15;expiresAt=[DateTimeOffset]::UtcNow.AddHours(1).ToString('O');confirmedExternalLookup=$false} | ConvertTo-Json
    $unconfirmedSchedule=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $scheduleBody
    Assert-Status $unconfirmedSchedule 400 'SHADOW schedules require explicit consent'
    $scheduleBody=(@{domain='example.org';type='A';intervalMinutes=15;expiresAt=[DateTimeOffset]::UtcNow.AddHours(1).ToString('O');confirmedExternalLookup=$true} | ConvertTo-Json)
    $foreignSchedule=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $scheduleBody
    Assert-Status $foreignSchedule 403 'SHADOW schedules require an active operation and an exact authorized domain'
    $shortSchedule=(@{domain='example.org';type='A';intervalMinutes=1;expiresAt=[DateTimeOffset]::UtcNow.AddHours(1).ToString('O');confirmedExternalLookup=$true} | ConvertTo-Json)
    $invalidSchedule=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $shortSchedule
    Assert-Status $invalidSchedule 400 'SHADOW rejects excessive polling frequency'
    $foreignSchedules=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    if($foreignSchedules.StatusCode -eq 200 -and $foreignSchedules.Content.Trim() -ne '[]'){throw 'Foreign SHADOW schedules exposed.'}
    Assert-Status $unconfirmedShadowDns 400 'ASTAT SHADOW requires explicit confirmation before a public DNS request'
    $outOfScopeShadowDns=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/dns-snapshots") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org","type":"A","confirmedExternalLookup":true}'
    Assert-Status $outOfScopeShadowDns 403 'ASTAT SHADOW denies DNS targets outside the active operation scope before a provider request'
    $unconfirmedShadowCertificate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/certificate-snapshots") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org","confirmedExternalLookup":false}'
    Assert-Status $unconfirmedShadowCertificate 400 'ASTAT SHADOW requires explicit confirmation before a public CT request'
    $outOfScopeShadowCertificate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/certificate-snapshots") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org","confirmedExternalLookup":true}'
    Assert-Status $outOfScopeShadowCertificate 403 'ASTAT SHADOW denies CT targets outside the active operation scope before a provider request'
    $originalScope=Read-Sql "SELECT encode(convert_to(authorized_scope,'UTF8'),'hex') FROM astatradon.black_ops_operations WHERE id='$operationId'"
    try {
        Invoke-Sql "UPDATE astatradon.black_ops_operations SET authorized_scope=authorized_scope||';example.org' WHERE id='$operationId'"
        $scheduleRequest=@{domain='example.org';type='TXT';intervalMinutes=15;expiresAt=[DateTimeOffset]::UtcNow.AddHours(1).ToString('O');confirmedExternalLookup=$true}|ConvertTo-Json
        $createdSchedule=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $scheduleRequest
        Assert-Status $createdSchedule 200 'SHADOW creates an explicitly approved scoped schedule'
        $scheduleId=($createdSchedule.Content|ConvertFrom-Json).id
        $schedules=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/shadow/schedules") -SkipCertificateCheck -Headers $outsiderHeaders)
        if(@($schedules|Where-Object {$_.id -eq $scheduleId}).Count -ne 1){throw 'Schedule missing from authorized list.'}
        $stopped=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/schedules/$scheduleId") -Method Delete -SkipCertificateCheck -Headers $outsiderHeaders
        Assert-Status $stopped 204 'SHADOW schedule can be stopped'
        if((Read-Sql "SELECT enabled FROM astatradon.black_ops_shadow_schedules WHERE id='$scheduleId'") -ne 'f'){throw 'Stopped schedule remains enabled.'}
        # Hold the account lock while a scheduled authorization is waiting.
        # Insert a moderation row before releasing the lock to exercise the fresh snapshot.
        $moderationSchedule=[guid]::NewGuid().ToString()
        $observationBaseline=Read-Sql "SELECT count(*) FROM astatradon.black_ops_shadow_dns_observations WHERE operation='$operationId' AND actor='$outsiderFixtureId'"
        $moderationSql=Join-Path $tempDirectory "shadow-moderation-$moderationSchedule.sql"
        $moderationProcess=$null
        try {
            # Insert before taking the account lock because the actor foreign key
            # also acquires a key-share lock on the account.
            Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_schedules(id,operation,actor,domain,record_type,interval_minutes,expires_at,enabled) VALUES('$moderationSchedule','$operationId','$outsiderFixtureId','example.org','MX',15,now()+interval '1 hour',false)"
            $waitForShadow = @'
DO $$ /* shadow_moderation_fixture */
BEGIN
  FOR i IN 1..240 LOOP
    PERFORM pg_stat_clear_snapshot();
    EXIT WHEN EXISTS(SELECT 1 FROM pg_stat_activity
      WHERE wait_event_type='Lock' AND query LIKE 'SELECT s.id FROM astatradon.black_ops_shadow_schedules s%');
    PERFORM pg_sleep(0.25);
  END LOOP;
  PERFORM pg_sleep(3);
END $$;
'@
            Set-Content -LiteralPath $moderationSql -Encoding ascii -Value @(
                "BEGIN; SELECT id FROM astatradon.accounts WHERE id='$outsiderFixtureId' FOR UPDATE;"
                "INSERT INTO astatradon.moderation_state(account,blocked) VALUES('$outsiderFixtureId',true) ON CONFLICT(account) DO UPDATE SET blocked=true;"
                $waitForShadow
                "COMMIT;"
            )
            $startArgs=@{FilePath=$Psql;ArgumentList=@('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f',$moderationSql);PassThru=$true}
            if($IsWindows){$startArgs.WindowStyle='Hidden'}
            $moderationProcess=Start-Process @startArgs
            $readyDeadline=[DateTimeOffset]::UtcNow.AddSeconds(12)
            do {
                if($moderationProcess.HasExited){throw 'Moderation fixture exited early.'}
                $ready=Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE state='active' AND query LIKE 'DO %shadow_moderation_fixture%'"
                if($ready -eq '1'){break}
                Start-Sleep -Milliseconds 200
            } while([DateTimeOffset]::UtcNow -lt $readyDeadline)
            if($ready -ne '1'){throw 'Moderation fixture lock was not established.'}
            Invoke-Sql "UPDATE astatradon.black_ops_shadow_schedules SET enabled=true,next_at=now() WHERE id='$moderationSchedule'"
            $waitDeadline=[DateTimeOffset]::UtcNow.AddSeconds(75)
            do {
                $waiting=Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE wait_event_type='Lock' AND query LIKE 'SELECT s.id FROM astatradon.black_ops_shadow_schedules s%'"
                if([int]$waiting -gt 0){break}
                Start-Sleep -Milliseconds 250
            } while([DateTimeOffset]::UtcNow -lt $waitDeadline)
            if([int]$waiting -eq 0){throw 'SHADOW authorization did not wait for the account lock.'}
            if(!$moderationProcess.WaitForExit(95000)){throw 'Moderation fixture did not finish.'}
            $moderationProcess.WaitForExit()
            # ExitCode can be unavailable for a process started on Unix.
            # Verify the committed database state from an independent connection.
            if((Read-Sql "SELECT blocked FROM astatradon.moderation_state WHERE account='$outsiderFixtureId'") -ne 't'){throw 'Moderation fixture failed to commit.'}
            $stopDeadline=[DateTimeOffset]::UtcNow.AddSeconds(50)
            do {
                $enabled=Read-Sql "SELECT enabled FROM astatradon.black_ops_shadow_schedules WHERE id='$moderationSchedule'"
                if($enabled -eq 'f'){break}
                Start-Sleep -Seconds 1
            } while([DateTimeOffset]::UtcNow -lt $stopDeadline)
            $observationCount=Read-Sql "SELECT count(*) FROM astatradon.black_ops_shadow_dns_observations WHERE operation='$operationId' AND actor='$outsiderFixtureId'"
            if($enabled -ne 'f' -or $observationCount -ne $observationBaseline){throw "Blocked SHADOW fixture: enabled=$enabled observations=$observationCount baseline=$observationBaseline"}
            Write-Output 'PASS SHADOW denies an actor blocked while authorization waits for the account lock'
        } finally {
            if($moderationProcess -and !$moderationProcess.HasExited){$moderationProcess.WaitForExit(95000)|Out-Null}
            Invoke-Sql "DELETE FROM astatradon.moderation_state WHERE account='$outsiderFixtureId'"
        }
        # A revoked/nonmember actor must never trigger an external lookup.
        $revokedSchedule=[guid]::NewGuid().ToString()
        Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_schedules(id,operation,actor,domain,record_type,interval_minutes,expires_at) VALUES('$revokedSchedule','$operationId','$fixtureId','example.org','AAAA',15,now()+interval '1 hour')"
        $deadline=[DateTimeOffset]::UtcNow.AddSeconds(50)
        do {
            Start-Sleep -Seconds 2
            $enabled=Read-Sql "SELECT enabled FROM astatradon.black_ops_shadow_schedules WHERE id='$revokedSchedule'"
        } while($enabled -eq 't' -and [DateTimeOffset]::UtcNow -lt $deadline)
        if($enabled -ne 'f'){throw 'SHADOW worker failed to disable a schedule for a nonmember.'}
        if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_shadow_dns_observations o JOIN astatradon.black_ops_shadow_dns_targets t ON t.id=o.target WHERE o.operation='$operationId' AND o.actor='$fixtureId' AND t.domain='example.org' AND t.record_type='AAAA'") -ne '0'){throw 'Revoked actor produced a DNS observation.'}
        $ctSchedule=[guid]::NewGuid().ToString()
        Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_schedules(id,operation,actor,domain,record_type,interval_minutes,expires_at) VALUES('$ctSchedule','$operationId','$fixtureId','example.org','CT',15,now()+interval '1 hour')"
        $deadline=[DateTimeOffset]::UtcNow.AddSeconds(50)
        do {
            Start-Sleep -Seconds 2
            $enabled=Read-Sql "SELECT enabled FROM astatradon.black_ops_shadow_schedules WHERE id='$ctSchedule'"
        } while($enabled -eq 't' -and [DateTimeOffset]::UtcNow -lt $deadline)
        if($enabled -ne 'f' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_shadow_ct_observations WHERE operation='$operationId' AND actor='$fixtureId'") -ne '0'){throw 'Revoked actor produced a CT observation or retained a schedule.'}
    } finally {
        if($originalScope -notmatch '^[0-9a-f]+$'){throw 'Invalid saved scope'}
        Invoke-Sql "UPDATE astatradon.black_ops_operations SET authorized_scope=convert_from(decode('$originalScope','hex'),'UTF8') WHERE id='$operationId'"
    }
    $nonmemberShadowHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberShadowHistory 403 'ASTAT SHADOW history is limited to assigned operation members'
    $invalidShadowType=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?type=INVALID") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidShadowType 400 'ASTAT SHADOW rejects unsupported history types'
    $invalidShadowDomain=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?domain=invalid%2Fname") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidShadowDomain 400 'ASTAT SHADOW rejects invalid history domains'
    $invalidShadowOffset=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidShadowOffset 400 'SHADOW history rejects negative offsets'
    $pastShadowHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?offset=100") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $pastShadowHistory 200 'SHADOW history accepts a later page'
    if($pastShadowHistory.Content.Trim() -ne '[]'){throw 'SHADOW history returned unexpected later records.'}
    $filteredShadowHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?domain=missing.example.org&type=CT") -SkipCertificateCheck -Headers $outsiderHeaders
    if($filteredShadowHistory.Content.Trim() -ne '[]'){throw 'Filtered SHADOW history returned unrelated records.'}
    $filteredForeignShadow=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?type=CT") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $filteredForeignShadow 403 'Filtered SHADOW history preserves operation membership'

    $shadowTargetId=[guid]::NewGuid().ToString()
    $shadowFixtureJson='[{"id":"123","issuer":"Fixture CA","names":["example.org"],"notAfter":"2027-01-01"}]'
    Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_ct_targets(id,operation,domain) VALUES('$shadowTargetId','$operationId','example.org'); INSERT INTO astatradon.black_ops_shadow_ct_observations(target,operation,actor,content_hash,records,change_kind) VALUES('$shadowTargetId','$operationId','$otherFixtureId',repeat('A',64),'$shadowFixtureJson'::jsonb,'baseline')"
    $ctHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/shadow/history?domain=example.org&type=CT") -SkipCertificateCheck -Headers $outsiderHeaders)
    if($ctHistory.Count -ne 1 -or $ctHistory[0].records.Count -ne 1){throw 'CT history did not return the saved record.'}
    $ctRecord=@($ctHistory[0].records)[0]|ConvertFrom-Json
    if($ctRecord.issuer -ne 'Fixture CA' -or $ctRecord.names[0] -ne 'example.org'){throw 'CT history lost certificate identity fields.'}
    # A mismatched target/operation pair must never expose another operation's domain.
    $dnsShadowTarget=[guid]::NewGuid().ToString()
    Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_dns_targets(id,operation,domain,record_type) VALUES('$dnsShadowTarget','$operationId','example.org','A'); INSERT INTO astatradon.black_ops_shadow_dns_observations(target,operation,actor,content_hash,records,change_kind,dns_status) VALUES('$dnsShadowTarget','$operationId','$otherFixtureId',repeat('C',64),ARRAY[]::text[],'baseline',3)"
    $dnsShadowHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/shadow/history?domain=example.org&type=A") -SkipCertificateCheck -Headers $outsiderHeaders)
    if($dnsShadowHistory.Count -eq 1 -and $dnsShadowHistory[0] -is [array]){$dnsShadowHistory=@($dnsShadowHistory[0])}
    if($dnsShadowHistory.Count -ne 1 -or $dnsShadowHistory[0].dnsStatus -ne 3){throw 'SHADOW DNS history lost the DNS response code.'}
    $shadowCursor=$dnsShadowHistory[0]
    $shadowTime=[uri]::EscapeDataString(([DateTimeOffset]$shadowCursor.observedAt).ToUniversalTime().ToString('O'))
    $shadowCursorUrl=$base+"black-ops/operations/$operationId/shadow/history?domain=example.org&type=A&beforeTime=$shadowTime&beforeId=$($shadowCursor.id)&beforeType=A"
    $shadowOlder=Invoke-WebRequest $shadowCursorUrl -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $shadowOlder 200 'SHADOW keyset cursor accepted'
    if(@($shadowOlder.Content|ConvertFrom-Json|Where-Object {$_.id -eq $shadowCursor.id -and $_.type -eq 'A'}).Count -ne 0){throw 'SHADOW keyset cursor repeated boundary.'}
    $partialShadowCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?beforeId=1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $partialShadowCursor 400 'SHADOW rejects incomplete keyset cursor'
    if($ctHistory[0].dnsStatus -ne $null){throw 'CT history must not report a DNS response code.'}
    $foreignShadowTarget=[guid]::NewGuid().ToString()
    Invoke-Sql "INSERT INTO astatradon.black_ops_shadow_ct_targets(id,operation,domain) VALUES('$foreignShadowTarget','$secondOperationId','foreign.example.org'); INSERT INTO astatradon.black_ops_shadow_ct_observations(target,operation,actor,content_hash,records,change_kind) VALUES('$foreignShadowTarget','$operationId','$otherFixtureId',repeat('B',64),'$shadowFixtureJson'::jsonb,'baseline')"
    $boundResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/shadow/history?domain=foreign.example.org&type=CT") -SkipCertificateCheck -Headers $outsiderHeaders
    $boundShadow=ConvertFrom-Json -InputObject $boundResponse.Content -NoEnumerate
    if($boundShadow.Count -ne 0){throw 'SHADOW history exposed a target belonging to another operation.'}
    Write-Output 'PASS SHADOW CT history preserves certificate issuer and names'


    $outOfScopeThreatFox=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/threatfox") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"198.51.100.10","confirmedExternalLookup":true}'
    Assert-Status $outOfScopeThreatFox 403 'BLACK OPS scoped IOC lookup denies an indicator outside the active operation scope before making a provider request'
    $outOfScopeUrlhaus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/urlhaus") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"https://example.org/sample","confirmedExternalLookup":true}'
    Assert-Status $outOfScopeUrlhaus 403 'BLACK OPS scoped URLhaus denies an indicator outside the active operation scope before making a provider request'
    $outOfScopeVirusTotal=Invoke-WebRequest ($base+"black-ops/operations/$operationId/ioc/virustotal") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"ioc":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","confirmedExternalLookup":true}'
    Assert-Status $outOfScopeVirusTotal 403 'BLACK OPS scoped VirusTotal denies a SHA-256 outside the active operation scope before making a provider request'
    $legacyDnsQuery=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/dns?domain=example.org&type=A") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $legacyDnsQuery 405 'BLACK OPS scoped DNS does not accept identifier-bearing GET query strings'
    $outOfScopeRdap=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/rdap/domain") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org"}'
    Assert-Status $outOfScopeRdap 403 'BLACK OPS scoped RDAP denies a valid public domain outside the active operation scope before contacting IANA or a registry'
    $outOfScopeCertificates=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/certificates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"domain":"example.org"}'
    Assert-Status $outOfScopeCertificates 403 'BLACK OPS scoped Certificate Transparency denies a domain outside the active operation scope before contacting crt.sh'
    $outOfScopeRipe=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/ripe/ip") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"address":"1.1.1.1"}'
    Assert-Status $outOfScopeRipe 403 'BLACK OPS scoped RIPEstat denies a public IP outside the active operation scope before making a provider request'
    $outOfScopePtr=Invoke-WebRequest ($base+"black-ops/operations/$operationId/recon/ptr") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"address":"1.1.1.1"}'
    Assert-Status $outOfScopePtr 403 'BLACK OPS scoped PTR denies a public IP outside the active operation scope before making a provider request'
    $approvalHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($approvalHistory|Where-Object{$_.action -eq 'approval_requested'}).Count -ne 1 -or @($approvalHistory|Where-Object{$_.action -eq 'approval_decided'}).Count -ne 1){throw 'Approval request and independent decision were not recorded in operation audit history.'}
    $evidenceBytes=[Text.Encoding]::UTF8.GetBytes('Black Vault test evidence bytes')
    $evidenceHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($evidenceBytes))
    $materialBody=@{title='Preserve source record';sourceLabel='Public advisory test fixture';sourceReference='fixture:public-advisory-01';summary='The advisory reports a versioned issue in a test-owned product.';confidence=4;classification='fact';sha256=$evidenceHash}|ConvertTo-Json -Compress
    $materialCreated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $materialBody
    Assert-Status $materialCreated 201 'BLACK OPS operation member can submit a scoped sourced material record'
    $materialId=[string]($materialCreated.Content|ConvertFrom-Json).id
    $materialComment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/comments") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Analyst note: independently verify the source timestamp.'}|ConvertTo-Json -Compress)
    Assert-Status $materialComment 201 'BLACK OPS member can add an attributed material discussion comment'
    $materialCommentId=[string]($materialComment.Content|ConvertFrom-Json).id
    $materialComments=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/comments") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($materialComments|Where-Object{$_.id -eq $materialCommentId -and -not [string]::IsNullOrWhiteSpace($_.author) -and $_.body -eq 'Analyst note: independently verify the source timestamp.'}).Count -ne 1){throw 'Material comment history did not persist its author and body.'}
    $nonmemberMaterialComments=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/comments") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberMaterialComments 403 'A nonmember cannot read material discussion'
    $invalidMaterialComment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/comments") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='   '}|ConvertTo-Json -Compress)
    Assert-Status $invalidMaterialComment 400 'BLACK OPS rejects empty material comments'
    $initialCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $outsiderHeaders
    if($initialCustody.verified -ne $true -or @($initialCustody.events).Count -ne 1 -or $initialCustody.events[0].action -ne 'submitted'){throw 'BLACK OPS material submission did not create a verifiable initial custody event.'}
    $nonmemberCustody=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberCustody 403 'BLACK OPS custody history denies a nonmember even with ReadMaterials'
    $memberMaterials=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($memberMaterials|Where-Object{$_.id -eq $materialId -and $_.confidence -eq 4 -and $_.classification -eq 'fact' -and $_.sha256 -eq $evidenceHash -and $_.reviewStatus -eq 'pending'}).Count -ne 1){throw 'Member material view lost its source, confidence, classification, integrity hash or pending review.'}
    $nonmemberMaterials=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberMaterials 403 'A nonmember cannot read operation materials'
    $mismatchedBytes=[Text.Encoding]::UTF8.GetBytes('Different evidence bytes')
    $missingDigest=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fileName='missing digest.txt';contentBase64=[Convert]::ToBase64String($evidenceBytes);sha256=$null}|ConvertTo-Json -Compress)
    Assert-Status $missingDigest 400 'Black Vault requires the verified attachment digest'
    $mismatchedUpload=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fileName='mismatched fixture.txt';contentBase64=[Convert]::ToBase64String($mismatchedBytes);sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($mismatchedBytes))}|ConvertTo-Json -Compress)
    Assert-Status $mismatchedUpload 409 'Black Vault rejects attachment bytes that differ from the material SHA-256'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_files WHERE material='$materialId'") -ne '0' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_custody WHERE material='$materialId'") -ne '1'){throw 'Rejected digest mismatch changed attachment or custody history.'}
    Write-Output 'PASS Black Vault digest mismatch leaves attachment storage and custody history unchanged'
    $fileUploadBody=@{fileName='evidence fixture.txt';contentBase64=[Convert]::ToBase64String($evidenceBytes);sha256=$evidenceHash}|ConvertTo-Json -Compress
    $fileUpload=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $fileUploadBody
    $fileUploadResult=$fileUpload.Content|ConvertFrom-Json
    if([int]$fileUpload.StatusCode -ne 201 -or $fileUploadResult.encryptedAtRest -ne $true -or $fileUploadResult.sha256 -ne $evidenceHash -or $fileUploadResult.encryptionKeyId -ne 'key-b'){throw 'Black Vault file upload did not report encrypted storage, the active key ID, and the server-computed digest.'}
    $materialsWithFile=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($materialsWithFile|Where-Object{$_.id -eq $materialId -and $_.hasFile -eq $true -and $_.fileEncryptionKeyId -eq 'key-b'}).Count -ne 1){throw 'Operation material inventory did not show the encrypted attachment key ID to its authorized member.'}
    $keyUsage=Invoke-RestMethod ($base+'black-ops/vault/key-usage') -SkipCertificateCheck -Headers $otherHeaders
    if($keyUsage.activeKeyId -ne 'key-b' -or @($keyUsage.keys|Where-Object{$_.keyId -eq 'key-b' -and $_.configured -eq $true -and $_.active -eq $true -and $_.fileCount -eq 2}).Count -ne 1 -or @($keyUsage.keys|Where-Object{$_.keyId -eq 'key-a' -and $_.configured -eq $true -and $_.active -eq $false -and $_.fileCount -eq 0}).Count -ne 1 -or ($keyUsage|ConvertTo-Json -Depth 5) -match 'base64|ciphertext|materialId'){throw 'Black Vault key usage did not expose safe counts and configured/active IDs without key material or evidence details.'}
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=ARRAY['ReadMaterials'] WHERE account='$fixtureId'"
    $deniedKeyUsage=Invoke-WebRequest ($base+'black-ops/vault/key-usage') -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $deniedKeyUsage 403 'Black Vault key usage is restricted to BLACK OPS managers'
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$fixtureId'"
    $downloadedEvidence=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/file") -SkipCertificateCheck -Headers $outsiderHeaders
    if($downloadedEvidence.fileName -ne 'evidence fixture.txt' -or $downloadedEvidence.sha256 -ne $evidenceHash -or $downloadedEvidence.contentBase64 -ne [Convert]::ToBase64String($evidenceBytes)){throw 'Black Vault encrypted file round trip changed its name, bytes or digest.'}
    $retentionUrl=$base+"black-ops/operations/$operationId/materials/$materialId/retention"
    $initialRetention=Invoke-RestMethod $retentionUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if($initialRetention.configured){throw 'Retention must start unconfigured.'}
    $retentionBody=@{reviewDueAt='2020-01-01T00:00:00Z';legalHold=$false;reason='Scheduled evidence retention review'}|ConvertTo-Json -Compress
    $deniedRetention=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $retentionBody
    Assert-Status $deniedRetention 403 'Only operation leads may change retention'
    $invalidRetention=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reviewDueAt='2020-01-01T00:00:00Z';legalHold=$false;reason='short'}|ConvertTo-Json -Compress)
    Assert-Status $invalidRetention 400 'Retention requires a reason'
    $initialMissing=Invoke-RestMethod ($base+"black-ops/operations/$operationId/retention-unconfigured") -SkipCertificateCheck -Headers $outsiderHeaders
    if(@($initialMissing.items|Where-Object{$_.materialId -eq $materialId}).Count -ne 1){throw 'Unconfigured material missing from list.'}
    $savedRetention=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $retentionBody
    Assert-Status $savedRetention 200 'Lead schedules retention review'
    $coverage=Invoke-RestMethod ($base+"black-ops/operations/$operationId/retention-reviews") -SkipCertificateCheck -Headers $outsiderHeaders
    if($null -eq $coverage.unconfigured -or $coverage.unconfigured -lt 0){throw 'Retention coverage count missing.'}
    if($null -eq $coverage.held -or $null -eq $coverage.due -or $null -eq $coverage.scheduled -or
       $coverage.held -lt 0 -or $coverage.due -lt 1 -or $coverage.scheduled -lt 0){throw 'Retention status counts missing or invalid.'}
    $missingUrl=$base+"black-ops/operations/$operationId/retention-unconfigured"
    $missingBefore=Invoke-RestMethod $missingUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if(@($missingBefore.items|Where-Object{$_.materialId -eq $materialId}).Count -ne 0){throw 'Configured material listed as missing.'}
    $missingDenied=Invoke-WebRequest $missingUrl -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $missingDenied 403 'Nonmembers cannot list unconfigured retention'
    $missingNext=Invoke-RestMethod ($missingUrl+"?afterId=$materialId") -SkipCertificateCheck -Headers $outsiderHeaders
    if(@($missingNext.items|Where-Object{$_.materialId -eq $materialId}).Count -ne 0){throw 'Unconfigured cursor repeated boundary.'}
    $dueRetention=Invoke-RestMethod $retentionUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if(!$dueRetention.reviewDue -or $dueRetention.legalHold){throw 'Due retention review not reported.'}
    $dueList=Invoke-RestMethod ($base+"black-ops/operations/$operationId/retention-reviews") -SkipCertificateCheck -Headers $outsiderHeaders
    if(@($dueList.items|Where-Object{$_.materialId -eq $materialId}).Count -ne 1){throw 'Due review missing from operation list.'}
    $dueCursor=$dueList.items | Select-Object -First 1
    $cursorTime=[uri]::EscapeDataString(([DateTimeOffset]$dueCursor.reviewDueAt).ToUniversalTime().ToString('O'))
    $dueNext=Invoke-RestMethod ($base+"black-ops/operations/$operationId/retention-reviews?afterTime=$cursorTime&afterId=$($dueCursor.materialId)") -SkipCertificateCheck -Headers $outsiderHeaders
    if(@($dueNext.items|Where-Object{$_.materialId -eq $dueCursor.materialId}).Count -ne 0){throw 'Retention cursor repeated the boundary item.'}
    $invalidDueCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/retention-reviews?afterId=$($dueCursor.materialId)") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidDueCursor 400 'Retention cursor requires both time and ID'
    $foreignDue=Invoke-WebRequest ($base+"black-ops/operations/$operationId/retention-reviews") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $foreignDue 403 'Nonmembers cannot list due reviews'
    $missingVersion=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $retentionBody
    Assert-Status $missingVersion 409 'Existing retention requires a version'
    $holdBody=@{reviewDueAt='2020-01-01T00:00:00Z';legalHold=$true;reason='Preserve for legal review';expectedUpdatedAt=$dueRetention.updatedAt}|ConvertTo-Json -Compress
    $heldRetention=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $holdBody
    Assert-Status $heldRetention 200 'Lead records retention hold'
    $held=Invoke-RestMethod $retentionUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if(!$held.legalHold -or $held.reviewDue){throw 'Retention hold not reflected.'}
    $savedHoldVersion=($heldRetention.Content|ConvertFrom-Json).updatedAt
    if(!$savedHoldVersion -or [DateTimeOffset]$savedHoldVersion -ne [DateTimeOffset]$held.updatedAt -or
       [DateTimeOffset]$held.updatedAt -le [DateTimeOffset]$dueRetention.updatedAt){throw 'Retention version did not advance or match the saved value.'}
    $heldList=Invoke-RestMethod ($base+"black-ops/operations/$operationId/retention-reviews") -SkipCertificateCheck -Headers $outsiderHeaders
    if($heldList.held -ne ($coverage.held+1) -or $heldList.due -ne ($coverage.due-1)){throw 'Retention counts did not reflect hold.'}
    if(@($heldList.items|Where-Object{$_.materialId -eq $materialId}).Count -ne 0){throw 'Held material appeared in due reviews.'}
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='material_retention_updated'") -ne '2'){throw 'Retention changes were not audited.'}
    $staleEditBody=@{reviewDueAt='2020-01-02T00:00:00Z';legalHold=$true;reason='Stale schedule edit';expectedUpdatedAt=$dueRetention.updatedAt}|ConvertTo-Json -Compress
    $staleEdit=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $staleEditBody
    Assert-Status $staleEdit 409 'Stale retention edits rejected even when hold remains enabled'
    $afterStale=Invoke-RestMethod $retentionUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if(!$afterStale.legalHold -or $afterStale.updatedAt -ne $held.updatedAt){throw 'Stale retention edit changed policy.'}
    $unconfirmedRelease=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $retentionBody
    Assert-Status $unconfirmedRelease 409 'Legal hold release requires confirmation'
    $stillHeld=Invoke-RestMethod $retentionUrl -SkipCertificateCheck -Headers $outsiderHeaders
    if(!$stillHeld.legalHold){throw 'Unconfirmed release changed hold.'}
    $staleRelease=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reviewDueAt='2020-01-01T00:00:00Z';legalHold=$false;reason='Legal review completed';confirmHoldRelease=$true;expectedUpdatedAt='2000-01-01T00:00:00Z'}|ConvertTo-Json -Compress)
    Assert-Status $staleRelease 409 'Stale legal hold confirmation rejected'
    $releaseBody=@{reviewDueAt='2020-01-01T00:00:00Z';legalHold=$false;reason='Legal review completed';confirmHoldRelease=$true;expectedUpdatedAt=$held.updatedAt}|ConvertTo-Json -Compress
    $released=Invoke-WebRequest $retentionUrl -Method Put -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $releaseBody
    Assert-Status $released 200 'Confirmed legal hold release'
    $retentionCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $outsiderHeaders
    if(!$retentionCustody.verified -or @($retentionCustody.events|Where-Object {$_.action -eq 'retention_updated'}).Count -ne 3){throw 'Retention decisions missing from verified custody chain.'}
    Write-Output 'PASS Black Vault retention scheduling, hold and authorization'
    $nonLeadRekey=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file/rekey") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{reason='Unauthorized nonlead key rotation probe'}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadRekey 403 'Black Vault key re-encryption is denied to a nonlead'
    $invalidRekey=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file/rekey") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='short'}|ConvertTo-Json -Compress)
    Assert-Status $invalidRekey 400 'Black Vault key re-encryption requires an auditable reason'
    $rekeyedEvidence=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file/rekey") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{reason='Scheduled test key rotation'}|ConvertTo-Json -Compress)
    $rekeyedEvidenceResult=$rekeyedEvidence.Content|ConvertFrom-Json
    if([int]$rekeyedEvidence.StatusCode -ne 200 -or $rekeyedEvidenceResult.encryptionKeyId -ne 'key-b' -or $rekeyedEvidenceResult.sha256 -ne $evidenceHash){throw 'Black Vault re-encryption did not retain the exact evidence digest and active key ID.'}
    $verifiedAfterRekey=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/file") -SkipCertificateCheck -Headers $outsiderHeaders
    if($verifiedAfterRekey.fileName -ne 'evidence fixture.txt' -or $verifiedAfterRekey.sha256 -ne $evidenceHash -or $verifiedAfterRekey.contentBase64 -ne [Convert]::ToBase64String($evidenceBytes)){throw 'Black Vault evidence could not be downloaded intact after re-encryption.'}
    $parallelDownloads=@(1..4|ForEach-Object -Parallel { Invoke-RestMethod ($using:base+"black-ops/operations/$using:operationId/materials/$using:materialId/file") -SkipCertificateCheck -Headers $using:outsiderHeaders } -ThrottleLimit 4)
    if($parallelDownloads.Count -ne 4 -or @($parallelDownloads|Where-Object{$_.fileName -ne 'evidence fixture.txt' -or $_.sha256 -ne $evidenceHash -or $_.contentBase64 -ne [Convert]::ToBase64String($evidenceBytes)}).Count -ne 0){throw 'Concurrent Black Vault downloads did not all return the verified original attachment.'}
    Write-Output 'PASS Four concurrent Black Vault downloads return the verified attachment'
    $fileCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $outsiderHeaders
    if($fileCustody.verified -ne $true -or @($fileCustody.events).Count -ne 12 -or $fileCustody.events[1].action -ne 'file_attached' -or $fileCustody.events[1].detail -notlike "*SHA-256 $evidenceHash*" -or $fileCustody.events[2].action -ne 'file_downloaded' -or $fileCustody.events[2].detail -notlike "*SHA-256 $evidenceHash*" -or $fileCustody.events[6].action -ne 'file_rekeyed' -or $fileCustody.events[6].detail -notlike "*Scheduled test key rotation*" -or @($fileCustody.events[7..11]|Where-Object{$_.action -ne 'file_downloaded'}).Count -ne 0){throw 'Black Vault attachment, concurrent downloads, re-encryption and download did not extend a valid serialized custody chain.'}
    $nonmemberEvidence=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberEvidence 403 'Black Vault file download denies a nonmember'
    $fileHashMismatch=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fileName='other.txt';contentBase64=[Convert]::ToBase64String($evidenceBytes);sha256=('0'*64)}|ConvertTo-Json -Compress)
    Assert-Status $fileHashMismatch 400 'Black Vault rejects a caller supplied digest that does not match uploaded bytes'
    $nonLeadMaterialReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Analyst review denial probe'}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadMaterialReview 403 'A nonlead cannot review submitted operation material'
    $materialReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/review") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Source context and integrity reference reviewed'}|ConvertTo-Json -Compress)
    Assert-Status $materialReview 200 'BLACK OPS lead can review a different member material submission'
    Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET reviewed_by=submitted_by WHERE id='$materialId';"
    try {
        $selfReviewedMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/reporting") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Legacy self-reviewed material reference.';materialId=$materialId}|ConvertTo-Json -Compress)
        Assert-Status $selfReviewedMessage 400 'Room messages reject self-reviewed legacy materials'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET reviewed_by='$otherFixtureId' WHERE id='$materialId';"
    }
    $linkedMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/reporting") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Reviewed material reference fixture.';materialId=$materialId}|ConvertTo-Json -Compress)
    Assert-Status $linkedMessage 201 'Accepted operation material can be referenced in a message'
    $linkedId=($linkedMessage.Content|ConvertFrom-Json).id
    $linkedList=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/messages/reporting") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($linkedList|Where-Object{$_.id -eq $linkedId -and $_.materialId -eq $materialId}).Count -ne 1){throw 'Material reference was not returned to an authorized member.'}
    $foreignLink=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages/reporting") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{body='Foreign reference probe.';materialId=$secondMaterialId}|ConvertTo-Json -Compress)
    Assert-Status $foreignLink 400 'Messages reject material from another operation'
    $reviewedCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $otherHeaders
    if($reviewedCustody.verified -ne $true -or @($reviewedCustody.events).Count -ne 13 -or $reviewedCustody.events[12].action -ne 'accepted'){throw 'BLACK OPS review did not extend a verifiable custody chain after attachment re-encryption and access.'}
    Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET reviewed_by=submitted_by WHERE id='$materialId';"
    try {
        $selfReviewedTransfer=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfer") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{destinationOperation=$secondOperationId;reason='Reject non-independent source review';includeAttachment=$false}|ConvertTo-Json -Compress)
        Assert-Status $selfReviewedTransfer 409 'Transfer rejects a legacy self-reviewed source'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET reviewed_by='$otherFixtureId' WHERE id='$materialId';"
    }
    $transferFixture=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfer") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{destinationOperation=$secondOperationId;reason='Verify outgoing transfer history fixture';includeAttachment=$true}|ConvertTo-Json -Compress)
    Assert-Status $transferFixture 201 'Transfer accepted fixture with attachment'
    $destinationMaterialId=[string]($transferFixture.Content|ConvertFrom-Json).id
    $visibleTransfers=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/transfers") -SkipCertificateCheck -Headers $otherHeaders)
    if($visibleTransfers.Count -ne 1 -or $visibleTransfers[0].destinationMaterial -ne $destinationMaterialId -or $visibleTransfers[0].reviewStatus -ne 'pending'){throw 'Outgoing transfer history did not return the destination review state.'}
    $cursorTransfers=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?cursor=true") -SkipCertificateCheck -Headers $otherHeaders)
    if($cursorTransfers.Count -ne 1 -or $cursorTransfers[0].destinationMaterial -ne $destinationMaterialId){throw 'Transfer cursor first page mismatch.'}
    $afterTransferResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?cursor=true&afterId=$destinationMaterialId") -SkipCertificateCheck -Headers $otherHeaders
    $afterTransfer=@($afterTransferResponse.Content | ConvertFrom-Json)
    if($afterTransfer.Count -ne 0){throw 'Transfer cursor did not resume.'}
    $mixedTransfer=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?cursor=true&offset=0") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $mixedTransfer 400 'Mixed transfer pagination rejected'
    $unknownTransfer=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?cursor=true&afterId=$([Guid]::NewGuid())") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $unknownTransfer 409 'Unknown transfer cursor rejected'
    $nextTransferResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?offset=1") -SkipCertificateCheck -Headers $otherHeaders
    $nextTransfers=ConvertFrom-Json -InputObject $nextTransferResponse.Content -NoEnumerate
    if($nextTransfers.Count -ne 0){throw 'Transfer pagination returned an already displayed record.'}
    $invalidTransferOffset=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidTransferOffset 400 'Transfer history rejects negative offsets'
    $hiddenResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/transfers") -SkipCertificateCheck -Headers $outsiderHeaders
    $hiddenTransfers=ConvertFrom-Json -InputObject $hiddenResponse.Content -NoEnumerate
    if($hiddenTransfers.Count -ne 0){throw 'Outgoing transfer history exposed a destination outside the viewer membership.'}
    $foreignTransfers=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/materials/$materialId/transfers") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $foreignTransfers 403 'Outgoing transfer history binds material to source operation'
    $reviewedMaterials=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($reviewedMaterials|Where-Object{$_.id -eq $materialId -and $_.reviewStatus -eq 'accepted' -and $_.reviewReason -like '*integrity reference reviewed*' -and $_.canReview -eq $false}).Count -ne 1){throw 'Lead review result or reason was not persisted to the member-visible material record.'}
    Invoke-Sql "DO `$audit`$ BEGIN BEGIN UPDATE astatradon.black_ops_material_custody SET detail='tampered' WHERE material='$materialId' AND sequence_no=1; RAISE EXCEPTION 'custody UPDATE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; BEGIN DELETE FROM astatradon.black_ops_material_custody WHERE material='$materialId' AND sequence_no=1; RAISE EXCEPTION 'custody DELETE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; BEGIN TRUNCATE astatradon.black_ops_material_custody; RAISE EXCEPTION 'custody TRUNCATE unexpectedly succeeded'; EXCEPTION WHEN object_not_in_prerequisite_state THEN NULL; END; END `$audit`$"
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_material_custody WHERE material='$materialId'") -ne '13'){throw 'Black Vault custody history changed after direct UPDATE, DELETE, or TRUNCATE attempts.'}
    Write-Output 'PASS Black Vault custody rows reject direct UPDATE, DELETE and TRUNCATE'
    Invoke-Sql "BEGIN; ALTER TABLE astatradon.black_ops_material_custody DISABLE TRIGGER black_ops_material_custody_immutable_rows; UPDATE astatradon.black_ops_material_custody SET detail=detail || ' (tampered fixture)' WHERE material='$materialId' AND sequence_no=1; ALTER TABLE astatradon.black_ops_material_custody ENABLE TRIGGER black_ops_material_custody_immutable_rows; COMMIT;"
    $tamperedFileDownload=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $tamperedFileDownload 503 'Black Vault refuses file access when the persisted custody chain is tampered'
    $tamperedCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $otherHeaders
    if($tamperedCustody.verified -ne $false -or @($tamperedCustody.events).Count -ne 13){throw 'Black Vault did not detect the tampered event or appended another event after integrity verification failed.'}
    Write-Output 'PASS Black Vault detects persisted custody tampering and fails closed without appending a new event'
    Invoke-Sql "BEGIN; ALTER TABLE astatradon.black_ops_material_custody DISABLE TRIGGER black_ops_material_custody_immutable_rows; UPDATE astatradon.black_ops_material_custody SET detail=replace(detail,' (tampered fixture)','') WHERE material='$materialId' AND sequence_no=1; ALTER TABLE astatradon.black_ops_material_custody ENABLE TRIGGER black_ops_material_custody_immutable_rows; COMMIT;"
    $restoredCustody=Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials/$materialId/custody") -SkipCertificateCheck -Headers $otherHeaders
    if($restoredCustody.verified -ne $true){throw 'Custody fixture was not restored.'}
    $materialHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($materialHistory|Where-Object{$_.action -eq 'material_submitted'}).Count -ne 1 -or @($materialHistory|Where-Object{$_.action -eq 'material_reviewed'}).Count -ne 1 -or @($materialHistory|Where-Object{$_.action -eq 'material_comment_added' -and $_.detail -like "*$materialCommentId*"}).Count -ne 1){throw 'Material submission, comment and review were not recorded in operation history.'}
    $entityOne=@{label='fixture.example';kind='domain';summary='A test-owned domain entity for the operation graph.';classification='fact';confidence=4;sourceReference='fixture:domain-01'}|ConvertTo-Json -Compress
    $entityOneResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $entityOne
    Assert-Status $entityOneResponse 201 'BLACK OPS operation member can add a classified entity'
    $entityOneId=[string]($entityOneResponse.Content|ConvertFrom-Json).id
    $entitySelfReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities/$entityOneId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='The entity author cannot review their own entry'}|ConvertTo-Json -Compress)
    Assert-Status $entitySelfReview 403 'Target Matrix prohibits self-review by the entity submitter'
    Invoke-Sql "UPDATE astatradon.black_ops_operation_entities SET source_reference='' WHERE id='$entityOneId'"
    try {
        $unsourcedReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities/$entityOneId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Legacy fact without a source must be rejected'}|ConvertTo-Json -Compress)
        Assert-Status $unsourcedReview 403 'Target Matrix cannot accept a legacy fact without a source'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_entities SET source_reference='fixture:domain-01' WHERE id='$entityOneId'"
    }
    $entityReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities/$entityOneId/review") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Independent source and scope review completed'}|ConvertTo-Json -Compress)
    Assert-Status $entityReview 200 'An authorized different operation member can independently review an entity'
    $entityReviewRepeat=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities/$entityOneId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='rejected';reason='A second decision must not overwrite review history'}|ConvertTo-Json -Compress)
    Assert-Status $entityReviewRepeat 403 'Target Matrix does not allow overwriting a completed independent review'
    $entityTwoResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/entities") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{label='198.51.100.10';kind='ip';summary='A documentation-range address used as test fixture.';classification='hypothesis';confidence=2;sourceReference='fixture:ip-01'}|ConvertTo-Json -Compress)
    Assert-Status $entityTwoResponse 201 'BLACK OPS lead can add a second classified entity'
    $entityTwoId=[string]($entityTwoResponse.Content|ConvertFrom-Json).id
    $selfLinkResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fromEntity=$entityOneId;toEntity=$entityOneId;relation='self reference';explanation='A link cannot point back to the same entity.';classification='hypothesis';confidence=1}|ConvertTo-Json -Compress)
    Assert-Status $selfLinkResponse 400 'Target Matrix rejects self-links'
    $entityLinkResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fromEntity=$entityOneId;toEntity=$entityTwoId;relation='resolves to';explanation='A test hypothesis that remains unverified.';classification='hypothesis';confidence=2}|ConvertTo-Json -Compress)
    Assert-Status $entityLinkResponse 201 'BLACK OPS member can add a classified relationship between operation entities'
    $entityLinkId=[string]($entityLinkResponse.Content|ConvertFrom-Json).id
    $linkSelfReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links/$entityLinkId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='The link author cannot review their own relation'}|ConvertTo-Json -Compress)
    Assert-Status $linkSelfReview 403 'Target Matrix prohibits self-review by the relationship author'
    $linkReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links/$entityLinkId/review") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='Independent relationship evidence review completed'}|ConvertTo-Json -Compress)
    Assert-Status $linkReview 200 'An authorized different operation member can independently review a relationship'
    $linkReviewRepeat=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links/$entityLinkId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='rejected';reason='A second decision must not overwrite review history'}|ConvertTo-Json -Compress)
    Assert-Status $linkReviewRepeat 403 'Target Matrix does not allow overwriting a completed relationship review'
    $factLinkResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{fromEntity=$entityOneId;toEntity=$entityTwoId;relation='observed relation';explanation='Fixture relation with an unreviewed endpoint.';classification='fact';confidence=3}|ConvertTo-Json -Compress)
    Assert-Status $factLinkResponse 201 'A proposed fact relationship can be submitted for review'
    $factLinkId=[string]($factLinkResponse.Content|ConvertFrom-Json).id
    $factLinkReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix/links/$factLinkId/review") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{decision='accepted';reason='An unreviewed hypothesis cannot support an accepted fact'}|ConvertTo-Json -Compress)
    Assert-Status $factLinkReview 403 'A fact relationship requires accepted sourced fact endpoints'
    $matrix=Invoke-RestMethod ($base+"black-ops/operations/$operationId/matrix") -SkipCertificateCheck -Headers $otherHeaders
    if(@($matrix.entities|Where-Object{$_.id -eq $entityOneId -and $_.classification -eq 'fact' -and $_.reviewStatus -eq 'accepted' -and $_.reviewReason -like '*Independent source and scope*' -and $_.reviewedBy -eq $otherFixtureId}).Count -ne 1 -or @($matrix.entities|Where-Object{$_.id -eq $entityTwoId -and $_.classification -eq 'hypothesis' -and $_.reviewStatus -eq 'pending'}).Count -ne 1 -or @($matrix.links|Where-Object{$_.id -eq $entityLinkId -and $_.fromEntity -eq $entityOneId -and $_.toEntity -eq $entityTwoId -and $_.classification -eq 'hypothesis' -and $_.reviewStatus -eq 'accepted' -and $_.reviewReason -like '*Independent relationship evidence*' -and $_.reviewedBy -eq $otherFixtureId}).Count -ne 1){throw 'Target Matrix did not preserve independent review state, entities, relationship, or fact/hypothesis labels.'}
    $matrixPageResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix?offset=0") -SkipCertificateCheck -Headers $otherHeaders
    $matrixPage=$matrixPageResponse.Content|ConvertFrom-Json
    if(@($matrixPage.entities).Count -ne @($matrix.entities).Count -or @($matrixPage.links).Count -ne @($matrix.links).Count){throw 'Matrix first page differs from legacy fixture.'}
    $matrixEmpty=Invoke-RestMethod ($base+"black-ops/operations/$operationId/matrix?offset=5000") -SkipCertificateCheck -Headers $otherHeaders
    if(@($matrixEmpty.entities).Count -or @($matrixEmpty.links).Count){throw 'Matrix page beyond fixture should be empty.'}
    $matrixBad=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $matrixBad 400 'BLACK OPS matrix rejects negative offsets'
    $nonmemberMatrix=Invoke-WebRequest ($base+"black-ops/operations/$operationId/matrix") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberMatrix 403 'A nonmember cannot read the operation Target Matrix'
    $matrixHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    $matrixActions=(@($matrixHistory|ForEach-Object{$_.action}) -join ','); $matrixEntityAuditCount=[regex]::Matches($matrixActions,'matrix_entity_added').Count; $matrixLinkAuditCount=[regex]::Matches($matrixActions,'matrix_link_added').Count
    $matrixReviewAuditCount=[regex]::Matches($matrixActions,'matrix_entity_reviewed').Count
    $matrixLinkReviewAuditCount=[regex]::Matches($matrixActions,'matrix_link_reviewed').Count
    if($matrixEntityAuditCount -ne 3 -or $matrixLinkAuditCount -ne 2 -or $matrixReviewAuditCount -ne 1 -or $matrixLinkReviewAuditCount -ne 1){throw "Target Matrix writes and independent review were not recorded in operation history (entity=$matrixEntityAuditCount, link=$matrixLinkAuditCount, entity review=$matrixReviewAuditCount, link review=$matrixLinkReviewAuditCount; actions=$matrixActions)."}
    $outOfScopeAsset=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{assetType='domain';identifier='outside.example';details='A target deliberately outside the operation scope.';scopeReference='outside.example';classification='hypothesis';confidence=1;sourceReference='fixture:out-of-scope'}|ConvertTo-Json -Compress)
    Assert-Status $outOfScopeAsset 403 'BLACK OPS rejects an inventory item outside the declared authorized scope'
    $partialScopeAsset=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{assetType='domain';identifier='partial.example';details='A partial scope match must not grant inventory access.';scopeReference='Loopback test container';classification='hypothesis';confidence=1;sourceReference='fixture:partial-scope'}|ConvertTo-Json -Compress)
    Assert-Status $partialScopeAsset 403 'BLACK OPS requires an exact declared scope item rather than a substring'
    $unsourcedSurfaceBody=@{assetType='domain';identifier='fixture.example';details='Unsourced fact must be rejected.';scopeReference='Loopback test container only';classification='fact';confidence=3;sourceReference=' '}|ConvertTo-Json -Compress
    $unsourcedSurface=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $unsourcedSurfaceBody
    Assert-Status $unsourcedSurface 400 'Surface facts require a source reference'
    $surfaceBody=@{assetType='domain';identifier='127.0.0.1';details='Loopback test service observed in the isolated API fixture.';scopeReference='Loopback test container only';classification='fact';confidence=4;sourceReference='fixture:loopback-01'}|ConvertTo-Json -Compress
    $surfaceCreated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $surfaceBody
    Assert-Status $surfaceCreated 201 'Assigned operation member can inventory an asset inside the approved scope'
    $surfaceId=[string]($surfaceCreated.Content|ConvertFrom-Json).id
    $surfaceAssets=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/surface") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($surfaceAssets|Where-Object{$_.id -eq $surfaceId -and $_.assetType -eq 'domain' -and $_.scopeReference -eq 'Loopback test container only' -and $_.classification -eq 'fact' -and $_.confidence -eq 4}).Count -ne 1){throw 'Attack Surface inventory did not preserve the scoped observation and provenance.'}
    $unsourcedRevisionBody=@{details='Unsourced revision must be rejected.';classification='fact';confidence=3;sourceReference=' '}|ConvertTo-Json -Compress
    $unsourcedRevision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$surfaceId") -Method Patch -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $unsourcedRevisionBody
    Assert-Status $unsourcedRevision 400 'Surface fact revisions require a source reference'
    $surfaceRevisionBody=@{details='Revised observation after independent source validation.';classification='hypothesis';confidence=3;sourceReference='fixture:loopback-02'}|ConvertTo-Json -Compress
    $surfaceRevision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$surfaceId") -Method Patch -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $surfaceRevisionBody
    Assert-Status $surfaceRevision 200 'Assigned operation member can append a new Attack Surface asset revision'
    $surfaceRevisions=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/surface/$surfaceId/revisions") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($surfaceRevisions|Where-Object{$_.previousDetails -eq 'Loopback test service observed in the isolated API fixture.' -and $_.previousClassification -eq 'fact' -and $_.details -eq 'Revised observation after independent source validation.' -and $_.classification -eq 'hypothesis' -and $_.actor -eq $outsiderFixtureId}).Count -ne 1){throw 'Attack Surface revision history did not expose the prior/current values and authorized actor.'}
    $revisionCursor=[long]$surfaceRevisions[0].id
    $nextSurfaceResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$surfaceId/revisions?afterId=$revisionCursor") -SkipCertificateCheck -Headers $outsiderHeaders
    $nextSurfaceRevisions=ConvertFrom-Json -InputObject $nextSurfaceResponse.Content -NoEnumerate
    if($nextSurfaceRevisions.Count -ne 0){throw 'Revision cursor repeated an earlier revision.'}
    $invalidRevisionCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$surfaceId/revisions?afterId=0") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders
    Assert-Status $invalidRevisionCursor 400 'Invalid surface revision cursor is rejected'
    $crossOperationSurfaceRevisionHistory=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/surface/$surfaceId/revisions") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $crossOperationSurfaceRevisionHistory 403 'A foreign operation asset revision history cannot be read through another operation URL'
    $surfaceAssetsAfterRevision=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/surface") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($surfaceAssetsAfterRevision|Where-Object{$_.id -eq $surfaceId -and $_.details -eq 'Revised observation after independent source validation.' -and $_.classification -eq 'hypothesis' -and $_.confidence -eq 3 -and $_.sourceReference -eq 'fixture:loopback-02'}).Count -ne 1){throw 'Attack Surface revision was not applied to the scoped asset.'}
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_surface_asset_revisions WHERE operation='$operationId' AND asset='$surfaceId' AND previous_classification='fact' AND classification='hypothesis' AND previous_confidence=4 AND confidence=3") -ne '1'){throw 'Attack Surface revision history did not preserve both prior and updated assessment values.'}
    $crossOperationSurfaceRevision=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/surface/$surfaceId") -Method Patch -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $surfaceRevisionBody
    Assert-Status $crossOperationSurfaceRevision 403 'A foreign operation asset cannot be revised through another operation URL'
    $surfacePageResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface?offset=0") -SkipCertificateCheck -Headers $otherHeaders
    $surfacePage=@(ConvertFrom-Json -InputObject $surfacePageResponse.Content)
    if($surfacePage.Count -ne $surfaceAssetsAfterRevision.Count -or @($surfacePage|Where-Object {$_.id -notin $surfaceAssetsAfterRevision.id}).Count){throw 'Surface page differs from legacy fixture.'}
    $surfaceEmpty=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface?offset=$($surfacePage.Count)") -SkipCertificateCheck -Headers $otherHeaders
    if(@(ConvertFrom-Json -InputObject $surfaceEmpty.Content).Count){throw 'Surface page beyond fixture should be empty.'}
    $surfaceBad=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $surfaceBad 400 'BLACK OPS surface rejects negative offsets'
    $nonmemberSurface=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $nonmemberSurface 403 'A nonmember cannot read the operation Attack Surface inventory'
    $surfaceHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($surfaceHistory|Where-Object{$_.action -eq 'surface_asset_added'}).Count -ne 1 -or @($surfaceHistory|Where-Object{$_.action -eq 'surface_asset_revised'}).Count -ne 1){throw 'Attack Surface inventory addition and revision were not recorded in operation history.'}
    $cpeAssetBody=@{assetType='technology';identifier='cpe:2.3:a:apache:tomcat:*:*:*:*:*:*:*:*';details='A disposable fixture with a deliberately wildcarded CPE version.';scopeReference='Loopback test container only';classification='hypothesis';confidence=1;sourceReference='fixture:invalid-cpe'}|ConvertTo-Json -Compress
    $cpeAssetResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $cpeAssetBody
    Assert-Status $cpeAssetResponse 201 'BLACK OPS member can record an in-scope technology observation for exact CPE review'
    $cpeAssetId=[string]($cpeAssetResponse.Content|ConvertFrom-Json).id
    $cpeWithoutConsent=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$cpeAssetId/cpe-vulnerabilities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"confirmedExternalLookup":false}'
    Assert-Status $cpeWithoutConsent 400 'Scoped NVD CPE lookup requires explicit external-query confirmation'
    $invalidCpeLookup=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$cpeAssetId/cpe-vulnerabilities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"confirmedExternalLookup":true}'
    Assert-Status $invalidCpeLookup 400 'Scoped NVD CPE lookup rejects a technology asset with a wildcard version'
    $foreignCpeAssetBody=@{assetType='technology';identifier='cpe:2.3:a:apache:tomcat:9.0.70:*:*:*:*:*:*:*';details='A valid exact-version CPE that belongs only to the owning operation.';scopeReference='Loopback test container only';classification='fact';confidence=3;sourceReference='fixture:foreign-cpe'}|ConvertTo-Json -Compress
    $foreignCpeAssetResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $foreignCpeAssetBody
    Assert-Status $foreignCpeAssetResponse 201 'BLACK OPS member can create a valid exact-CPE asset in the owning operation'
    $foreignCpeAssetId=[string]($foreignCpeAssetResponse.Content|ConvertFrom-Json).id
    $changedCpeLookup=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$foreignCpeAssetId/cpe-vulnerabilities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"confirmedExternalLookup":true,"expectedCpe":"cpe:2.3:a:apache:tomcat:9.0.71:*:*:*:*:*:*:*"}'
    Assert-Status $changedCpeLookup 409 'Scoped NVD lookup rejects changed inventory before contacting external sources'
    $missingCpeLookup=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface/$foreignCpeAssetId/cpe-vulnerabilities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"confirmedExternalLookup":true}'
    Assert-Status $missingCpeLookup 400 'Scoped NVD lookup requires the exact CPE approved by the user'
    $foreignCpeCrossOperationRevision=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/surface/$foreignCpeAssetId") -Method Patch -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $surfaceRevisionBody
    Assert-Status $foreignCpeCrossOperationRevision 403 'A valid technology asset from another operation cannot be revised through the current operation URL'
    $foreignCpeCrossOperationHistory=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/surface/$foreignCpeAssetId/revisions") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $foreignCpeCrossOperationHistory 403 'A valid technology asset from another operation cannot expose revision history through the current operation URL'
    $foreignCpeCrossOperationLookup=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/surface/$foreignCpeAssetId/cpe-vulnerabilities") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"confirmedExternalLookup":true}'
    Assert-Status $foreignCpeCrossOperationLookup 403 'A valid exact-CPE asset from another operation cannot be used for a scoped NVD lookup'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_surface_assets WHERE operation='$operationId' AND id='$foreignCpeAssetId' AND identifier='cpe:2.3:a:apache:tomcat:9.0.70:*:*:*:*:*:*:*' AND classification='fact' AND confidence=3") -ne '1' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_surface_asset_revisions WHERE operation='$operationId' AND asset='$foreignCpeAssetId'") -ne '0'){throw 'Cross-operation Attack Surface probes changed the valid foreign CPE asset or created revision history.'}
    $linkedMaterialBody=@{title='Scoped CVE hypothesis';sourceLabel='NIST NVD';sourceReference='fixture:nvd';summary='Potential applicability requires independent verification.';confidence=2;classification='hypothesis';surfaceAssetId=$foreignCpeAssetId}|ConvertTo-Json -Compress
    $linkedMaterial=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $linkedMaterialBody
    Assert-Status $linkedMaterial 201 'Scoped material links to an asset in the same operation'
    $linkedId=[string]($linkedMaterial.Content|ConvertFrom-Json).id
    $linkedRows=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($linkedRows|Where-Object{$_.id -eq $linkedId -and $_.surfaceAssetId -eq $foreignCpeAssetId}).Count -ne 1){throw 'Material asset link was not returned.'}
    $assetPage=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/materials?assetId=$foreignCpeAssetId&offset=0") -SkipCertificateCheck -Headers $otherHeaders)
    if($assetPage.Count -ne 1 -or $assetPage[0].id -ne $linkedId){throw 'Asset-filtered materials did not return the expected record.'}
    $nextAssetPage=(Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials?assetId=$foreignCpeAssetId&offset=1") -SkipCertificateCheck -Headers $otherHeaders).Content | ConvertFrom-Json -NoEnumerate
    if($nextAssetPage.Count -ne 0){throw 'Asset pagination offset was ignored.'}
    $cursorTime=[uri]::EscapeDataString(([DateTimeOffset]$assetPage[0].submittedAt).UtcDateTime.ToString('O'))
    $cursorId=[string]$assetPage[0].id
    $cursorResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials?assetId=$foreignCpeAssetId&beforeTime=$cursorTime&beforeId=$cursorId") -SkipCertificateCheck -Headers $otherHeaders
    $cursorRows=$cursorResponse.Content|ConvertFrom-Json -NoEnumerate
    if($cursorRows.Count -ne 0){throw 'Cursor did not exclude the boundary record.'}
    $invalidCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials?assetId=$foreignCpeAssetId&beforeId=$cursorId") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidCursor 400 'Incomplete material cursor is rejected'
    $foreignAssetPage=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/materials?assetId=$foreignCpeAssetId&offset=0") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $foreignAssetPage 403 'Asset material filter cannot read a different operation'
    $invalidAssetPage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials?assetId=invalid&offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidAssetPage 400 'Invalid asset material filter is rejected'
    $crossLinkBody=@{title='Foreign asset hypothesis';sourceLabel='NIST NVD';sourceReference='fixture:nvd';summary='This cross-operation link must be rejected.';confidence=2;classification='hypothesis';surfaceAssetId=$foreignCpeAssetId}|ConvertTo-Json -Compress
    $crossLink=Invoke-WebRequest ($base+"black-ops/operations/$secondOperationId/materials") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $crossLinkBody
    Assert-Status $crossLink 403 'Material cannot link an asset from another operation'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_materials WHERE operation='$secondOperationId' AND title='Foreign asset hypothesis'") -ne '0'){throw 'Rejected asset link left a material behind.'}
    Write-Output 'PASS valid foreign technology assets cannot be revised, inspected, or queried through another operation URL'
    Write-Output 'PASS Attack Surface inventory is operation-scoped, active-operation-only, restricted to the declared scope, source-labelled, classified, revisioned and audited; no network scanning is performed'
    $taskDueAt=[DateTimeOffset]::UtcNow.AddDays(2).ToString('O')
    $taskBody=@{title='Verify isolated artifact';description='Record hash and source for the test fixture';priority=1;assignedTo=$outsiderFixtureId;dueAt=$taskDueAt}|ConvertTo-Json -Compress
    $taskCreated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $taskBody
    Assert-Status $taskCreated 201 'BLACK OPS operation lead can create a scoped task'
    $taskId=([string]($taskCreated.Content|ConvertFrom-Json).id)
    $createdTaskNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($createdTaskNotifications|Where-Object{$_.operationId -eq $operationId -and $_.summary -like '*Verify isolated artifact*'}).Count -ne 1){throw 'Assigned task creation notification must include the task title.'}

    $crossOperationTaskAssignee=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$secondTaskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;reason='Cross-operation task assignee binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationTaskAssignee 403 'A task from another operation cannot be reassigned through an operation-member URL'
    $crossOperationTaskDeadline=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$secondTaskId/due-date") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{dueAt='2026-12-24T12:00:00Z';reason='Cross-operation task due date binding probe'}|ConvertTo-Json -Compress)
    Assert-Status $crossOperationTaskDeadline 403 'A task from another operation cannot have its deadline changed through an operation-member URL'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$secondOperationId' AND id='$secondTaskId' AND assigned_to='$fixtureId' AND due_at IS NULL") -ne '1'){throw 'Cross-operation task assignee or due date probe changed the foreign task.'}
    $crossOperationDependency=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") ((@{dependsOn=$secondTaskId;reason='Cross-operation dependency binding probe'}|ConvertTo-Json -Compress)))
    Assert-Status $crossOperationDependency 400 'A task cannot depend on a task from another operation'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND task='$taskId' AND depends_on='$secondTaskId'") -ne '0'){throw 'Cross-operation dependency probe created a dependency.'}
    Write-Output 'PASS cross-operation task identifiers cannot create prerequisite edges'
    $dependencyScopeProbe=@"
DO `$probe`$
BEGIN
    BEGIN
        INSERT INTO astatradon.black_ops_operation_task_dependencies(operation,task,depends_on,created_by)
        VALUES('$operationId','$taskId','$secondTaskId','$otherFixtureId');
        RAISE EXCEPTION 'Cross-operation prerequisite was accepted by the database';
    EXCEPTION WHEN foreign_key_violation THEN NULL;
    END;
    BEGIN
        INSERT INTO astatradon.black_ops_operation_task_dependencies(operation,task,depends_on,created_by)
        VALUES('$operationId','$secondTaskId','$taskId','$otherFixtureId');
        RAISE EXCEPTION 'Cross-operation task was accepted by the database';
    EXCEPTION WHEN foreign_key_violation THEN NULL;
    END;
END
`$probe`$;
"@
    Invoke-Sql $dependencyScopeProbe
    Write-Output 'PASS PostgreSQL enforces both task dependency operation scopes'

    $memberTasks=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($memberTasks|Where-Object{$_.id -eq $taskId -and $_.assignedTo -eq $outsiderFixtureId -and $_.status -eq 'open' -and [Math]::Abs(([DateTimeOffset]$_.dueAt-[DateTimeOffset]$taskDueAt).TotalSeconds) -lt 1}).Count -ne 1){throw 'Assigned operation member could not read the task assignment and UTC deadline.'}
    $nonLeadDueAt=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/due-date") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{dueAt=$null;reason='Assigned member cannot change task deadline'}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadDueAt 403 'Assigned analyst cannot change task deadlines'
    $taskVersion=($memberTasks|Where-Object{$_.id -eq $taskId}).updatedAt
    if(!$taskVersion){throw 'Task version missing.'}
    $staleStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{status='in_progress';reason='Reject stale task status';expectedUpdatedAt='2000-01-01T00:00:00Z'}|ConvertTo-Json -Compress)
    Assert-Status $staleStatus 409 'Stale task status rejected'
    $updatedDueAt=[DateTimeOffset]::UtcNow.AddDays(4).ToString('O')
    $dueDateUpdated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/due-date") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{dueAt=$updatedDueAt;reason='Adjust deadline after review';expectedUpdatedAt=$taskVersion}|ConvertTo-Json -Compress)
    Assert-Status $dueDateUpdated 200 'BLACK OPS lead can update task deadline with a reason'
    $staleDeadline=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/due-date") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{dueAt=$null;reason='Stale deadline edit';expectedUpdatedAt=$taskVersion}|ConvertTo-Json -Compress)
    Assert-Status $staleDeadline 409 'Stale task deadline rejected'
    $updatedTasks=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $outsiderHeaders)
    $updatedVersion=($updatedTasks|Where-Object{$_.id -eq $taskId}).updatedAt
    $dueDateCleared=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/due-date") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{dueAt=$null;reason='Remove obsolete deadline after scope change';expectedUpdatedAt=$updatedVersion}|ConvertTo-Json -Compress)
    Assert-Status $dueDateCleared 200 'BLACK OPS lead can clear a task deadline with a reason'
    $dueDateAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_due_date_changed' AND detail LIKE 'Task ${taskId} deadline changed from%'")
    if($dueDateAuditCount -ne 2){throw "Deadline update and clearing should each be audited; found $dueDateAuditCount."}
    $priorityTasks=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $otherHeaders)
    $priorityVersion=($priorityTasks|Where-Object{$_.id -eq $taskId}).updatedAt
    $oldPriority=($priorityTasks|Where-Object{$_.id -eq $taskId}).priority
    $newPriority=if($oldPriority -eq 1){2}else{1}
    $priorityBody=@{priority=$newPriority;reason='Adjust priority after review';expectedUpdatedAt=$priorityVersion}|ConvertTo-Json -Compress
    $deniedPriority=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/priority") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $priorityBody
    Assert-Status $deniedPriority 403 'Assigned member cannot change task priority'
    $updatedPriority=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/priority") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $priorityBody
    Assert-Status $updatedPriority 200 'Lead can change task priority'
    $stalePriority=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/priority") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $priorityBody
    Assert-Status $stalePriority 409 'Stale priority change rejected'
    $priorityAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_priority_changed' AND detail LIKE 'Task $taskId priority changed from%'")
    if($priorityAuditCount -ne 1){throw 'Priority change must be audited once.'}
    function Get-FixtureTaskVersion($id) {
        $items=(Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $otherHeaders).Content | ConvertFrom-Json -DateKind String
        $version=($items|Where-Object{$_.id -eq $id}).updatedAt
        if(!$version){throw "Missing task version for $id"}
        return $version
    }
    $nonLeadReassignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{assignedTo=$fixtureId;reason='Nonlead reassignment denial probe'}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadReassignment 403 'Assigned analyst cannot reassign an operation task'
    $nonmemberReassignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$fixtureId;reason='Reject nonmember task assignee'}|ConvertTo-Json -Compress)
    Assert-Status $nonmemberReassignment 400 'BLACK OPS lead cannot assign a task to a nonmember'
    $assignmentVersion=Get-FixtureTaskVersion $taskId
    $missingAssignmentVersion=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$null;reason='Missing version probe'}|ConvertTo-Json -Compress)
    Assert-Status $missingAssignmentVersion 409 'Task assignment requires current version'
    $taskUnassigned=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$null;reason='Temporarily return task to queue';expectedUpdatedAt=$assignmentVersion}|ConvertTo-Json -Compress)
    Assert-Status $taskUnassigned 200 'BLACK OPS lead can return a task to the unassigned queue'
    $staleAssignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;reason='Stale assignment probe';expectedUpdatedAt=$assignmentVersion}|ConvertTo-Json -Compress)
    Assert-Status $staleAssignment 409 'Stale assignment rejected'
    $assignmentTasks=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $otherHeaders)
    $assignmentVersion=($assignmentTasks|Where-Object{$_.id -eq $taskId}).updatedAt
    $taskReassigned=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;reason='Assign task back to operation analyst';expectedUpdatedAt=$assignmentVersion}|ConvertTo-Json -Compress)
    Assert-Status $taskReassigned 200 'BLACK OPS lead can reassign a task to an operation member'
    $reassignedTaskNotifications=@(Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $outsiderHeaders)
    $matchingReassignment=@($reassignedTaskNotifications|Where-Object{$_.operationId -eq $operationId -and $_.summary -like '*Verify isolated artifact*'})
    $storedTaskNotificationCount=[int](Read-Sql "SELECT count(*) FROM astatradon.support_notifications WHERE account='$outsiderFixtureId' AND operation='$operationId' AND summary LIKE '%Verify isolated artifact%'")
    if($storedTaskNotificationCount -ne 2 -or $matchingReassignment.Count -lt 1){throw "Task notification count mismatch: stored=$storedTaskNotificationCount visible=$($matchingReassignment.Count)."}

    $reassignmentAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_assigned' AND detail LIKE 'Task ${taskId}:%'")
    if($reassignmentAuditCount -ne 2){throw "Unassign and reassign changes should each be audited; found $reassignmentAuditCount."}
    $prerequisiteTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Prerequisite review';description='Complete this isolated fixture prerequisite first';priority=1}|ConvertTo-Json -Compress)
    Assert-Status $prerequisiteTaskResponse 201 'BLACK OPS lead can create a prerequisite task'
    $prerequisiteTaskId=[string]($prerequisiteTaskResponse.Content|ConvertFrom-Json).id
    $restoreFixture=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Restore fixture';description='Isolated task restoration test';priority=2;assignedTo=$outsiderFixtureId}|ConvertTo-Json -Compress)
    Assert-Status $restoreFixture 201 'Create restoration fixture'
    $restoreId=[string]($restoreFixture.Content|ConvertFrom-Json).id
    $cancelFixture=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") ('{"status":"cancelled","reason":"Cancel isolated fixture"}'))
    Assert-Status $cancelFixture 200 'Assigned member cancels ordinary task'
    $restoreDenied=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") ('{"status":"open","reason":"Attempt member restoration"}'))
    Assert-Status $restoreDenied 403 'Only lead restores cancelled tasks'
    $restored=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") ('{"status":"open","reason":"Restore isolated fixture"}'))
    Assert-Status $restored 200 'Lead restores cancelled task'
    if((Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_status_changed' AND detail LIKE 'Task ${restoreId}: cancelled -> open:%'") -ne '1'){throw 'Task restoration audit missing.'}
    $cleanupRestore=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$restoreId/status") ('{"status":"cancelled","reason":"Finish isolated restoration fixture"}'))
    Assert-Status $cleanupRestore 200 'Return restoration fixture to cancelled state'
    $nonLeadDependency=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") ((@{dependsOn=$prerequisiteTaskId;reason='Member cannot change task sequencing'}|ConvertTo-Json -Compress)))
    Assert-Status $nonLeadDependency 403 'BLACK OPS task sequencing is lead-only'
    $dependencyCreated=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") ((@{dependsOn=$prerequisiteTaskId;reason='Finish prerequisite review before verification'}|ConvertTo-Json -Compress)))
    Assert-Status $dependencyCreated 201 'BLACK OPS lead can define a task prerequisite'
    $duplicateDependency=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/dependencies") ((@{dependsOn=$prerequisiteTaskId;reason='Duplicate prerequisite probe'}|ConvertTo-Json -Compress)))
    Assert-Status $duplicateDependency 409 'BLACK OPS task sequencing rejects duplicate dependencies'
    $cycleDependency=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/dependencies") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/dependencies") ((@{dependsOn=$taskId;reason='This reverse edge would form a cycle'}|ConvertTo-Json -Compress)))
    Assert-Status $cycleDependency 409 'BLACK OPS task sequencing rejects dependency cycles'
    $blockedTaskStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/status") ((@{status='in_progress';reason='Attempt before prerequisite completion'}|ConvertTo-Json -Compress)))
    Assert-Status $blockedTaskStatus 409 'BLACK OPS task cannot start before its prerequisites are done'
    if(($blockedTaskStatus.Content|ConvertFrom-Json).error -ne 'black_ops_task_prerequisites_unresolved'){throw 'Task prerequisite denial returned the wrong conflict reason.'}
    $prerequisiteCompleted=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/status") ((@{status='in_progress';reason='Begin the prerequisite review'}|ConvertTo-Json -Compress)))
    Assert-Status $prerequisiteCompleted 200 'BLACK OPS lead can start the prerequisite task'
    $prerequisiteCompleted=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$prerequisiteTaskId/status") ((@{status='done';reason='Prerequisite review is complete'}|ConvertTo-Json -Compress)))
    Assert-Status $prerequisiteCompleted 200 'BLACK OPS lead can complete the prerequisite task'
    $listedTasks=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $outsiderHeaders)
    if(@($listedTasks|Where-Object{$_.id -eq $taskId -and @($_.dependsOn) -contains $prerequisiteTaskId}).Count -ne 1){throw 'Task listing did not include its prerequisite.'}
    $dependencyAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_dependency_added' AND position('$taskId' in detail)>0")
    if($dependencyAuditCount -ne 1){$dependencyAuditRows=Read-Sql "SELECT COALESCE(string_agg(action || ':' || detail,' | '),'none') FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_dependency_added'";throw "Task prerequisite audit expected one row containing $taskId; matched $dependencyAuditCount. Rows: $dependencyAuditRows"}
    $customBody = @{
        templateId='custom_v1'
        steps=@(
            @{title='Custom sources';description='Record source details';priority=1;dependsOn=@();requiresIndependentReview=$false},
            @{title='Custom review';description='Review source details';priority=2;dependsOn=@(0);requiresIndependentReview=$true},
            @{title='Custom summary';description='Summarize reviewed details';priority=2;dependsOn=@(0,1);requiresIndependentReview=$false}
        )
    } | ConvertTo-Json -Depth 6 -Compress
    $customDenied=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $customBody
    Assert-Status $customDenied 403 'Custom workflows require operation lead membership'
    $invalidCustom=$customBody | ConvertFrom-Json
    $invalidCustom.steps[1].dependsOn=@(1)
    $invalidResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body ($invalidCustom|ConvertTo-Json -Depth 6 -Compress)
    Assert-Status $invalidResponse 400 'Custom workflows reject cyclic dependencies'
    $customResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $customBody
    Assert-Status $customResponse 201 'Lead creates custom workflow'
    $customTasks=@(($customResponse.Content|ConvertFrom-Json).tasks)
    if($customTasks.Count -ne 3 -or @($customTasks[2].dependsOn).Count -ne 2){throw 'Custom workflow response has incorrect dependencies.'}
    $customIds=($customTasks.id | ForEach-Object {"'$_'::uuid"}) -join ','
    $customEdges=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND task IN ($customIds) AND template_protected")
    $customReviews=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id IN ($customIds) AND requires_independent_review")
    $customAudit=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND detail LIKE 'Template custom_v1%'")
    if($customEdges -ne 3 -or $customReviews -ne 1 -or $customAudit -ne 6){throw 'Custom workflow did not persist protected edges, review and audit.'}
    foreach($customTask in $customTasks){
        if($customTask.id -eq $customTasks[1].id){continue}
        $cleanup=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($customTask.id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($customTask.id)/status") ('{"status":"cancelled","reason":"Resolve isolated custom workflow fixture"}'))
        Assert-Status $cleanup 200 'Resolve custom workflow fixture task'
    }
    $customReviewId=$customTasks[1].id
    $customAssignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$customReviewId/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $customReviewId);reason='Assign isolated custom independent review'}|ConvertTo-Json -Compress)
    Assert-Status $customAssignment 200 'Assign custom independent review'
    $customCancel=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$customReviewId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$customReviewId/status") ('{"status":"cancelled","reason":"Verify mandatory review restriction"}'))
    Assert-Status $customCancel 409 'Mandatory custom review cannot be cancelled'
    foreach($state in @('in_progress','done')){
        # The prerequisite was cancelled above. Reopen and complete it before starting review.
        if($state -eq 'in_progress'){
            foreach($sourceState in @('open','in_progress','done')){
                $source=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($customTasks[0].id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($customTasks[0].id)/status") ((@{status=$sourceState;reason='Complete custom workflow prerequisite fixture'}|ConvertTo-Json -Compress)))
                Assert-Status $source 200 'Complete custom workflow prerequisite'
            }
        }
        $review=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$customReviewId/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$customReviewId/status") ((@{status=$state;reason='Complete custom independent review fixture';reviewDecision=$(if($state -eq 'done'){'approved'}else{$null})}|ConvertTo-Json -Compress)))
        Assert-Status $review 200 'Complete custom independent review'
    }
    $templateNonLead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body '{"templateId":"evidence_intake_v1"}'
    Assert-Status $templateNonLead 403 'BLACK OPS task templates are lead-only'
    $templateInvalid=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"unknown"}'
    Assert-Status $templateInvalid 400 'BLACK OPS task templates reject unknown identifiers'
    function Assert-FixtureMandatoryReview($tasks, [int]$index, [string]$name) {
        $ids = @($tasks | ForEach-Object { "'$($_.id)'::uuid" }) -join ','
        $count = [int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id IN ($ids) AND requires_independent_review")
        $selected = [int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id='$($tasks[$index].id)' AND requires_independent_review")
        if ($count -ne 1 -or $selected -ne 1) { throw "Invalid mandatory review in $name." }
    }
    function Complete-FixtureTemplate($tasks) {
        $review = $tasks[-1]
        $assignment = Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($review.id)/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $($review.id));reason='Assign independent fixture reviewer'}|ConvertTo-Json -Compress)
        Assert-Status $assignment 200 'Assign template independent reviewer'
        foreach ($task in $tasks) {
            $headersForTask = if ($task.id -eq $review.id) { $outsiderHeaders } else { $otherHeaders }
            foreach ($state in @('in_progress','done')) {
                $body = @{status=$state;reason='Complete isolated template fixture'}
                if ($task.id -eq $review.id -and $state -eq 'done') { $body.reviewDecision='approved' }
                $result = Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($task.id)/status") -Method Post -SkipCertificateCheck -Headers $headersForTask -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($task.id)/status") (($body|ConvertTo-Json -Compress)))
                Assert-Status $result 200 'Complete template task with independent approval'
            }
        }
    }
    $workflowRequestId=[Guid]::NewGuid().ToString()
    $workflowBody=@{templateId='evidence_intake_v1';requestId=$workflowRequestId}|ConvertTo-Json -Compress
    $templateResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $workflowBody
    $workflowReplay=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $workflowBody
    Assert-Status $workflowReplay 200 'Workflow retry returns the saved receipt'
    $originalIds=@(($templateResponse.Content|ConvertFrom-Json).tasks.id)
    $replayedIds=@(($workflowReplay.Content|ConvertFrom-Json).tasks.id)
    if(($originalIds -join ',') -ne ($replayedIds -join ',')){throw 'Workflow retry created different tasks.'}
    $conflictBody=@{templateId='vulnerability_triage_v1';requestId=$workflowRequestId}|ConvertTo-Json -Compress
    $workflowConflict=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body $conflictBody
    Assert-Status $workflowConflict 409 'Workflow request identifier cannot be reused for a different template'
    Assert-Status $templateResponse 201 'BLACK OPS lead can create the evidence intake workflow template'
    $templateTasks=@(($templateResponse.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $templateTasks 3 'intake'
    if($templateTasks.Count -ne 4 -or @($templateTasks[0].dependsOn).Count -ne 0){throw 'Evidence intake template must return four tasks beginning with an unblocked task.'}
    for($templateIndex=1;$templateIndex -lt $templateTasks.Count;$templateIndex++){
        if(@($templateTasks[$templateIndex].dependsOn).Count -ne 1 -or $templateTasks[$templateIndex].dependsOn[0] -ne $templateTasks[$templateIndex-1].id){throw "Evidence intake template dependency chain is invalid at step $($templateIndex+1)."}
    }
    $templateRead=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $outsiderHeaders)
    foreach($templateTask in $templateTasks){
        $persistedTemplateTask=@($templateRead|Where-Object{$_.id -eq $templateTask.id -and $_.title -eq $templateTask.title})
        if($persistedTemplateTask.Count -ne 1){throw "Template task was not persisted: $($templateTask.id)."}
    }
    $cursorTasks=@((Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true") -SkipCertificateCheck -Headers $otherHeaders).Content | ConvertFrom-Json)
    if($cursorTasks.Count -lt 2){throw 'Cursor fixture requires at least two tasks.'}
    $cursorId=$cursorTasks[0].id
    $cursorRemaining=@((Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&afterId=$cursorId") -SkipCertificateCheck -Headers $otherHeaders).Content | ConvertFrom-Json)
    if($cursorRemaining.Count -ne ($cursorTasks.Count-1) -or $cursorId -in $cursorRemaining.id){throw 'Task cursor did not resume after the selected task.'}
    $invalidCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&afterId=invalid") -Method Get -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $invalidCursor 400 'Invalid task cursor rejected'
    $expiredCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&afterId=$([Guid]::NewGuid())") -Method Get -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $expiredCursor 409 'Unknown task cursor rejected'
    $emptyCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&afterId=00000000-0000-0000-0000-000000000000") -Method Get -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    if ($emptyCursor.StatusCode -ne 400) { throw "Empty task cursor must be rejected." }
    $repeatedCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&afterId=$cursorId&afterId=$cursorId") -Method Get -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    if ($repeatedCursor.StatusCode -ne 400) { throw "Repeated task cursor must be rejected." }
    $mixedCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?cursor=true&offset=0") -Method Get -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $mixedCursor 400 'Mixed task pagination rejected'
    $taskPageResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?offset=0") -SkipCertificateCheck -Headers $otherHeaders
    $legacyTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $otherHeaders
    $taskPage=@(ConvertFrom-Json -InputObject $taskPageResponse.Content)
    $legacyTasks=@(ConvertFrom-Json -InputObject $legacyTaskResponse.Content)
    if($taskPage.Count -ne $legacyTasks.Count -or @($taskPage|Where-Object {$_.id -notin $legacyTasks.id}).Count){throw 'Task page differs from legacy listing for small fixture.'}
    $emptyTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?offset=$($legacyTasks.Count)") -SkipCertificateCheck -Headers $otherHeaders
    if(@(ConvertFrom-Json -InputObject $emptyTaskResponse.Content).Count){throw 'Task page beyond fixture should be empty.'}
    $badTaskPage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks?offset=-1") -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders
    Assert-Status $badTaskPage 400 'BLACK OPS tasks reject negative page offsets'
    $templateExpectedEdges=@(for($templateIndex=1;$templateIndex -lt $templateTasks.Count;$templateIndex++){"('$($templateTasks[$templateIndex].id)','$($templateTasks[$templateIndex-1].id)')"})
    $templateEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($templateExpectedEdges -join ','))")
    if($templateEdgeCount -ne 3){throw "Evidence intake template should persist its three exact sequential edges; found $templateEdgeCount."}
    $templateAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template evidence_intake_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template evidence_intake_v1%'))")
    if($templateAuditCount -ne 7){throw "Evidence intake template should produce seven audit events; found $templateAuditCount."}
    Complete-FixtureTemplate $templateTasks
    Write-Output 'PASS BLACK OPS evidence intake template persists four tasks, a three-edge dependency chain, seven audit events and lead-only controls'
    $vulnerabilityTemplateResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"vulnerability_triage_v1"}'
    Assert-Status $vulnerabilityTemplateResponse 201 'BLACK OPS lead can create the exact-CPE vulnerability triage template'
    $vulnerabilityTemplateTasks=@(($vulnerabilityTemplateResponse.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $vulnerabilityTemplateTasks 4 'vulnerability'
    if($vulnerabilityTemplateTasks.Count -ne 5 -or @($vulnerabilityTemplateTasks[0].dependsOn).Count -ne 0){throw 'Vulnerability triage template must return five tasks beginning with an unblocked task.'}
    for($vulnerabilityIndex=1;$vulnerabilityIndex -lt $vulnerabilityTemplateTasks.Count;$vulnerabilityIndex++){
        if(@($vulnerabilityTemplateTasks[$vulnerabilityIndex].dependsOn).Count -ne 1 -or $vulnerabilityTemplateTasks[$vulnerabilityIndex].dependsOn[0] -ne $vulnerabilityTemplateTasks[$vulnerabilityIndex-1].id){throw "Vulnerability triage dependency chain is invalid at step $($vulnerabilityIndex+1)."}
    }
    $vulnerabilityExpectedEdges=@(for($vulnerabilityIndex=1;$vulnerabilityIndex -lt $vulnerabilityTemplateTasks.Count;$vulnerabilityIndex++){"('$($vulnerabilityTemplateTasks[$vulnerabilityIndex].id)','$($vulnerabilityTemplateTasks[$vulnerabilityIndex-1].id)')"})
    $vulnerabilityEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($vulnerabilityExpectedEdges -join ','))")
    $vulnerabilityAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template vulnerability_triage_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template vulnerability_triage_v1%'))")
    if($vulnerabilityEdgeCount -ne 4 -or $vulnerabilityAuditCount -ne 9){throw "Vulnerability triage template expected four sequential edges and nine audit events; found $vulnerabilityEdgeCount edges and $vulnerabilityAuditCount events."}
    if(@($vulnerabilityTemplateTasks|Where-Object{$_.description -match 'does not confirm|не подтверждает|не доказывает'}).Count -lt 1){throw 'Vulnerability triage must explicitly distinguish NVD applicability matches from confirmation of an affected installation.'}
    Complete-FixtureTemplate $vulnerabilityTemplateTasks
    Write-Output 'PASS exact-CPE vulnerability triage template creates five bounded sequential tasks, four dependency edges, nine audit events, and a manual applicability review'
    $responseTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"incident_response_planning_v1"}'
    Assert-Status $responseTemplate 201 'BLACK OPS lead can create the incident response planning template'
    $responseTemplateTasks=@(($responseTemplate.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $responseTemplateTasks 3 'response'
    if($responseTemplateTasks.Count -ne 4 -or @($responseTemplateTasks[0].dependsOn).Count -ne 0){throw 'Incident response planning template must return four tasks beginning with an unblocked task.'}
    for($responseIndex=1;$responseIndex -lt $responseTemplateTasks.Count;$responseIndex++){
        if(@($responseTemplateTasks[$responseIndex].dependsOn).Count -ne 1 -or $responseTemplateTasks[$responseIndex].dependsOn[0] -ne $responseTemplateTasks[$responseIndex-1].id){throw "Incident response planning dependency chain is invalid at step $($responseIndex+1)."}
    }
    $responseExpectedEdges=@(for($responseIndex=1;$responseIndex -lt $responseTemplateTasks.Count;$responseIndex++){"('$($responseTemplateTasks[$responseIndex].id)','$($responseTemplateTasks[$responseIndex-1].id)')"})
    $responseEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($responseExpectedEdges -join ','))")
    $responseAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template incident_response_planning_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template incident_response_planning_v1%'))")
    if($responseEdgeCount -ne 3 -or $responseAuditCount -ne 7){throw "Response planning template expected three sequential edges and seven audit events; found $responseEdgeCount edges and $responseAuditCount events."}
    if(@($responseTemplateTasks|Where-Object{$_.description -match 'ничего не изолирует|does not isolate|не даёт разрешения|does not authorize'}).Count -lt 1){throw 'Incident response planning must disclose that it does not execute containment or grant authority.'}
    Complete-FixtureTemplate $responseTemplateTasks
    Write-Output 'PASS incident response planning template creates four bounded tasks, three dependency edges and seven audit events without performing containment'
    $nemesisTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"nemesis_response_coordination_v1"}'
    Assert-Status $nemesisTemplate 201 'BLACK OPS lead can create the NEMESIS response coordination template'
    $nemesisTasks=@(($nemesisTemplate.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $nemesisTasks 3 'nemesis'
    if($nemesisTasks.Count -ne 5 -or @($nemesisTasks[0].dependsOn).Count -ne 0){throw 'NEMESIS coordination must return five tasks beginning with an unblocked task.'}
    for($nemesisIndex=1;$nemesisIndex -lt $nemesisTasks.Count;$nemesisIndex++){
        if(@($nemesisTasks[$nemesisIndex].dependsOn).Count -ne 1 -or $nemesisTasks[$nemesisIndex].dependsOn[0] -ne $nemesisTasks[$nemesisIndex-1].id){throw "NEMESIS dependency chain is invalid at step $($nemesisIndex+1)."}
    }
    $nemesisExpectedEdges=@(for($nemesisIndex=1;$nemesisIndex -lt $nemesisTasks.Count;$nemesisIndex++){"('$($nemesisTasks[$nemesisIndex].id)','$($nemesisTasks[$nemesisIndex-1].id)')"})
    $nemesisEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($nemesisExpectedEdges -join ','))")
    $nemesisAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template nemesis_response_coordination_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template nemesis_response_coordination_v1%'))")
    if($nemesisEdgeCount -ne 4 -or $nemesisAuditCount -ne 9){throw "NEMESIS template expected four sequential edges and nine audit events; found $nemesisEdgeCount edges and $nemesisAuditCount events."}
    if(@($nemesisTasks|Where-Object{$_.description -match 'не изолировать|не блокировать автоматически|not isolate|not block automatically|не отправлять данные автоматически|not send data automatically'}).Count -lt 2){throw 'NEMESIS template must require scoped human approval and explicitly prohibit automatic containment or external sending.'}
    $leadTasks=Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $otherHeaders
    $leadReview=@($leadTasks|Where-Object {$_.id -eq $nemesisTasks[3].id})
    if($leadReview.Count -ne 1 -or $leadReview[0].canUpdateStatus -or !$leadReview[0].canAssign){throw 'Lead capabilities must exclude independent review execution.'}
    $nemesisReviewFlag=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE id='$($nemesisTasks[3].id)' AND requires_independent_review")
    if($nemesisReviewFlag -ne 1){throw 'NEMESIS approval must require independent review.'}
    $nemesisLeadStart=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") ('{"status":"in_progress","reason":"Reject lead self approval fixture"}'))
    Assert-Status $nemesisLeadStart 403 'NEMESIS lead cannot start independent approval'
    foreach($nemesisTask in $nemesisTasks[0..2]){
        foreach($state in @('in_progress','done')){
            $step=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTask.id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($nemesisTask.id)/status") ((@{status=$state;reason='Resolve isolated NEMESIS prerequisite fixture'}|ConvertTo-Json -Compress)))
            Assert-Status $step 200 'Resolve NEMESIS prerequisite'
        }
    }
    $cancel=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") ('{"status":"cancelled","reason":"Reject NEMESIS approval cancellation"}'))
    Assert-Status $cancel 409 'NEMESIS independent approval cannot be cancelled'
    $assignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $($nemesisTasks[3].id));reason='Assign independent NEMESIS fixture review'}|ConvertTo-Json -Compress)
    Assert-Status $assignment 200 'Assign NEMESIS independent reviewer'
    $reviewerTasks=Invoke-RestMethod ($base+"black-ops/operations/$operationId/tasks") -SkipCertificateCheck -Headers $outsiderHeaders
    $reviewerTask=@($reviewerTasks|Where-Object {$_.id -eq $nemesisTasks[3].id})
    if($reviewerTask.Count -ne 1 -or !$reviewerTask[0].canUpdateStatus -or $reviewerTask[0].canAssign){throw 'Assigned reviewer capabilities are incorrect.'}
    foreach($state in @('in_progress','done')){
        $review=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[3].id)/status") ((@{status=$state;reason='Independent NEMESIS fixture review';reviewDecision=$(if($state -eq 'done'){'approved'}else{$null})}|ConvertTo-Json -Compress)))
        Assert-Status $review 200 'Independent NEMESIS reviewer approves'
    }
    foreach($state in @('in_progress','done')){
        $final=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[4].id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($nemesisTasks[4].id)/status") ((@{status=$state;reason='Resolve isolated NEMESIS final fixture'}|ConvertTo-Json -Compress)))
        Assert-Status $final 200 'NEMESIS final task follows independent approval'
    }
    Write-Output 'PASS NEMESIS response template creates five scoped sequential tasks, four dependency edges, nine audit events, and requires human decisions'
    $forensicTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"forensic_acquisition_v1"}'
    Assert-Status $forensicTemplate 201 'BLACK OPS lead can create the forensic acquisition template'
    $forensicTemplateTasks=@(($forensicTemplate.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $forensicTemplateTasks 4 'forensic'
    if($forensicTemplateTasks.Count -ne 5 -or @($forensicTemplateTasks[0].dependsOn).Count -ne 0){throw 'Forensic acquisition template must return five tasks beginning with an unblocked task.'}
    for($forensicIndex=1;$forensicIndex -lt $forensicTemplateTasks.Count;$forensicIndex++){
        if(@($forensicTemplateTasks[$forensicIndex].dependsOn).Count -ne 1 -or $forensicTemplateTasks[$forensicIndex].dependsOn[0] -ne $forensicTemplateTasks[$forensicIndex-1].id){throw "Forensic acquisition dependency chain is invalid at step $($forensicIndex+1)."}
    }
    $forensicEdges=@(for($forensicIndex=1;$forensicIndex -lt $forensicTemplateTasks.Count;$forensicIndex++){"('$($forensicTemplateTasks[$forensicIndex].id)','$($forensicTemplateTasks[$forensicIndex-1].id)')"})
    $forensicEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($forensicEdges -join ','))")
    $forensicAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template forensic_acquisition_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template forensic_acquisition_v1%'))")
    if($forensicEdgeCount -ne 4 -or $forensicAuditCount -ne 9){throw "Forensic acquisition template expected four sequential edges and nine audit events; found $forensicEdgeCount edges and $forensicAuditCount events."}
    if(@($forensicTemplateTasks|Where-Object{$_.description -match 'SHA-256|не подтверждает происхождение|does not establish provenance|не выполняет сбор с устройств|does not acquire device data'}).Count -lt 2){throw 'Forensic acquisition must record original/copy integrity, its provenance limitation, and no device acquisition.'}
    Complete-FixtureTemplate $forensicTemplateTasks
    Write-Output 'PASS forensic acquisition template creates five bounded tasks, four dependency edges and nine audit events with provenance limits'
    $malwareTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"malware_static_triage_v1"}'
    Assert-Status $malwareTemplate 201 'BLACK OPS lead can create the malware static triage template'
    $malwareTemplateTasks=@(($malwareTemplate.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $malwareTemplateTasks 4 'malware'
    if($malwareTemplateTasks.Count -ne 5 -or @($malwareTemplateTasks[0].dependsOn).Count -ne 0){throw 'Malware static triage template must return five tasks beginning with an unblocked task.'}
    for($malwareIndex=1;$malwareIndex -lt $malwareTemplateTasks.Count;$malwareIndex++){
        if(@($malwareTemplateTasks[$malwareIndex].dependsOn).Count -ne 1 -or $malwareTemplateTasks[$malwareIndex].dependsOn[0] -ne $malwareTemplateTasks[$malwareIndex-1].id){throw "Malware static triage dependency chain is invalid at step $($malwareIndex+1)."}
    }
    $malwareEdges=@(for($malwareIndex=1;$malwareIndex -lt $malwareTemplateTasks.Count;$malwareIndex++){"('$($malwareTemplateTasks[$malwareIndex].id)','$($malwareTemplateTasks[$malwareIndex-1].id)')"})
    $malwareEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($malwareEdges -join ','))")
    $malwareAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template malware_static_triage_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template malware_static_triage_v1%'))")
    if($malwareEdgeCount -ne 4 -or $malwareAuditCount -ne 9){throw "Malware static triage expected four sequential edges and nine audit events; found $malwareEdgeCount edges and $malwareAuditCount events."}
    $malwareDescriptions=(@($malwareTemplateTasks|ForEach-Object{$_.description}) -join ' ')
    if($malwareDescriptions -notmatch 'не запускать файл|does not execute|не исполняет образец' -or $malwareDescriptions -notmatch 'не передавать его внешним сервисам|external services' -or $malwareDescriptions -notmatch 'не подтверждает вредоносность|does not confirm maliciousness'){throw 'Malware static triage must preserve non-execution, external-sharing, and detection-limit disclosures.'}
    Complete-FixtureTemplate $malwareTemplateTasks
    Write-Output 'PASS malware static triage template creates five bounded tasks, four dependency edges and nine audit events without sample execution'
    $mixedTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipHttpErrorCheck -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"division_handoff_v1","steps":[{"title":"Unexpected"}]}'
    Assert-Status $mixedTemplate 400 'Built-in workflow rejects conflicting custom steps'
    $divisionTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"division_handoff_v1"}'
    Assert-Status $divisionTemplate 201 'BLACK OPS lead can create the division handoff workflow'
    $divisionTasks=@(($divisionTemplate.Content|ConvertFrom-Json).tasks)
    $divisionIds = @($divisionTasks | ForEach-Object { "'$($_.id)'::uuid" }) -join ','
    $divisionReviewIds = @($divisionTasks[2].id, $divisionTasks[5].id, $divisionTasks[6].id)
    for ($i=0; $i -lt $divisionTasks.Count; $i++) {
        if ($divisionTasks[$i].requiresIndependentReview -isnot [bool] -or
            $divisionTasks[$i].requiresIndependentReview -ne ($i -in @(2,5,6))) {
            throw 'Division workflow response must identify each independent review.'
        }
    }
    $divisionReviewSqlIds = @($divisionReviewIds | ForEach-Object { "'$_'::uuid" }) -join ','
    $divisionReviewCount = [int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id IN ($divisionIds) AND requires_independent_review")
    $divisionExpectedReviewCount = [int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id IN ($divisionReviewSqlIds) AND requires_independent_review")
    if ($divisionReviewCount -ne 3 -or $divisionExpectedReviewCount -ne 3) { throw 'Division workflow must require independent review at REVIEW, RESPONSE and REPORT.' }
    if($divisionTasks.Count -ne 7 -or @($divisionTasks[0].dependsOn).Count -ne 0){throw 'Division workflow must begin with an unblocked task and contain seven steps.'}
    for($divisionIndex=1;$divisionIndex -lt $divisionTasks.Count;$divisionIndex++){
        if(@($divisionTasks[$divisionIndex].dependsOn).Count -ne 1 -or $divisionTasks[$divisionIndex].dependsOn[0] -ne $divisionTasks[$divisionIndex-1].id){throw "Division dependency invalid at step $($divisionIndex+1)."}
    }
    $divisionEdges=@(for($divisionIndex=1;$divisionIndex -lt $divisionTasks.Count;$divisionIndex++){"('$($divisionTasks[$divisionIndex].id)','$($divisionTasks[$divisionIndex-1].id)')"})
    $protectedDivisionEdges=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND template_protected AND (task,depends_on) IN ($($divisionEdges -join ','))")
    if($protectedDivisionEdges -ne 6){throw 'Every division template dependency must be protected.'}
    $divisionEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($divisionEdges -join ','))")
    $divisionAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action IN ('task_created','task_dependency_added') AND detail LIKE 'Template division_handoff_v1%'")
    if($divisionEdgeCount -ne 6 -or $divisionAuditCount -ne 13){throw 'Division workflow must persist six dependencies and thirteen audit events.'}
    foreach($divisionTask in $divisionTasks[0..1]){
        foreach($state in @('in_progress','done')){
            $stepResult=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") ((@{status=$state;reason='Verify isolated division workflow prerequisites'}|ConvertTo-Json -Compress)))
            Assert-Status $stepResult 200 'Lead can resolve initial division workflow steps'
        }
    }
    $reviewDependencyRemoval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/dependencies/$($divisionTasks[2].id)/remove") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/dependencies/$($divisionTasks[2].id)/remove") ((@{dependsOn=$divisionTasks[2].id;reason='Reject bypass of independent review fixture'}|ConvertTo-Json -Compress)))
    Assert-Status $reviewDependencyRemoval 409 'Independent review prerequisite cannot be removed'
    $intermediateRemoval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/dependencies/$($divisionTasks[2].id)/remove") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/dependencies/$($divisionTasks[2].id)/remove") ((@{dependsOn=$divisionTasks[2].id;reason='Reject removal of protected template edge'}|ConvertTo-Json -Compress)))
    Assert-Status $intermediateRemoval 409 'Template dependency cannot be removed'
    $laterRemoval=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[4].id)/dependencies/$($divisionTasks[3].id)/remove") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[4].id)/dependencies/$($divisionTasks[3].id)/remove") ((@{dependsOn=$divisionTasks[3].id;reason='Reject bypass through intermediate task'}|ConvertTo-Json -Compress)))
    Assert-Status $laterRemoval 409 'Later template dependency cannot bypass review'
    $reviewCancel=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"cancelled","reason":"Reject cancellation of mandatory review"}'))
    Assert-Status $reviewCancel 409 'Mandatory independent review cannot be cancelled'
    $reviewLeadAssignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$otherFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $($divisionTasks[2].id));reason='Reject lead assignment to independent review'}|ConvertTo-Json -Compress)
    Assert-Status $reviewLeadAssignment 400 'Independent review cannot be assigned to operation lead'
    $leadReviewStart=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"in_progress","reason":"Reject lead starting independent review"}'))
    Assert-Status $leadReviewStart 403 'Lead cannot start independent review'
    $reviewAssignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $($divisionTasks[2].id));reason='Assign independent review to analyst fixture'}|ConvertTo-Json -Compress)
    Assert-Status $reviewAssignment 200 'Independent review can be assigned to a nonlead member'
    $reviewStart=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"in_progress","reason":"Start isolated independent review fixture"}'))
    Assert-Status $reviewStart 200 'Independent review can start after prerequisites'
    $inProgressReassign=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$null;expectedUpdatedAt=(Get-FixtureTaskVersion $($divisionTasks[2].id));reason='Reject changing reviewer during review'}|ConvertTo-Json -Compress)
    Assert-Status $inProgressReassign 409 'An in-progress independent review cannot be reassigned'
    $selfReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"done","reason":"Reject lead self review in fixture","reviewDecision":"approved"}'))
    Assert-Status $selfReview 403 'Lead cannot complete the independent division review'
    $independentFlag=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE id='$($divisionTasks[2].id)' AND requires_independent_review")
    if($independentFlag -ne 1){throw 'Independent review flag must be persisted.'}
    $missingDecision=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"done","reason":"Missing decision fixture"}'))
    Assert-Status $missingDecision 400 'Review completion requires an explicit decision'
    $rejectedReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"done","reason":"Independent review found missing evidence","reviewDecision":"rejected"}'))
    Assert-Status $rejectedReview 200 'Independent analyst can reject review'
    $blockedAnalysis=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/status") ('{"status":"in_progress","reason":"Reject downstream bypass fixture"}'))
    Assert-Status $blockedAnalysis 409 'Rejected review blocks downstream work'
    $reopenedReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"open","reason":"Request another independent review"}'))
    Assert-Status $reopenedReview 200 'Independent analyst can reopen rejected review'
    $restartedReview=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"in_progress","reason":"Recheck independent review fixture"}'))
    Assert-Status $restartedReview 200 'Independent analyst can restart review'
    $reviewComplete=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"done","reason":"Independent analyst completes review fixture","reviewDecision":"approved"}'))
    Assert-Status $reviewComplete 200 'Assigned nonlead can complete independent review'
    $analysisStart=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[3].id)/status") ('{"status":"in_progress","reason":"Start dependent analysis fixture"}'))
    Assert-Status $analysisStart 200 'Approved review allows dependent analysis'
    $reviewReopen=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/status") ('{"status":"open","reason":"Reject reopening after dependent start"}'))
    Assert-Status $reviewReopen 409 'Review cannot reopen after dependent work starts'
    $reviewReassign=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTasks[2].id)/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$null;expectedUpdatedAt=(Get-FixtureTaskVersion $($divisionTasks[2].id));reason='Reject reassignment of completed review'}|ConvertTo-Json -Compress)
    Assert-Status $reviewReassign 409 'Completed independent review cannot be reassigned'
    foreach($divisionIndex in 3..6){
        $divisionTask = $divisionTasks[$divisionIndex]
        $isReview = $divisionIndex -in @(5,6)
        if ($isReview) {
            $assignment = Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/assignee") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$outsiderFixtureId;expectedUpdatedAt=(Get-FixtureTaskVersion $divisionTask.id);reason='Assign independent handoff review'}|ConvertTo-Json -Compress)
            Assert-Status $assignment 200 'Assign independent handoff review'
            $cancel = Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") ('{"status":"cancelled","reason":"Reject review bypass"}'))
            Assert-Status $cancel 409 'Mandatory handoff review cannot be cancelled'
        }
        $headersForStep = if ($isReview) { $outsiderHeaders } else { $otherHeaders }
        $states = if ($divisionIndex -eq 3) { @('done') } else { @('in_progress','done') }
        foreach ($state in $states) {
            $body = @{status=$state;reason='Complete isolated division workflow fixture'}
            if ($isReview -and $state -eq 'done') { $body.reviewDecision='approved' }
            $stepResult = Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") -Method Post -SkipCertificateCheck -Headers $headersForStep -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$($divisionTask.id)/status") (($body|ConvertTo-Json -Compress)))
            Assert-Status $stepResult 200 'Complete division workflow step with required reviewer'
        }
    }
    $handoffTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"responsible_handoff_v1"}'
    Assert-Status $handoffTemplate 201 'BLACK OPS lead can create the responsible incident handoff template'
    $handoffTasks=@(($handoffTemplate.Content|ConvertFrom-Json).tasks)
    Assert-FixtureMandatoryReview $handoffTasks 4 'handoff'
    if($handoffTasks.Count -ne 5 -or @($handoffTasks[0].dependsOn).Count -ne 0){throw 'Responsible handoff must return five tasks beginning with an unblocked task.'}
    for($handoffIndex=1;$handoffIndex -lt $handoffTasks.Count;$handoffIndex++){
        if(@($handoffTasks[$handoffIndex].dependsOn).Count -ne 1 -or $handoffTasks[$handoffIndex].dependsOn[0] -ne $handoffTasks[$handoffIndex-1].id){throw "Responsible handoff dependency chain is invalid at step $($handoffIndex+1)."}
    }
    $handoffEdges=@(for($handoffIndex=1;$handoffIndex -lt $handoffTasks.Count;$handoffIndex++){"('$($handoffTasks[$handoffIndex].id)','$($handoffTasks[$handoffIndex-1].id)')"})
    $handoffEdgeCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies WHERE operation='$operationId' AND (task,depends_on) IN ($($handoffEdges -join ','))")
    $handoffAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND ((action='task_created' AND detail LIKE 'Template responsible_handoff_v1%') OR (action='task_dependency_added' AND detail LIKE 'Template responsible_handoff_v1%'))")
    if($handoffEdgeCount -ne 4 -or $handoffAuditCount -ne 9){throw "Responsible handoff expected four sequential edges and nine audit events; found $handoffEdgeCount edges and $handoffAuditCount events."}
    $handoffDescriptions=(@($handoffTasks|ForEach-Object{$_.description}) -join ' ')
    if($handoffDescriptions -notmatch 'сам никому ничего не отправляет|does not send anything' -or $handoffDescriptions -notmatch 'ненужные персональные данные|unnecessary personal data' -or $handoffDescriptions -notmatch 'внешняя отправка выполняются отдельно|external transmission is separate'){throw 'Responsible handoff must disclose no automatic sending, privacy minimization, and separate external transmission.'}
    Complete-FixtureTemplate $handoffTasks
    Write-Output 'PASS responsible incident handoff creates five bounded tasks, four dependency edges and nine audit events without automatic external sending'
    $reportContent="[MATERIAL $materialId] Operation report fixture`n`n[MESSAGE $($liveMessage.id)] Revision one; report versioning integration probe."
    $reportReason='Save first immutable operation report snapshot'
    $nonLeadReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{content=$reportContent;reason=$reportReason}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadReport 403 'Only an operation lead can create a server report version'
    $invalidReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content='';reason='short'}|ConvertTo-Json -Compress)
    Assert-Status $invalidReport 400 'Server report version enforces content and reason bounds'
    $oversizedReportContent='x' * 250001
    $oversizedReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$oversizedReportContent;reason='Reject report content over configured maximum'}|ConvertTo-Json -Compress)
    Assert-Status $oversizedReport 400 'Server report version rejects oversized Markdown snapshots'
    $missingReportVersion=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$reportContent;reason=$reportReason}|ConvertTo-Json -Compress)
    Assert-Status $missingReportVersion 400 'Report saves require an expected version'
    $negativeReportVersion=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$reportContent;reason=$reportReason;expectedVersion=-1}|ConvertTo-Json -Compress)
    Assert-Status $negativeReportVersion 400 'Negative report versions are rejected'
    foreach($badCitation in @('[TASK invalid]','[EVENT 42','[MATERIAL 00000000-0000-0000-0000-000000000000]')) {
        $badReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$badCitation;reason=$reportReason;expectedVersion=0}|ConvertTo-Json -Compress)
        Assert-Status $badReport 400 'Malformed report citations are rejected before creating a version'
        if(($badReport.Content|ConvertFrom-Json).error -ne 'malformed_black_ops_report_reference'){throw 'Unexpected malformed citation error.'}
    }
    $unknownCitation=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content="[TASK $([guid]::NewGuid())]";reason=$reportReason;expectedVersion=0}|ConvertTo-Json -Compress)
    Assert-Status $unknownCitation 400 'Unknown report citations are rejected'
    if(($unknownCitation.Content|ConvertFrom-Json).error -ne 'unknown_black_ops_report_reference'){throw 'Unexpected unknown citation error.'}
    $unknownMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content='[MESSAGE 9223372036854775807]';reason=$reportReason;expectedVersion=0}|ConvertTo-Json -Compress)
    Assert-Status $unknownMessage 400 'Unknown room message citations are rejected'
    if(($unknownMessage.Content|ConvertFrom-Json).error -ne 'unknown_black_ops_report_reference'){throw 'Unexpected unknown message citation error.'}
    $reportVersionOne=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$reportContent;reason=$reportReason;expectedVersion=0}|ConvertTo-Json -Compress)
    Assert-Status $reportVersionOne 201 'Operation lead can create an append-only server report version'
    $reportVersionOneBody=$reportVersionOne.Content|ConvertFrom-Json
    $expectedReportHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContent)))
    if($reportVersionOneBody.version -ne 1 -or $reportVersionOneBody.sha256 -ne $expectedReportHash){throw 'First report version did not return its monotonic version number and server-computed SHA-256.'}
    $reportContentTwo=$reportContent+"`n`nRevision two."
    $reportVersionTwo=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content=$reportContentTwo;reason='Save updated analyst findings in second version';expectedVersion=1}|ConvertTo-Json -Compress)
    $staleReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content='Stale report draft';reason='Concurrent report save fixture';expectedVersion=1}|ConvertTo-Json -Compress)
    Assert-Status $staleReport 409 'Stale report version cannot overwrite newer work'
    if(($staleReport.Content|ConvertFrom-Json).currentVersion -ne 2){throw 'Unexpected current report version.'}
    Assert-Status $reportVersionTwo 201 'Operation lead can append a second report version'
    $compareRoute=$base+"black-ops/operations/$operationId/report-versions/compare?before=1&after=2"
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'ReadMaterials') WHERE account='$outsiderFixtureId'"
    try {
        $restrictedMaterialHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $restrictedMaterialHistory 403 'Material citations require ReadMaterials to read report history'
        $restrictedMaterialCompare=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $restrictedMaterialCompare 403 'Material citations require ReadMaterials to compare reports'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$outsiderFixtureId'"
    }
    Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'Communicate') WHERE account='$outsiderFixtureId'"
    try {
        $restrictedHistory=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $restrictedHistory 403 'Message citations require Communicate to read report history'
        $restrictedCompare=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $restrictedCompare 403 'Message citations require Communicate to compare reports'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql WHERE account='$outsiderFixtureId'"
    }
    $compareRoute=$base+"black-ops/operations/$operationId/report-versions/compare?before=1&after=2"
    $comparison=Invoke-RestMethod $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders
    if($comparison.before.version -ne 1 -or $comparison.after.version -ne 2 -or
       $comparison.before.sha256 -ne $expectedReportHash -or
       $comparison.after.sha256 -ne [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContentTwo))) -or
       @($comparison.comparison.changes).Count -lt 1){throw 'Report comparison did not return verified version hashes and changes.'}
    $foreignComparison=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $foreignComparison 403 'Report comparison preserves membership isolation'
    $invalidComparison=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions/compare?before=2&after=1") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $invalidComparison 400 'Report comparison rejects reversed versions'
    $missingComparison=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions/compare?before=1&after=999") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $missingComparison 404 'Report comparison rejects missing versions'
    $reportVersionsResponse=Invoke-RestMethod ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders
    $reportVersions=@($reportVersionsResponse)
    if($reportVersions.Count -eq 1 -and $reportVersions[0] -is [array]){$reportVersions=@($reportVersions[0])}
    $expectedReportHashTwo=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContentTwo)))
    if($reportVersions.Count -ne 2 -or $reportVersions[0].version -ne 2 -or $reportVersions[0].content -ne $reportContentTwo -or $reportVersions[0].sha256 -ne $expectedReportHashTwo -or !$reportVersions[0].integrityVerified -or $reportVersions[1].version -ne 1 -or $reportVersions[1].content -ne $reportContent -or $reportVersions[1].sha256 -ne $expectedReportHash -or !$reportVersions[1].integrityVerified){
        $actualReportVersions=$reportVersions|ConvertTo-Json -Depth 4 -Compress
        throw "Operation member did not receive both immutable report snapshots in reverse version order with intact content/hash. Actual=$actualReportVersions; ExpectedHashes=$expectedReportHashTwo,$expectedReportHash; Count=$($reportVersions.Count)"
    }
    $olderReports=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions?before=2") -SkipCertificateCheck -Headers $outsiderHeaders
    $olderItems=@($olderReports.Content|ConvertFrom-Json)
    if($olderItems.Count -ne 1 -or $olderItems[0].version -ne 1 -or !$olderItems[0].integrityVerified){throw 'Report cursor did not return the verified older version.'}
    $emptyReports=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions?before=1") -SkipCertificateCheck -Headers $outsiderHeaders
    if($emptyReports.Content.Trim() -ne '[]'){throw 'Report cursor did not terminate.'}
    $invalidCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions?before=0") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $invalidCursor 400 'Report history rejects invalid cursor'
    $foreignCursor=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions?before=2") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $foreignCursor 403 'Report history cursor preserves membership isolation'
    $escapedReportContent=$reportContent.Replace("'","''")
    # A legacy or altered row can have a matching content hash and still exceed
    # the reference limit. Reading it must fail closed instead of returning 500.
    $invalidStoredContent=((1..2001 | ForEach-Object { "[EVENT $_]" }) -join ' ')
    $invalidStoredHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($invalidStoredContent)))
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$invalidStoredContent',sha256='$invalidStoredHash' WHERE operation='$operationId' AND version=1;"
    try {
        $invalidStoredRead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $invalidStoredRead 409 'Report history rejects excessive stored references'
        $invalidStoredCompare=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $invalidStoredCompare 409 'Report comparison rejects excessive stored references'
        $malformedStored='[MESSAGE invalid]'
        $malformedHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($malformedStored)))
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$malformedStored',sha256='$malformedHash' WHERE operation='$operationId' AND version=1;"
        $malformedStoredRead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $malformedStoredRead 409 'Report history rejects malformed stored references'
        $malformedStoredCompare=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $malformedStoredCompare 409 'Report comparison rejects malformed stored references'
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$escapedReportContent',sha256='$expectedReportHash' WHERE operation='$operationId' AND version=1;"
    }
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='tampered' WHERE operation='$operationId' AND version=1;"
    try{
        $tamperedReportRead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $tamperedReportRead 409 'Server report history fails closed when stored content no longer matches its saved SHA-256'
        $tamperedComparison=Invoke-WebRequest $compareRoute -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
        Assert-Status $tamperedComparison 409 'Report comparison fails closed on tampered content'
        if($tamperedReportRead.Content -match 'Revision one|Tampered report fixture'){throw 'Report integrity failure response leaked version content.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$escapedReportContent' WHERE operation='$operationId' AND version=1;"
    }
    $restoredReportRead=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $restoredReportRead 200 'Server report history resumes only after the fixture content is restored'
    $restoredReportVersions=@($restoredReportRead.Content|ConvertFrom-Json)
    if(@($restoredReportVersions|Where-Object{$_.version -eq 1 -and $_.content -eq $reportContent -and $_.integrityVerified}).Count -ne 1){throw 'Report history did not verify the restored version content against its saved SHA-256.'}
    $reportAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='report_version_created' AND detail LIKE 'Version %'")
    if($reportAuditCount -ne 2){throw "Each report version must be audited once; found $reportAuditCount."}
    Write-Output 'PASS BLACK OPS report versions are lead-created, member-readable, append-only snapshots with server hashes, read-time integrity checks, and audit entries'
    $raceTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Concurrent access revocation probe';description='Disposable task for a deterministic authorization race test';priority=1;assignedTo=$outsiderFixtureId}|ConvertTo-Json -Compress)
    Assert-Status $raceTaskResponse 201 'BLACK OPS lead can create a task for access-revocation race isolation'
    $raceTaskId=[string]($raceTaskResponse.Content|ConvertFrom-Json).id
    $operationLockProcess=$null;$permissionRevokeProcess=$null;$raceRequestJob=$null
    $operationLockSqlPath=Join-Path $tempDirectory ('astatradon-black-ops-operation-lock-'+$suffix+'.sql')
    $permissionRevokeSqlPath=Join-Path $tempDirectory ('astatradon-black-ops-permission-revoke-'+$suffix+'.sql')
    try {
        Set-Content -LiteralPath $operationLockSqlPath -Value "BEGIN; SELECT id FROM astatradon.black_ops_operations WHERE id='$operationId' FOR UPDATE; SELECT pg_sleep(8); COMMIT;" -Encoding ascii
        Set-Content -LiteralPath $permissionRevokeSqlPath -Value "BEGIN; UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'UpdateAssignedTasks'),changed_at=now(),reason='concurrent access revocation integration probe' WHERE account='$outsiderFixtureId'; SELECT pg_sleep(3); COMMIT;" -Encoding ascii
        $operationLockParameters=@{FilePath=$psql;ArgumentList=@('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f',$operationLockSqlPath);PassThru=$true}
        if($IsWindows){$operationLockParameters.WindowStyle='Hidden'}
        $operationLockProcess=Start-Process @operationLockParameters
        $operationLockReady=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($operationLockProcess.HasExited){throw 'BLACK OPS operation lock transaction ended before its lock could be verified.'}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND state='active' AND left(query,18)='SELECT pg_sleep(8)'") -gt 0){$operationLockReady=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$operationLockReady){throw 'Could not confirm the BLACK OPS operation row lock.'}
        $permissionRevokeParameters=@{FilePath=$psql;ArgumentList=@('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f',$permissionRevokeSqlPath);PassThru=$true}
        if($IsWindows){$permissionRevokeParameters.WindowStyle='Hidden'}
        $permissionRevokeProcess=Start-Process @permissionRevokeParameters
        $permissionRevokeReady=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($permissionRevokeProcess.HasExited){throw 'BLACK OPS permission revocation transaction ended before its lock could be verified.'}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND state='active' AND left(query,18)='SELECT pg_sleep(3)'") -gt 0){$permissionRevokeReady=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$permissionRevokeReady){throw 'Could not confirm the BLACK OPS permission revocation transaction.'}
        $raceBody=Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$raceTaskId/status") (@{status='in_progress';reason='Concurrent permission revocation regression probe'}|ConvertTo-Json -Compress)
        $raceRequestJob=Start-Job -ScriptBlock {param($uri,$requestHeaders,$requestBody);$response=Invoke-WebRequest $uri -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $requestHeaders -ContentType 'application/json' -Body $requestBody;[int]$response.StatusCode} -ArgumentList ($base+"black-ops/operations/$operationId/tasks/$raceTaskId/status"),$outsiderHeaders,$raceBody
        $requestAtAuthorizationLock=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($raceRequestJob.State -in @('Failed','Completed','Stopped')){break}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND wait_event_type='Lock' AND query LIKE '%FROM astatradon.black_ops_access access%' AND query LIKE '%FOR SHARE OF access, account, mfa%'") -gt 0){$requestAtAuthorizationLock=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$requestAtAuthorizationLock){throw 'The protected task request did not wait on the active capability revocation.'}
        Wait-Process -Id $permissionRevokeProcess.Id -Timeout 10 -ErrorAction Stop
        Wait-Process -Id $operationLockProcess.Id -Timeout 10 -ErrorAction Stop
        Wait-Job -Job $raceRequestJob -Timeout 10 | Out-Null
        if($raceRequestJob.State -ne 'Completed'){throw "BLACK OPS race request did not complete: $($raceRequestJob.State)."}
        $raceRequestStatus=[int](Receive-Job -Job $raceRequestJob -ErrorAction Stop | Select-Object -Last 1)
        if($raceRequestStatus -ne 403){throw "Concurrent BLACK OPS capability revocation must deny a request waiting on the in-flight revocation; got HTTP $raceRequestStatus."}
        if((Read-Sql "SELECT status FROM astatradon.black_ops_operation_tasks WHERE operation='$operationId' AND id='$raceTaskId'") -ne 'open'){throw 'Denied BLACK OPS task mutation changed the task after capability revocation.'}
    }
    finally {
        if($permissionRevokeProcess -and !$permissionRevokeProcess.HasExited){Wait-Process -Id $permissionRevokeProcess.Id -Timeout 15 -ErrorAction SilentlyContinue}
        if($operationLockProcess -and !$operationLockProcess.HasExited){Wait-Process -Id $operationLockProcess.Id -Timeout 15 -ErrorAction SilentlyContinue}
        if($raceRequestJob){Remove-Job -Job $raceRequestJob -Force -ErrorAction SilentlyContinue}
        Invoke-Sql "UPDATE astatradon.black_ops_access SET permissions=$blackOpsPermissionsSql,changed_at=now(),reason='restored after isolated race probe' WHERE account='$outsiderFixtureId'"
        Remove-Item -LiteralPath $operationLockSqlPath,$permissionRevokeSqlPath -Force -ErrorAction SilentlyContinue
    }
    $raceTaskCancelled=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$raceTaskId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$raceTaskId/status") ((@{status='cancelled';reason='Resolve isolated authorization race fixture'}|ConvertTo-Json -Compress)))
    Assert-Status $raceTaskCancelled 200 'BLACK OPS lead can resolve the isolated access-revocation race task'
    Write-Output 'PASS BLACK OPS capability revocation serializes with an in-flight task mutation and denies after commit'
    & (Join-Path $PSScriptRoot 'Test-BlackOpsLeaseOrdering.ps1') `
        -Base $base -OperationId $operationId -MemberId $outsiderFixtureId `
        -LeadHeaders $otherHeaders -MemberHeaders $outsiderHeaders -Psql $psql -PgPort $PgPort `
        -TempDirectory $tempDirectory -OriginalPermissions @('ViewOperations','ManageOperations','ManageMembers','ReadMaterials','SubmitMaterials','ReviewMaterials','ReadMatrix','EditMatrix','ReviewMatrix','ReadSurface','EditSurface','ReadTasks','ManageTasks','UpdateAssignedTasks','ManageApprovals','UseTools','Communicate')
    Write-Output 'PASS authorized mutation completes before a waiting capability revocation; later requests are denied'
    & (Join-Path $PSScriptRoot 'Test-BlackOpsLeaseOrdering.ps1') `
        -Base $base -OperationId $operationId -MemberId $outsiderFixtureId `
        -LeadHeaders $otherHeaders -MemberHeaders $outsiderHeaders -Psql $psql -PgPort $PgPort `
        -TempDirectory $tempDirectory -Revocation Session -OriginalPermissions @('ViewOperations','ManageOperations','ManageMembers','ReadMaterials','SubmitMaterials','ReviewMaterials','ReadMatrix','EditMatrix','ReviewMatrix','ReadSurface','EditSurface','ReadTasks','ManageTasks','UpdateAssignedTasks','ManageApprovals','UseTools','Communicate')
    Write-Output 'PASS session revocation waits for an authorized mutation and prevents subsequent requests'
    $nonmemberTaskStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/status") ((@{status='in_progress';reason='Nonmember status probe'}|ConvertTo-Json -Compress)))
    Assert-Status $nonmemberTaskStatus 403 'A nonmember cannot change operation task status'
    $assigneeTaskStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/status") ((@{status='in_progress';reason='Begin the assigned verification'}|ConvertTo-Json -Compress)))
    Assert-Status $assigneeTaskStatus 200 'Assigned operation member can start their task'
    $completedTaskStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/status") -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$taskId/status") ((@{status='done';reason='Verification completed successfully'}|ConvertTo-Json -Compress)))
    Assert-Status $completedTaskStatus 200 'Assigned operation member can complete their task'
    $nonLeadTask=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{title='Unauthorized task';description='Member cannot create task';priority=2}|ConvertTo-Json -Compress)
    Assert-Status $nonLeadTask 403 'Assigned analyst cannot create operation tasks'
    $taskHistory=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($taskHistory|Where-Object{$_.action -eq 'task_created' -and $_.detail -like "*$taskId*"}).Count -ne 1){throw 'Task creation was not recorded in operation audit history.'}
    $taskStatusHistory=@($taskHistory|Where-Object{$_.action -eq 'task_status_changed'})
    if($taskStatusHistory.Count -lt 1){throw 'Task status changes were not returned in operation audit history.'}
    $taskStatusAuditCount=[int](Read-Sql "SELECT count(*) FROM astatradon.black_ops_operation_audit WHERE operation='$operationId' AND action='task_status_changed' AND detail LIKE 'Task ${taskId}:%'")
    if($taskStatusAuditCount -lt 2){throw "Both assignee task status changes must be recorded in audit history; found $taskStatusAuditCount."}
    Write-Output 'PASS BLACK OPS tasks are lead-created, member-assigned, scoped, updated only by lead/assignee, and audited'
    $unfinishedTaskResponse=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{title='Closure gate task';description='Must be resolved before closure';priority=1}|ConvertTo-Json -Compress)
    Assert-Status $unfinishedTaskResponse 201 'BLACK OPS lead can create a task for closure-gate probe'
    $unfinishedTaskId=([string]($unfinishedTaskResponse.Content|ConvertFrom-Json).id)
    $closeWithUnfinished=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Attempt closure while task is unresolved')
    Assert-Status $closeWithUnfinished 409 'BLACK OPS cannot close an operation with unresolved tasks'
    if(([string]($closeWithUnfinished.Content|ConvertFrom-Json).error) -ne 'black_ops_tasks_not_resolved'){throw 'Unresolved-task closure denial returned an unexpected reason.'}
    $cancelUnfinished=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$unfinishedTaskId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (Add-FixtureTaskVersion ($base+"black-ops/operations/$operationId/tasks/$unfinishedTaskId/status") ((@{status='cancelled';reason='Cancel task after confirming scope change'}|ConvertTo-Json -Compress)))
    Assert-Status $cancelUnfinished 200 'BLACK OPS lead can cancel an unresolved task before closure'
    # Closure checks require all sections and a cited finding.
    $reportContentTwo = @"
## Краткое резюме
Изолированная проверка операции.
## Выводы аналитика
[MATERIAL $materialId] Материал проверен.
## Методика и ограничения
Проверка предоставленного материала.
## Цель и разрешённая область
Изолированная тестовая операция.
## Материалы и источники
[MATERIAL $materialId] Исходный материал.
## Сводная временная линия
[MESSAGE $($liveMessage.id)] Сообщение операции.
"@
    $closureHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContentTwo)))
    $escapedClosure=$reportContentTwo.Replace("'","''")
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$escapedClosure',sha256='$closureHash' WHERE operation='$operationId' AND version=2;"
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='tampered' WHERE operation='$operationId' AND version=(SELECT max(version) FROM astatradon.black_ops_operation_report_versions WHERE operation='$operationId');"
    try {
        $closeWithCorruptReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Verify final report integrity before closure')
        Assert-Status $closeWithCorruptReport 409 'BLACK OPS rejects closure with a corrupted final report'
        if(($closeWithCorruptReport.Content|ConvertFrom-Json).error -ne 'black_ops_report_integrity_check_failed'){throw 'Unexpected report integrity denial.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$($reportContentTwo.Replace("'","''"))' WHERE operation='$operationId' AND version=2;"
    }
    $invalidFinalContent='Malformed final report [TASK invalid]'
    $invalidFinalHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($invalidFinalContent)))
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$invalidFinalContent',sha256='$invalidFinalHash' WHERE operation='$operationId' AND version=2;"
    try {
        $invalidFinalClose=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Verify final report structure before closure')
        Assert-Status $invalidFinalClose 409 'BLACK OPS rejects closure with an invalid final report structure'
        if(($invalidFinalClose.Content|ConvertFrom-Json).error -ne 'black_ops_report_reference_check_failed'){throw 'Unexpected final report structure denial.'}
    } finally {
        $originalFinalHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContentTwo)))
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$($reportContentTwo.Replace("'","''"))',sha256='$originalFinalHash' WHERE operation='$operationId' AND version=2;"
    }
    $unknownFinalContent=$reportContentTwo + "`n`n[TASK $([guid]::NewGuid())]"
    $unknownFinalHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($unknownFinalContent)))
    Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$unknownFinalContent',sha256='$unknownFinalHash' WHERE operation='$operationId' AND version=2;"
    try {
        $unknownFinalClose=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Verify final report references before closure')
        Assert-Status $unknownFinalClose 409 'BLACK OPS rejects closure with unknown final report references'
        if(($unknownFinalClose.Content|ConvertFrom-Json).error -ne 'black_ops_report_reference_check_failed'){throw 'Unexpected final reference denial.'}
    } finally {
        $originalFinalHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($reportContentTwo)))
        Invoke-Sql "UPDATE astatradon.black_ops_operation_report_versions SET content='$($reportContentTwo.Replace("'","''"))',sha256='$originalFinalHash' WHERE operation='$operationId' AND version=2;"
    }
    Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET review_status='rejected' WHERE id='$materialId';"
    try {
        $unreviewedFinal=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Verify final material acceptance before closure')
        Assert-Status $unreviewedFinal 409 'Closure rejects a final report citing rejected material'
        if(($unreviewedFinal.Content|ConvertFrom-Json).error -ne 'black_ops_final_material_review_required'){throw 'Unexpected final material review denial.'}
    } finally {
        Invoke-Sql "UPDATE astatradon.black_ops_operation_materials SET review_status='accepted' WHERE id='$materialId';"
    }
    Invoke-Sql "BEGIN; ALTER TABLE astatradon.black_ops_material_custody DISABLE TRIGGER black_ops_material_custody_immutable_rows; UPDATE astatradon.black_ops_material_custody SET detail=detail || ' (modified final fixture)' WHERE material='$materialId' AND sequence_no=1; ALTER TABLE astatradon.black_ops_material_custody ENABLE TRIGGER black_ops_material_custody_immutable_rows; COMMIT;"
    try {
        $brokenCustodyFinal=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Verify final material custody before closure')
        Assert-Status $brokenCustodyFinal 409 'Closure rejects a cited material with a damaged custody history'
    } finally {
        Invoke-Sql "BEGIN; ALTER TABLE astatradon.black_ops_material_custody DISABLE TRIGGER black_ops_material_custody_immutable_rows; UPDATE astatradon.black_ops_material_custody SET detail=replace(detail,' (modified final fixture)','') WHERE material='$materialId' AND sequence_no=1; ALTER TABLE astatradon.black_ops_material_custody ENABLE TRIGGER black_ops_material_custody_immutable_rows; COMMIT;"
    }
    $closedStatusBody=@{status='closed';reason='Complete the integration transition'}|ConvertTo-Json -Compress
    $closedStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'closed' 'Complete the integration transition')
    Assert-Status $closedStatus 200 'BLACK OPS lead can close an active operation'
    $closedReport=Invoke-WebRequest ($base+"black-ops/operations/$operationId/report-versions") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{content='Late report';reason='Closed operation report denial';expectedVersion=2}|ConvertTo-Json -Compress)
    Assert-Status $closedReport 403 'Closed operation rejects new report versions'
    $closedUpload=Invoke-WebRequest ($base+"black-ops/operations/$operationId/materials/$materialId/file") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $fileUploadBody
    Assert-Status $closedUpload 409 'Closed operation rejects attachment uploads'
    $closedTemplate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/task-templates") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"templateId":"evidence_intake_v1"}'
    Assert-Status $closedTemplate 409 'Closed operation rejects workflow template creation'
    $closedMessage=Invoke-WebRequest ($base+"black-ops/operations/$operationId/messages") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{"body":"This message must not be added after closure."}'
    Assert-Status $closedMessage 403 'Closed operation rejects new tactical messages'
    $closedTaskReassignment=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/assignee") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assignedTo=$null;reason='Closed operation reassignment denial'}|ConvertTo-Json -Compress)
    Assert-Status $closedTaskReassignment 409 'Closed operation rejects task reassignment'
    $closedTaskDueDate=Invoke-WebRequest ($base+"black-ops/operations/$operationId/tasks/$taskId/due-date") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{dueAt=$null;reason='Closed operation deadline denial'}|ConvertTo-Json -Compress)
    Assert-Status $closedTaskDueDate 409 'Closed operation rejects task deadline changes'
    $closedSurfaceWrite=Invoke-WebRequest ($base+"black-ops/operations/$operationId/surface") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{assetType='service';identifier='closed.example:443';details='This write must be rejected after operation closure.';scopeReference='Loopback test container only';classification='fact';confidence=1;sourceReference='fixture:closed'}|ConvertTo-Json -Compress)
    Assert-Status $closedSurfaceWrite 403 'Closed operation rejects Attack Surface inventory writes'
    $invalidStatusBody=@{status='active';reason='Invalid transition from closed'}|ConvertTo-Json -Compress
    $invalidStatus=Invoke-WebRequest ($base+"black-ops/operations/$operationId/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $otherHeaders -ContentType 'application/json' -Body (New-OperationStatusBody 'active' 'Invalid transition from closed')
    Assert-Status $invalidStatus 409 'BLACK OPS rejects an invalid operation status transition'
    $historyAfter=@(Invoke-RestMethod ($base+"black-ops/operations/$operationId/history") -SkipCertificateCheck -Headers $otherHeaders)
    if(@($historyAfter|Where-Object{$_.action -eq 'status_changed'}).Count -lt 1){throw 'Operation status changes were not recorded in its history.'}
    Write-Output 'PASS BLACK OPS member-scoped operation creation, status transition, invalid-transition rejection, and audit history'
    Invoke-Sql "DELETE FROM astatradon.black_ops_access WHERE account IN ('$otherFixtureId','$outsiderFixtureId','$fixtureId') OR granted_by IN ('$otherFixtureId','$outsiderFixtureId','$fixtureId'); DELETE FROM astatradon.account_mfa WHERE account IN ('$otherFixtureId','$outsiderFixtureId','$fixtureId')"
    $foreignOrigin='https://cross-origin-probe.invalid'
    $cookieOnlyProfile=Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers @{Origin=$foreignOrigin;Cookie="access_token=$access; refresh_token=$refresh"} -SkipHttpErrorCheck
    Assert-Status $cookieOnlyProfile 401 'Bearer credentials in cookies do not authenticate an API request'
    if($cookieOnlyProfile.Headers['Access-Control-Allow-Origin'] -or $cookieOnlyProfile.Headers['Access-Control-Allow-Credentials']){
        throw 'Cross-origin profile response unexpectedly grants browser CORS access.'
    }
    $corsPreflight=Invoke-WebRequest ($base+'account/profile') -Method Options -SkipCertificateCheck -Headers @{
        Origin=$foreignOrigin
        'Access-Control-Request-Method'='GET'
        'Access-Control-Request-Headers'='authorization'
    } -SkipHttpErrorCheck
    if($corsPreflight.Headers['Access-Control-Allow-Origin'] -or $corsPreflight.Headers['Access-Control-Allow-Credentials']){
        throw 'API preflight unexpectedly grants cross-origin browser access.'
    }
    $cookieSessionCount=Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE access=decode('$accessHash','hex') AND refresh=decode('$refreshHash','hex')"
    if($cookieSessionCount -ne '1'){throw 'Cross-origin cookie-only probes changed or revoked the fixture session.'}
    Write-Output 'PASS cross-origin preflight grants no CORS access; cookie-only requests cannot authenticate or mutate session state'
    $unsafeUrlhausTargets=@(
        'http://127.0.0.1/',
        'http://0x7f000001/',
        'http://2130706433/',
        'http://0177.0.0.1/',
        'http://127.1/',
        'http://169.254.169.254/latest/meta-data/',
        'http://192.168.1.1/',
        'http://[::1]/',
        'http://[::8.8.8.8]/',
        'http://[2001:db8::1]/',
        'http://[fe80::1]/',
        'http://[fd00::1]/',
        'http://localhost/',
        'http://service.internal/',
        'file:///etc/passwd',
        'https://user:password@example.com/',
        'https://example.com/#fragment'
    )
    foreach($target in $unsafeUrlhausTargets){
        $urlhausProbe=@{ioc=$target}|ConvertTo-Json -Compress
        $urlhausRejected=Invoke-WebRequest ($base+'intel/urlhaus') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $urlhausProbe -SkipHttpErrorCheck
        Assert-Status $urlhausRejected 400 "URLhaus refuses non-public or ambiguous IOC URL: $target"
    }
    Write-Output 'PASS URLhaus IOC validation rejects local, private, metadata, unsupported-scheme, credentialed, and fragment URLs before provider access'
    $expiredAccessStored=Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE access=decode('$expiredAccessHash','hex') AND expires<=now() AND refresh_until>now()"
    if($expiredAccessStored -ne '1'){throw 'Expired-access fixture was not active in the database.'}
    $expiredAccessResponse=Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$expiredAccess} -SkipHttpErrorCheck
    Assert-Status $expiredAccessResponse 401 'Expired access token is rejected'
    $renewedExpiredSession=Invoke-WebRequest ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$expiredRefresh}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $renewedExpiredSession 200 'Valid refresh token renews an expired access session'
    $renewedExpiredSessionBody=$renewedExpiredSession.Content|ConvertFrom-Json
    $renewedAccessResponse=Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$renewedExpiredSessionBody.accessToken} -SkipHttpErrorCheck
    Assert-Status $renewedAccessResponse 200 'Renewed access token authenticates after expiry'
    $expiredRefreshStored=Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE refresh=decode('$expiredRefreshTokenHash','hex') AND refresh_until<=now()"
    if($expiredRefreshStored -notin @('0','1')){throw "Expired-refresh fixture has unexpected row count $expiredRefreshStored."}
    $expiredRefreshResponse=Invoke-WebRequest ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$expiredRefreshToken}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $expiredRefreshResponse 401 'Expired refresh token is rejected'
    if($expiredRefreshStored -eq '0'){Write-Output 'PASS expired refresh fixture was already removed by startup session cleanup'}
    Invoke-Sql "DELETE FROM astatradon.sessions WHERE account='$fixtureId' AND device_name IN ('Expired access test','Expired refresh test')"
    Write-Output 'PASS access and refresh token expiry; active refresh can renew only the expired access credential'
    foreach($route in $adminReadRoutes){
        $memberDenied=Invoke-WebRequest ($base+$route) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
        Assert-Status $memberDenied 403 "Member cannot read administrative route: $route"
    }
    Write-Output "PASS Member role denied all $($adminReadRoutes.Count) administrative read routes"
    foreach($route in $adminWriteRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true;Headers=$headers}
        if($route.method -ne 'Delete'){$request.ContentType='application/json';$request.Body=$route.body.Replace('"fixture"',('"'+$username+'"'))}
        $memberDenied=Invoke-WebRequest @request
        Assert-Status $memberDenied 403 "Member cannot perform administrative write: $($route.method) $($route.route)"
    }
    Write-Output "PASS Member role denied all $($adminWriteRoutes.Count) administrative write routes"
    Invoke-Sql "UPDATE astatradon.accounts SET role='Owner' WHERE id='$fixtureId'"
    $unconfiguredOwnerProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if($unconfiguredOwnerProfile.capabilities.isOwner -or $unconfiguredOwnerProfile.capabilities.canManagePlatform -or $unconfiguredOwnerProfile.capabilities.canManageRoles){throw 'An unconfigured Owner role received server-backed owner or administrative capabilities.'}
    foreach($route in $adminReadRoutes){
        $fakeOwnerDenied=Invoke-WebRequest ($base+$route) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
        Assert-Status $fakeOwnerDenied 403 "Unconfigured Owner cannot read administrative route: $route"
    }
    foreach($route in $adminWriteRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true;Headers=$headers}
        if($route.method -ne 'Delete'){$request.ContentType='application/json';$request.Body=$route.body.Replace('"fixture"',('"'+$username+'"'))}
        $fakeOwnerDenied=Invoke-WebRequest @request
        Assert-Status $fakeOwnerDenied 403 "Unconfigured Owner cannot perform administrative write: $($route.method) $($route.route)"
    }
    Write-Output 'PASS unconfigured Owner role denied every administrative route and receives no elevated capability'
    Stop-TestApi $api
    $api=Start-TestApi
    $configuredOwnerProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$configuredOwnerProfile.capabilities.isOwner -or !$configuredOwnerProfile.capabilities.canManagePlatform -or !$configuredOwnerProfile.capabilities.canManageRoles){throw 'The configured Owner did not receive the expected server-derived capabilities.'}
    $ownerMfaBlockedAccess=Invoke-WebRequest ($base+'account/admin/black-ops/access') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{accountId=$otherFixtureId;enabled=$true;reason='Owner MFA gate probe';reauthPassword=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $ownerMfaBlockedAccess 409 'BLACK OPS membership changes require enrolled Owner MFA'
    if(($ownerMfaBlockedAccess.Content|ConvertFrom-Json).error -ne 'owner_mfa_required_for_black_ops_administration' -or (Read-Sql "SELECT count(*) FROM astatradon.black_ops_access WHERE account='$otherFixtureId'") -ne '0') {throw 'The Owner MFA gate created or changed BLACK OPS membership.'}
    Write-Output 'PASS configured Owner without MFA cannot grant BLACK OPS access and leaves membership unchanged'
    $invalidOwnerIncident=Invoke-WebRequest ($base+'account/admin/status/incidents') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body '{"component":"invalid-fixture-component","status":"Operational","title":"Invalid test fixture","message":"Authorization probe","startsAt":null,"endsAt":null}' -SkipHttpErrorCheck
    Assert-Status $invalidOwnerIncident 400 'Configured Owner passes authorization and reaches incident validation without creating a record'
    $ownerSettings=Invoke-RestMethod ($base+'platform/settings') -SkipCertificateCheck
    $ownerSettingsBody=@{
        supportEmail=if($null -eq $ownerSettings.supportEmail){''}else{$ownerSettings.supportEmail}
        officialGitHubUrl=if($null -eq $ownerSettings.officialGitHubUrl){''}else{$ownerSettings.officialGitHubUrl}
        officialWebsiteUrl=if($null -eq $ownerSettings.officialWebsiteUrl){''}else{$ownerSettings.officialWebsiteUrl}
        platformName=if($null -eq $ownerSettings.platformName){''}else{$ownerSettings.platformName}
        reauthPassword=$fixturePassword
    } | ConvertTo-Json -Compress
    $ownerSettingsWrite=Invoke-WebRequest ($base+'account/admin/platform-settings') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $ownerSettingsBody -SkipHttpErrorCheck
    Assert-Status $ownerSettingsWrite 204 'Configured Owner can save the unchanged platform settings without modifying them'
    $ownerSettingsAfter=Invoke-RestMethod ($base+'platform/settings') -SkipCertificateCheck
    foreach($field in @('supportEmail','officialGitHubUrl','officialWebsiteUrl','platformName')){
        if($ownerSettingsAfter.$field -cne $ownerSettings.$field){throw "Owner no-op settings probe changed $field."}
    }
    $releaseVersionA="0.5.0-test-$suffix-a";$releaseVersionB="0.5.0-test-$suffix-b";$releaseHash='a'*64
    $unsafeReleaseUrls=@('/download/../control','/download/%2e%2e/control','/download/%252e%252e/control','/download/folder\..\control','/download//control','/download/./control','https://trusted.example.invalid@evil.example.invalid/file.zip')
    for($i=0;$i -lt $unsafeReleaseUrls.Count;$i++){
        $invalidReleaseBody=@{version="0.5.0-test-$suffix-unsafe-$i";channel='Beta';title='Unsafe URL fixture';notes='Must be rejected before persistence';downloadUrl=$unsafeReleaseUrls[$i];sha256=$releaseHash;sizeBytes=100;minOs='Windows test'}|ConvertTo-Json -Compress
        $invalidRelease=Invoke-WebRequest ($base+'account/admin/releases') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $invalidReleaseBody -SkipHttpErrorCheck
        Assert-Status $invalidRelease 400 "Release endpoint rejects unsafe download URL: $($unsafeReleaseUrls[$i])"
    }
    Write-Output 'PASS release creation rejects encoded and literal traversal, ambiguous paths, backslashes, and credential-masked HTTPS authorities'
    $releaseA=@{version=$releaseVersionA;channel='Beta';title='Release edit fixture A';notes='Integration test fixture';downloadUrl='/download/release.json';sha256=$releaseHash;sizeBytes=101;minOs='Windows test'}|ConvertTo-Json -Compress
    $createdReleaseResponseA=Invoke-WebRequest ($base+'account/admin/releases') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $releaseA -SkipHttpErrorCheck
    if([int]$createdReleaseResponseA.StatusCode -ne 201){throw "Configured Owner release creation returned HTTP $($createdReleaseResponseA.StatusCode): $($createdReleaseResponseA.Content)"}
    $createdReleaseA=$createdReleaseResponseA.Content|ConvertFrom-Json
    $releaseFixtureIds.Add([long]$createdReleaseA.id)
    $releaseB=@{version=$releaseVersionB;channel='Beta';title='Release edit fixture B';notes='Integration test fixture';downloadUrl='/download/release.json';sha256=$releaseHash;sizeBytes=102;minOs='Windows test'}|ConvertTo-Json -Compress
    $createdReleaseB=Invoke-RestMethod ($base+'account/admin/releases') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $releaseB
    $releaseFixtureIds.Add([long]$createdReleaseB.id)
    $releaseUpdate=@{version=$releaseVersionA;channel='Stable';title='Release edit fixture A updated';notes='Updated metadata fixture';downloadUrl='/download/release.json';sha256=$releaseHash;sizeBytes=201;minOs='Windows test'}|ConvertTo-Json -Compress
    $releaseUpdated=Invoke-WebRequest ($base+"account/admin/releases/$($createdReleaseA.id)") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $releaseUpdate -SkipHttpErrorCheck
    Assert-Status $releaseUpdated 204 'Configured Owner can update an existing release row'
    $releaseRows=Invoke-RestMethod ($base+'account/admin/releases') -SkipCertificateCheck -Headers $headers;$releaseRow=$null
    foreach($candidateRelease in @($releaseRows)){if([string]::Equals([string]$candidateRelease.version,[string]$releaseVersionA,[StringComparison]::Ordinal)){$releaseRow=$candidateRelease;break}}
    if($null -eq $releaseRow -or $releaseRow.version -ne $releaseVersionA -or $releaseRow.channel -ne 'Stable' -or $releaseRow.title -ne 'Release edit fixture A updated' -or $releaseRow.sizeBytes -ne 201){throw "Release update did not persist the requested metadata: $($releaseRow|ConvertTo-Json -Compress)."}
    $duplicateReleaseUpdate=@{version=$releaseVersionB;channel='Beta';title='Duplicate release version';notes='Should be rejected';downloadUrl='/download/release.json';sha256=$releaseHash;sizeBytes=202;minOs='Windows test'}|ConvertTo-Json -Compress
    $duplicateRelease=Invoke-WebRequest ($base+"account/admin/releases/$($createdReleaseA.id)") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $duplicateReleaseUpdate -SkipHttpErrorCheck
    Assert-Status $duplicateRelease 409 'Release update rejects a version already owned by another release'
    $releaseRowsAfterConflict=Invoke-RestMethod ($base+'account/admin/releases') -SkipCertificateCheck -Headers $headers;$releaseRowAfterConflict=$null
    foreach($candidateRelease in @($releaseRowsAfterConflict)){if([string]::Equals([string]$candidateRelease.version,[string]$releaseVersionA,[StringComparison]::Ordinal)){$releaseRowAfterConflict=$candidateRelease;break}}
    if($null -eq $releaseRowAfterConflict -or $releaseRowAfterConflict.version -ne $releaseVersionA -or $releaseRowAfterConflict.channel -ne 'Stable' -or $releaseRowAfterConflict.title -ne 'Release edit fixture A updated' -or $releaseRowAfterConflict.sizeBytes -ne 201){throw 'Rejected duplicate version update changed the existing release metadata.'}
    $releaseAudit=Read-Sql "SELECT count(*) FROM astatradon.admin_audit WHERE action='release.updated' AND reason LIKE 'release:$($createdReleaseA.id)%'"
    if($releaseAudit -ne '1'){throw 'Successful release update did not create its audit entry.'}
    Write-Output 'PASS Owner can update release metadata; duplicate versions conflict and successful changes are audited'
    foreach($releaseId in $releaseFixtureIds){$withdrawn=Invoke-WebRequest ($base+"account/admin/releases/$releaseId") -Method Delete -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck;Assert-Status $withdrawn 204 'Release edit fixture can be withdrawn after verification'}
    Write-Output 'PASS configured Owner capabilities and owner-only operations; incident/settings probes leave persistent state unchanged'
    Stop-TestApi $api
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    $api=Start-TestApi
    $accountRoutes=@(
        @{method='Get';route='account/black-ops/access'},
        @{method='Get';route='account/mfa/status'},
        @{method='Post';route='account/mfa/enroll';body='{"password":"authorization probe"}'},
        @{method='Post';route='account/mfa/confirm';body='{"code":"000000"}'},
        @{method='Post';route='account/mfa/disable';body='{"password":"authorization probe","code":"000000"}'},
        @{method='Get';route='account/sessions'},
        @{method='Get';route='account/security/login-history'},
        @{method='Put';route='account/security/login-history/1/read'},
        @{method='Post';route='account/revoke-session';body='{"family":"00000000-0000-0000-0000-000000000001"}'},
        @{method='Post';route='account/device-trust/challenges/enroll'},
        @{method='Post';route='account/device-trust/enroll';body='{"challengeId":"00000000-0000-0000-0000-000000000001","password":"authorization probe","publicKeySpki":"AA==","signature":"AA==","name":"Probe","operatingSystem":"Windows","appVersion":"0.5.0","installationId":"00000000000000000000000000000001"}'},
        @{method='Get';route='account/device-trust'},
        @{method='Post';route='account/device-trust/revoke';body='{"deviceId":"00000000-0000-0000-0000-000000000001","password":"authorization probe"}'},
        @{method='Post';route='account/device-trust/revoke-all';body='{"password":"authorization probe"}'},
        @{method='Post';route='account/revoke-all'},
        @{method='Post';route='account/delete';body='{}'},
        @{method='Get';route='account/profile'},
        @{method='Put';route='account/profile';body='{}'},
        @{method='Get';route='account/notifications'},
        @{method='Put';route='account/notifications/1/read'},
        @{method='Get';route='account/progression'},
        @{method='Get';route='account/progression/history'}
    )
    $communityAuthRoutes=@(
        @{method='Post';route='academy/quiz/check';body='{"courseId":"osint-fundamentals","answerIndex":1}'},
        @{method='Get';route='forum/topics'},
        @{method='Post';route='forum/topics';body='{"category":"General","title":"Authorization probe","body":"Authorization probe"}'},
        @{method='Put';route='forum/topics/1';body='{"category":"General","title":"Authorization probe","body":"Authorization probe"}'},
        @{method='Put';route='forum/topics/1/vote';body='{"helpful":true}'},
        @{method='Put';route='forum/topics/1/bookmark';body='{"bookmarked":true}'},
        @{method='Post';route='forum/topics/1/views';body='{}'},
        @{method='Post';route='forum/topics/1/reactions';body='{"emoji":"👍"}'},
        @{method='Get';route='forum/topics/1/posts'},
        @{method='Post';route='forum/topics/1/posts';body='{"body":"Authorization probe"}'},
        @{method='Put';route='forum/topics/1/posts/1';body='{"body":"Authorization probe"}'},
        @{method='Put';route='forum/topics/1/subscription';body='{"subscribed":true}'},
        @{method='Post';route='forum/topics/1/reports';body='{"reason":"Authorization probe"}'},
        @{method='Get';route='community/channels'},
        @{method='Get';route='community/role-catalog'},
        @{method='Get';route='community/professional-status-catalog'},
        @{method='Post';route='auth/moderation-appeals';body=(@{mode='status';email='unauthenticated-probe@example.invalid';password='invalid-probe-password'}|ConvertTo-Json -Compress)},
        @{method='Get';route='community/channels/general/messages'},
        @{method='Get';route='community/channels/general/events'},
        @{method='Get';route='community/blocks'},
        @{method='Get';route='community/blocks/1'},
        @{method='Post';route='community/blocks/1'},
        @{method='Delete';route='community/blocks/1'},
        @{method='Post';route='community/channels/general/messages';body='{"body":"Authorization probe"}'},
        @{method='Put';route='community/messages/1';body='{"body":"Authorization probe"}'},
        @{method='Delete';route='community/messages/1'},
        @{method='Post';route='community/messages/1/pin';body='{"pinned":true}'},
        @{method='Post';route='community/messages/1/reactions';body='{"emoji":"👍"}'},
        @{method='Post';route='community/messages/1/reports';body='{"reason":"Authorization probe"}'},
        @{method='Get';route='community/dialogs'},
        @{method='Post';route='community/dialogs';body='{"recipientAstatId":0}'},
        @{method='Get';route='community/dialogs/1/messages'},
        @{method='Post';route='community/dialogs/1/messages';body='{"body":"Authorization probe"}'},
        @{method='Get';route='community/search?q=authorization'},
        @{method='Get';route='dispatch'},
        @{method='Post';route='dispatch/1/read'},
        @{method='Get';route='support/tickets'},
        @{method='Post';route='support/tickets';body='{"category":"Technical","subject":"Authorization probe","body":"Authorization probe"}'},
        @{method='Get';route='support/tickets/1/messages'},
        @{method='Post';route='support/tickets/1/messages';body='{"body":"Authorization probe"}'},
        @{method='Post';route='support/tickets/1/reopen'},
        @{method='Put';route='support/tickets/1/rating';body='{"rating":5}'},
        @{method='Post';route='support/tickets/1/attachments';body='{"fileName":"probe.txt","contentBase64":"cHJvYmU="}'},
        @{method='Get';route='support/tickets/1/attachments/1'},
        @{method='Get';route='rank/leaderboard'},
        @{method='Post';route='academy/ctf/submit';body='{"challengeId":"lab-base64-warmup","answer":"ASTAT{offline_lab}"}'},
        @{method='Post';route='academy/complete';body='{"courseId":"osint-fundamentals","answerIndex":1}'}
    )
    $communityPublicRoutes=@(
        @{method='Get';route='achievements/catalog'},
        @{method='Get';route='academy/catalog'},
        @{method='Get';route='releases'},
        @{method='Get';route='roadmap/items'},
        @{method='Get';route='status/incidents'},
        @{method='Get';route='profiles/authorization-probe'},
        @{method='Get';route='dispatch/public'}
    )
    $declaredAccountRouteCount=0
    foreach($sourceFile in @('src/AstatRadon.Server/Program.cs','src/AstatRadon.Server/CommunityEndpoints.cs')){
        $source=Get-Content -Raw (Join-Path $root $sourceFile)
        $declaredAccountRouteCount += [regex]::Matches($source,'app\.Map(?:Get|Post|Put|Delete|Patch)\("/account/(?!admin/)').Count
    }
    if($declaredAccountRouteCount -ne $accountRoutes.Count){throw "Private account authorization matrix is incomplete: source declares $declaredAccountRouteCount non-admin account routes; tests cover $($accountRoutes.Count)."}
    foreach($route in $accountRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true}
        if($route.body){$request.ContentType='application/json';$request.Body=$route.body}
        $response=Invoke-WebRequest @request
        Assert-Status $response 401 "Private account route requires an active session: $($route.method) $($route.route)"
    }
    Write-Output "PASS all $($accountRoutes.Count) private account routes require an active session"
    $deviceAuthRoutes=@(
        @{method='Post';route='auth/device/challenge';body='{}'},
        @{method='Post';route='auth/device/login';body='{}'}
    )
    foreach($route in $deviceAuthRoutes){
        $response=Invoke-WebRequest ($base+$route.route) -Method $route.method -SkipCertificateCheck -ContentType 'application/json' -Body $route.body -SkipHttpErrorCheck
        Assert-Status $response 401 "Trusted-device endpoint rejects an unauthenticated request: $($route.route)"
    }
    Write-Output "PASS all $($deviceAuthRoutes.Count) trusted-device authentication routes reject malformed unauthenticated requests"
    foreach($route in $communityAuthRoutes){
        $request=@{Uri=($base+$route.route);Method=$route.method;SkipCertificateCheck=$true;SkipHttpErrorCheck=$true}
        if($route.ContainsKey('body')){$request.ContentType='application/json';$request.Body=$route.body}
        $response=Invoke-WebRequest @request
        Assert-Status $response 401 "Unauthenticated community route is denied: $($route.method) $($route.route)"
    }
    Write-Output "PASS all $($communityAuthRoutes.Count) authenticated Community feature routes reject anonymous requests"
    $communityProbes=[System.Collections.Generic.List[object]]::new()
    foreach($route in $adminReadRoutes){$communityProbes.Add([pscustomobject]@{Method='Get';Path='/'+(($route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $adminWriteRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $blackOpsRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $accountRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $deviceAuthRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $communityAuthRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    foreach($route in $communityPublicRoutes){$communityProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    $communitySource=Get-Content -Raw (Join-Path $root 'src/AstatRadon.Server/CommunityEndpoints.cs')
    $communityDeclarations=[regex]::Matches($communitySource,'app\.Map(Get|Post|Put|Patch|Delete)\("([^\"]+)"')
    foreach($declaration in $communityDeclarations){
        $parts=[System.Collections.Generic.List[string]]::new()
        foreach($part in $declaration.Groups[2].Value.Trim('/').Split('/')){
            if($part -match '^\{[^}:]+:long\}$'){$parts.Add('\d+')}
            elseif($part -match '^\{[^}:]+:guid\}$'){$parts.Add('[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}')}
            elseif($part -match '^\{[^}]+\}$'){$parts.Add('[^/]+')}
            else{$parts.Add([regex]::Escape($part))}
        }
        $pattern='^/'+($parts -join '/')+'$'
        $matchingProbeIndexes=[System.Collections.Generic.List[int]]::new()
        for($index=0;$index -lt $communityProbes.Count;$index++){
            if($communityProbes[$index].Method -ieq $declaration.Groups[1].Value -and $communityProbes[$index].Path -match $pattern){$matchingProbeIndexes.Add($index)}
        }
        if($matchingProbeIndexes.Count -ne 1){throw "Community route $($declaration.Groups[1].Value) $($declaration.Groups[2].Value) maps to $($matchingProbeIndexes.Count) classified route probes; expected exactly one."}
        $communityProbes.RemoveAt($matchingProbeIndexes[0])
    }
    if($communityDeclarations.Count -ne 86){throw "Community endpoint inventory changed to $($communityDeclarations.Count) routes; review the explicit auth/public classification and update this inventory assertion."}
    Write-Output "PASS all $($communityDeclarations.Count) Community endpoints have exactly one explicit auth, private-account, admin, or public classification"
    $programProbes=[System.Collections.Generic.List[object]]::new()
    foreach($probe in $communityProbes){$programProbes.Add($probe)}
    $programOtherRoutes=@(
        @{method='Get';route='intel/dns'},
        @{method='Post';route='intel/dns'},
        @{method='Get';route='intel/ripe/ip'},
        @{method='Post';route='intel/ripe/ip'},
        @{method='Get';route='intel/ripe/asn'},
        @{method='Post';route='intel/ripe/asn'},
        @{method='Get';route='intel/rdap/domain'},
        @{method='Post';route='intel/rdap/domain'},
        @{method='Get';route='intel/certificates'},
        @{method='Post';route='intel/certificates'},
        @{method='Get';route='intel/providers'},
        @{method='Post';route='intel/threatfox'},
        @{method='Post';route='intel/urlhaus'},
        @{method='Post';route='intel/registration-country'},
        @{method='Get';route='intel/cve'},
        @{method='Get';route='intel/cpe-vulnerabilities?cpe=invalid'},
        @{method='Get';route='intel/epss?cve=not-a-cve'},
        @{method='Get';route='intel/kev'},
        @{method='Get';route='health'},
        @{method='Get';route='api/health'},
        @{method='Get';route='status/health'},
        @{method='Get';route='status/health/history'},
        @{method='Post';route='auth/register'},
        @{method='Get';route='confirm'},
        @{method='Get';route='confirm.js'},
        @{method='Post';route='auth/confirm'},
        @{method='Post';route='auth/resend'},
        @{method='Post';route='auth/forgot'},
        @{method='Post';route='auth/login'},
        @{method='Post';route='auth/refresh'},
        @{method='Post';route='auth/logout'},
        @{method='Post';route='auth/reset'},
        @{method='Get';route='platform/settings'}
    )
    foreach($route in $programOtherRoutes){$programProbes.Add([pscustomobject]@{Method=$route.method;Path='/'+(($route.route -split '\?',2)[0].Trim('/'))})}
    $programSource=Get-Content -Raw (Join-Path $root 'src/AstatRadon.Server/Program.cs')
    $programDeclarations=[System.Collections.Generic.List[object]]::new()
    foreach($match in [regex]::Matches($programSource,'app\.Map(Get|Post|Put|Patch|Delete)\("([^\"]+)"')){$programDeclarations.Add([pscustomobject]@{Method=$match.Groups[1].Value;Template=$match.Groups[2].Value})}
    foreach($match in [regex]::Matches($programSource,'app\.MapMethods\("([^\"]+)"\s*,\s*\[([^\]]+)\]')){
        foreach($method in [regex]::Matches($match.Groups[2].Value,'"(GET|POST|PUT|PATCH|DELETE)"')){$programDeclarations.Add([pscustomobject]@{Method=$method.Groups[1].Value.Substring(0,1)+$method.Groups[1].Value.Substring(1).ToLowerInvariant();Template=$match.Groups[1].Value})}
    }
    foreach($declaration in $programDeclarations){
        $parts=[System.Collections.Generic.List[string]]::new()
        $hasOptionalRoom=$declaration.Template -match '/\{[^}]+\?\}$'
        $routeTemplate=$declaration.Template -replace '/\{[^}]+\?\}$',''
        foreach($part in $routeTemplate.Trim('/').Split('/')){
            if($part -match '^\{[^}:]+:long\}$'){$parts.Add('\d+')}
            elseif($part -match '^\{[^}:]+:guid\}$'){$parts.Add('[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}')}
            elseif($part -match '^\{[^}]+\}$'){$parts.Add('[^/]+')}
            else{$parts.Add([regex]::Escape($part))}
        }
        $pattern='^/'+($parts -join '/')+$(if($hasOptionalRoom){'(?:/[^/]+)?'}else{''})+'$'
        $matchingProbeIndexes=[System.Collections.Generic.List[int]]::new()
        for($index=0;$index -lt $programProbes.Count;$index++){
            if($programProbes[$index].Method -ieq $declaration.Method -and $programProbes[$index].Path -match $pattern){$matchingProbeIndexes.Add($index)}
        }
        if($matchingProbeIndexes.Count -ne 1){throw "Program.cs route $($declaration.Method) $($declaration.Template) maps to $($matchingProbeIndexes.Count) classified route probes; expected exactly one."}
        $programProbes.RemoveAt($matchingProbeIndexes[0])
    }
    if($programDeclarations.Count -ne 154){throw "Program.cs endpoint inventory changed to $($programDeclarations.Count) method/path routes; review the explicit auth/public classification and update this inventory assertion."}
    if($programProbes.Count -ne 0){$unclassified=$programProbes|ForEach-Object{$_.Method+' '+$_.Path};throw "Route probes are not declared in Program.cs or CommunityEndpoints.cs: $($unclassified -join ', ')."}
    Write-Output "PASS all $($programDeclarations.Count) Program.cs method/path routes have exactly one explicit auth, private-account, admin, or public classification"
    $oversizedJson='{"padding":"'+('A' * (3 * 1024 * 1024))+'"}'
    $oversizedHandler=[System.Net.Http.HttpClientHandler]::new()
    $oversizedHandler.ServerCertificateCustomValidationCallback=[System.Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $oversizedClient=[System.Net.Http.HttpClient]::new($oversizedHandler)
    $oversizedRequest=[System.Net.Http.HttpRequestMessage]::new([System.Net.Http.HttpMethod]::Post,($base+'auth/login'))
    $oversizedRequest.Version=[Version]::new(1,1);$oversizedRequest.VersionPolicy=[System.Net.Http.HttpVersionPolicy]::RequestVersionExact
    $oversizedRequest.Headers.ExpectContinue=$true
    $oversizedRequest.Content=[System.Net.Http.StringContent]::new($oversizedJson,[Text.Encoding]::UTF8,'application/json')
    $oversizedHttpResponse=$oversizedClient.SendAsync($oversizedRequest).GetAwaiter().GetResult()
    $oversizedResponse=[pscustomobject]@{StatusCode=[int]$oversizedHttpResponse.StatusCode;Content=$oversizedHttpResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult()}
    Assert-Status $oversizedResponse 413 'Kestrel rejects request bodies larger than 3 MiB'
    if(($oversizedResponse.Content | ConvertFrom-Json).code -ne 'payload_too_large'){throw 'Oversized request did not return the structured 413 response.'}
    $oversizedJson=$null
    $oversizedLoginEmail=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=('a'*255);password='bounded-input-probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $oversizedLoginEmail 401 'Login rejects email values longer than the shared 254-character account limit'
    if([string]$oversizedLoginEmail.Headers['Cache-Control'] -ne 'no-store'){throw 'Authentication responses must disable caching.'}

    $memberProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    $profileResponse=Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    Assert-Status $profileResponse 200 'Authenticated profile route is available'
    if([string]$profileResponse.Headers['Cache-Control'] -ne 'no-store'){throw 'Private account profile responses must disable caching.'}
    $sessionsResponse=Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    Assert-Status $sessionsResponse 200 'Authenticated account session list is available'
    if([string]$sessionsResponse.Headers['Cache-Control'] -ne 'no-store'){throw 'Private session inventory responses must disable caching.'}
    $supportResponse=Invoke-WebRequest ($base+'support/tickets') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $supportResponse 200 'Authenticated support ticket list is available'
    if([string]$supportResponse.Headers['Cache-Control'] -ne 'no-store'){throw 'Authenticated support responses must disable caching.'}
    if($memberProfile.capabilities.canModerateCommunity -or $memberProfile.capabilities.canManageRoles -or $memberProfile.capabilities.isOwner){throw 'Member profile exposed administrative capabilities.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Moderator' WHERE id='$fixtureId'"
    $moderatorProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$moderatorProfile.capabilities.canModerateCommunity -or !$moderatorProfile.capabilities.canManageUsers -or $moderatorProfile.capabilities.canManageRoles -or $moderatorProfile.capabilities.canViewAuditLogs){throw 'Moderator capabilities do not match server authorization.'}
    $moderatorAudit=Invoke-WebRequest ($base+'account/admin/audit') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $moderatorAudit 403 'Moderator cannot read administrative audit logs without ViewAuditLogs'
    if([string]$moderatorAudit.Headers['Cache-Control'] -ne 'no-store'){throw 'Denied administrative responses must also disable caching.'}
    $moderatorUsers=Invoke-WebRequest ($base+"account/admin/users?query=$username") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $moderatorUsers 200 'Moderator user search follows the ManageUsers permission'
    if([string]$moderatorUsers.Headers['Cache-Control'] -ne 'no-store'){throw 'Sensitive administrative user search responses must disable caching.'}
    $moderatorReset=Invoke-WebRequest ($base+'account/admin/reset') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_boundary_user';reason='permission boundary integration';password='authorization probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $moderatorReset 403 'Moderator cannot start an administrative password reset without ManageAccounts'
    $moderatorDelete=Invoke-WebRequest ($base+'account/admin/delete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_boundary_user';confirmation='missing_boundary_user';reason='permission boundary integration';password='authorization probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $moderatorDelete 403 'Moderator cannot anonymize an account without ManageAccounts'
    $moderatorWarnBody=@{userName=$otherUsername;action='warn';reason='moderator member-scope integration'}|ConvertTo-Json -Compress
    $moderatorWarn=Invoke-WebRequest ($base+'account/admin/moderation') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $moderatorWarnBody -SkipHttpErrorCheck
    Assert-Status $moderatorWarn 204 'Moderator can warn a Member within the moderation scope'
    $moderatedUserNotifications=Invoke-RestMethod ($base+'account/notifications') -SkipCertificateCheck -Headers $otherHeaders
    $moderationNotification=@($moderatedUserNotifications|Where-Object {$_.type -eq 'account' -and $_.ticketId -eq 0 -and $_.summary -match 'предупреждение'}|Select-Object -First 1)
    if($moderationNotification.Count -ne 1){throw 'Applied warning was not delivered to the affected account notification feed.'}
    $moderationNotificationRead=Invoke-WebRequest ($base+'account/notifications/'+$moderationNotification[0].id+'/read') -Method Put -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $moderationNotificationRead 204 'Affected account can mark its moderation notification read'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$otherFixtureId'"
    $moderatorPeerWarn=Invoke-WebRequest ($base+'account/admin/moderation') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $moderatorWarnBody -SkipHttpErrorCheck
    Assert-Status $moderatorPeerWarn 403 'Moderator cannot warn an Admin above the moderation scope'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$otherFixtureId'"
    Invoke-Sql "UPDATE astatradon.accounts SET role='ContentManager' WHERE id='$fixtureId'"
    $publisherProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if($publisherProfile.capabilities.canPublishNews -or $publisherProfile.capabilities.canManageAcademy){throw 'ContentManager must not inherit Owner-only news publishing or Academy permissions.'}
    $publisherNewsBody=@{title="Content manager fixture $suffix";summary='Permission integration fixture';body='Isolated test content';category='Announcement';pinned=$false}|ConvertTo-Json -Compress
    $publisherNews=Invoke-WebRequest ($base+'account/admin/news') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $publisherNewsBody -SkipHttpErrorCheck
    Assert-Status $publisherNews 403 'ContentManager cannot publish Owner-only official news'
    Assert-Status (Invoke-WebRequest ($base+'account/admin/academy/catalog') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 403 'ContentManager cannot access academy catalog without ManageAcademy permission'
    Invoke-Sql "UPDATE astatradon.accounts SET role='AcademyManager' WHERE id='$fixtureId'"
    $academyManagerProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$academyManagerProfile.capabilities.canManageAcademy -or $academyManagerProfile.capabilities.canPublishNews){throw 'AcademyManager profile capabilities do not match its catalog permissions.'}
    Assert-Status (Invoke-WebRequest ($base+'account/admin/academy/catalog') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 200 'AcademyManager can read academy catalog with ManageAcademy permission'
    Assert-Status (Invoke-WebRequest ($base+"account/admin/academy/progression/$fixtureId") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 403 'AcademyManager cannot read Owner-only cross-account learning progress'
    Assert-Status (Invoke-WebRequest ($base+'account/admin/news') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $publisherNewsBody -SkipHttpErrorCheck) 403 'AcademyManager cannot publish news without PublishNews permission'
    Write-Output 'PASS ContentManager and AcademyManager capabilities match server authorization; official news remains Owner-only'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    $adminProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$adminProfile.capabilities.canModerateCommunity -or !$adminProfile.capabilities.canManageRoles -or !$adminProfile.capabilities.canViewAuditLogs -or $adminProfile.capabilities.isOwner){throw 'Admin capabilities do not match server authorization.'}
    $wrongResetProof=Invoke-WebRequest ($base+'account/admin/reset') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_reauth_target';reason='critical-action reauthentication';password='wrong password'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongResetProof 401 'Administrative password reset rejects an incorrect reauthentication password'
    $validResetProof=Invoke-WebRequest ($base+'account/admin/reset') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_reauth_target';reason='critical-action reauthentication';password=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $validResetProof 404 'Administrative password reset accepts fresh password proof before target lookup'
    $wrongDeleteProof=Invoke-WebRequest ($base+'account/admin/delete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_reauth_target';confirmation='missing_reauth_target';reason='critical-action reauthentication';password='wrong password'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongDeleteProof 401 'Administrative account deletion rejects an incorrect reauthentication password'
    $validDeleteProof=Invoke-WebRequest ($base+'account/admin/delete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName='missing_reauth_target';confirmation='missing_reauth_target';reason='critical-action reauthentication';password=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $validDeleteProof 404 'Administrative account deletion accepts fresh password proof before target lookup'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    Write-Output 'PASS account capabilities are computed by the server and follow the authorization hierarchy'

    $memberRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Guest';reason='member permission boundary'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $memberRoleAttempt 403 'Member cannot assign roles'
    $memberCatalogAttempt=Invoke-WebRequest ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $memberCatalogAttempt 403 'Member cannot read administrative role catalog'
    Invoke-Sql "UPDATE astatradon.accounts SET role='SuperAdministrator' WHERE id='$fixtureId'"
    $broaderRoleAssignment=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='SecurityOfficer';reason='permission-boundary regression'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $broaderRoleAssignment 403 'Role assignment rejects permissions broader than the actor'
    $targetRoleAfterDeniedAssignment=Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'"
    $broaderRoleAuditCount=Read-Sql "SELECT count(*) FROM astatradon.admin_audit WHERE actor='$fixtureId' AND target='$otherFixtureId' AND action='role_changed' AND reason='permission-boundary regression'"
    if($targetRoleAfterDeniedAssignment -ne 'Member' -or $broaderRoleAuditCount -ne '0'){throw 'Denied broader-permission assignment changed the target role or created a success audit row.'}
    Write-Output 'PASS rejected broader-permission role assignment leaves account and audit state unchanged'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    $adminRoleCatalog=Invoke-RestMethod ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $headers
    $ownerRoleDefinition=@($adminRoleCatalog|Where-Object {$_.key -eq 'Owner'})
    if($adminRoleCatalog.Count -ne 19 -or $ownerRoleDefinition.Count -ne 1 -or $ownerRoleDefinition[0].assignable -or $ownerRoleDefinition[0].permissions -notcontains 'ManagePlatform'){throw 'Administrative role catalog did not return expected protected metadata.'}
    Write-Output 'PASS role catalog access is permission-gated and exposes protected-role metadata'
    $capabilityMap=@{
        canModerateCommunity='ModerateCommunity';canManageUsers='ManageUsers';canManageRoles='ManageRoles';
        canViewAuditLogs='ViewAuditLogs';canManagePlatform='ManagePlatform';canPublishNews='PublishNews';canManageSecurity='ManageSecurity';
        canManageSupport='ManageSupport';canManageProfessionalStatuses='ManageProfessionalStatuses'
    }
    foreach($catalogRole in $adminRoleCatalog){
        Invoke-Sql "UPDATE astatradon.accounts SET role='$($catalogRole.key)' WHERE id='$fixtureId'"
        $roleProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
        foreach($capability in $capabilityMap.GetEnumerator()){
            $expectedCapability=($catalogRole.key -ne 'Owner') -and (@($catalogRole.permissions) -contains $capability.Value)
            if([bool]$roleProfile.capabilities.($capability.Key) -ne $expectedCapability){throw "Role capability mismatch for $($catalogRole.key)/$($capability.Key)."}
        }
        $securityPolicies=Invoke-WebRequest ($base+'account/admin/security-policies') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
        $expectedSecurityPolicyStatus=if(($catalogRole.key -ne 'Owner') -and (@($catalogRole.permissions) -contains 'ManageSecurity')){200}else{403}
        Assert-Status $securityPolicies $expectedSecurityPolicyStatus "ManageSecurity gates security-policy snapshot for $($catalogRole.key)"
        if($expectedSecurityPolicyStatus -eq 200){
            $securityPolicyBody=$securityPolicies.Content|ConvertFrom-Json
            if($securityPolicyBody.apiRequestsPerMinute -lt 1 -or $securityPolicyBody.authenticationRequestsPerMinute -lt 1 -or !$securityPolicyBody.authenticationRateLimitedEndpoints -or $securityPolicies.Headers['Cache-Control'] -notmatch 'no-store'){throw "Security-policy snapshot is incomplete or cacheable for $($catalogRole.key)."}
            if($securityPolicyBody.PSObject.Properties.Name -match 'TotpEncryptionKey|Secret|Password|Token'){throw 'Security-policy snapshot exposed secret material.'}
        }
        if($roleProfile.capabilities.isOwner){throw "Unconfigured test account was marked as Owner for role $($catalogRole.key)."}
    }
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    Write-Output 'PASS authenticated capability projection matches every built-in role catalog permission; unconfigured Owner is not trusted'
    $statusCatalogDenied=Invoke-WebRequest ($base+'account/admin/professional-statuses') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $statusCatalogDenied 403 'Administrator without status permission cannot access status catalog'
    Invoke-Sql "UPDATE astatradon.accounts SET role='SuperAdministrator' WHERE id='$fixtureId'"
    $statusCatalog=Invoke-RestMethod ($base+'account/admin/professional-statuses') -SkipCertificateCheck -Headers $headers
    $statusUsers=Invoke-RestMethod ($base+'account/admin/professional-statuses/users?query='+[uri]::EscapeDataString($username)) -SkipCertificateCheck -Headers $headers
    if(@($statusUsers|Where-Object {$_.accountId -eq $fixtureId -and $_.role -eq 'SuperAdministrator' -and $_.professionalStatus -eq 'Member'}).Count -ne 1){throw 'Professional status search did not return the minimal user record with separated role/status.'}
    $requiredProfessionalStatuses=@('Developer','SecurityResearcher','OSINTInvestigator','PenetrationTester','DigitalForensicsAnalyst','MalwareAnalyst','ReverseEngineer','NetworkEngineer','RedTeam','BlueTeam','PurpleTeam','BugBountyHunter','Instructor','VerifiedExpert')
    if(@($statusCatalog|Where-Object {$_.key -in $requiredProfessionalStatuses}).Count -ne $requiredProfessionalStatuses.Count -or @($statusCatalog|Where-Object {$_.key -eq 'Analyst'}).Count -ne 1){throw 'Professional status catalog is missing a required built-in status.'}
    $statusUpdate=Invoke-WebRequest ($base+"account/admin/users/$fixtureId/professional-status") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Analyst';reason='professional status integration'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $statusUpdate 204 'Authorized administrator assigns a professional status'
    $statusProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if($statusProfile.professionalStatus -ne 'Analyst' -or $statusProfile.roles -notcontains 'SuperAdministrator'){throw 'Profile did not separate the administrative role from professional status.'}
    $statusHistory=Invoke-RestMethod ($base+"account/admin/users/$fixtureId/professional-status-history") -SkipCertificateCheck -Headers $headers
    if(@($statusHistory|Where-Object {$_.oldStatus -eq 'Member' -and $_.newStatus -eq 'Analyst' -and $_.reason -eq 'professional status integration'}).Count -ne 1){throw 'Professional status change history was not stored.'}
    Write-Output 'PASS professional status assignment is separately authorized, returned in profile, and audited'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$fixtureId'"
    $roleKey='custom_testops_'+$suffix
    $customRole=@{key=$roleKey;title='Test Operations';description='Temporary integration role';color='#22AA77';icon='shield-check';priority=450;permissions=@('ModerateCommunity','ManageUsers');assignable=$true;reauthPassword=$fixturePassword}|ConvertTo-Json -Compress
    $roleCreate=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $customRole -SkipHttpErrorCheck
    Assert-Status $roleCreate 201 'Administrator creates a scoped custom role'
    $roleElevate=@{key='custom_testelevated';title='Invalid';description='Cannot receive owner privilege';color='#FF0000';icon='shield';priority=450;permissions=@('ManagePlatform');assignable=$true}|ConvertTo-Json -Compress
    $roleElevateAttempt=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $roleElevate -SkipHttpErrorCheck
    Assert-Status $roleElevateAttempt 400 'Custom role cannot receive owner-only platform permission'
    $rolePriorityEscalate=@{key='custom_testhigh';title='Invalid';description='Cannot outrank actor';color='#FF0000';icon='shield';priority=500;permissions=@();assignable=$true}|ConvertTo-Json -Compress
    $rolePriorityAttempt=Invoke-WebRequest ($base+'account/admin/role-definitions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $rolePriorityEscalate -SkipHttpErrorCheck
    Assert-Status $rolePriorityAttempt 403 'Custom role cannot meet or outrank its creator'
    $customAssignment=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role=$roleKey;reason='custom role integration';reauthPassword=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $customAssignment 204 'Administrator assigns an assignable custom role'
    $roleCategoryAudit=Invoke-RestMethod ($base+'account/admin/audit?source=role&action=role_changed') -SkipCertificateCheck -Headers $headers
    if(@($roleCategoryAudit|Where-Object {$_.source -eq 'role' -and $_.action -eq 'role_changed' -and $_.target -eq $otherUsername -and $_.reason -eq 'custom role integration'}).Count -ne 1 -or @($roleCategoryAudit|Where-Object {$_.source -ne 'role' -or $_.action -ne 'role_changed'}).Count -ne 0){throw 'Audit Center category filter did not return only matching role-change entries.'}
    $longAuditSource=Invoke-WebRequest ($base+('account/admin/audit?source='+('x'*81))) -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers
    Assert-Status $longAuditSource 400 'Audit category filter is bounded'
    Write-Output 'PASS Audit Center category filter returns only the selected source and rejects oversized source keys'
    $roleCatalog=Invoke-RestMethod ($base+'community/role-catalog') -SkipCertificateCheck -Headers $headers
    if(@($roleCatalog|Where-Object {$_.key -eq $roleKey -and $_.title -eq 'Test Operations' -and $_.assignable}).Count -ne 1){throw 'Community role catalog did not expose the current custom role metadata.'}
    $professionalStatusCatalogRoute=$communityAuthRoutes|Where-Object {$_.route -eq 'community/professional-status-catalog'}|Select-Object -First 1
    Assert-Status (Invoke-WebRequest ($base+$professionalStatusCatalogRoute.route) -SkipCertificateCheck -SkipHttpErrorCheck) 401 'Unauthenticated professional-status catalog access is denied'
    $professionalStatusCatalog=Invoke-RestMethod ($base+$professionalStatusCatalogRoute.route) -SkipCertificateCheck -Headers $headers
    if(@($professionalStatusCatalog|Where-Object {$_.key -eq 'Analyst' -and $_.title -eq 'Analyst'}).Count -ne 1){throw 'Shared professional-status catalog did not expose the Analyst status.'}
    $customMessage=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body="custom-role-filter-$suffix"}|ConvertTo-Json -Compress)
    $customRoleMessages=Invoke-RestMethod ($base+"community/channels/general/messages?roleFilter=role%3A$roleKey") -SkipCertificateCheck -Headers $headers
    if(@($customRoleMessages|Where-Object {$_.id -eq $customMessage.id}).Count -ne 1){throw 'Nexus custom-role filter did not return the matching author message.'}
    Invoke-Sql "UPDATE astatradon.accounts SET professional_status='Analyst' WHERE id='$otherFixtureId'"
    $customStatusMessage=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body="custom-status-filter-$suffix"}|ConvertTo-Json -Compress)
    $customStatusMessages=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=status%3AAnalyst') -SkipCertificateCheck -Headers $headers
    if(@($customStatusMessages|Where-Object {$_.id -eq $customStatusMessage.id}).Count -ne 1){throw 'Nexus professional-status filter did not return the matching author message.'}
    $unknownStatusFilter=Invoke-WebRequest ($base+'community/channels/general/messages?roleFilter=status%3Ano_such_status') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $unknownStatusFilter 400 'Nexus filter rejects a status key absent from the live catalog'
    $customStatusKey='custom_filter_'+$suffix
    Invoke-Sql "INSERT INTO astatradon.professional_statuses(status_key,title,description,color,icon,display_priority,is_system) VALUES('$customStatusKey','Filter fixture','Disposable integration status','#22AA77','badge',10,false); UPDATE astatradon.accounts SET professional_status='$customStatusKey' WHERE id='$otherFixtureId'"
    $customStatusMessage=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body="custom-status-filter-$suffix"}|ConvertTo-Json -Compress)
    $customStatusFilter=Invoke-RestMethod ($base+"community/channels/general/messages?roleFilter=status%3A$customStatusKey") -SkipCertificateCheck -Headers $headers
    if(@($customStatusFilter|Where-Object {$_.id -eq $customStatusMessage.id}).Count -ne 1){throw 'Nexus professional-status filter did not resolve a custom status from the live catalog.'}
    Invoke-Sql "UPDATE astatradon.accounts SET professional_status='Member' WHERE id='$otherFixtureId'; DELETE FROM astatradon.professional_statuses WHERE status_key='$customStatusKey'"
    Write-Output 'PASS Nexus status filter matches built-in and custom professional-status assignments and rejects unknown catalog keys'
    $customRoleSearch=Invoke-RestMethod ($base+"community/search?q=custom-role-filter-$suffix&roleFilter=role%3A$roleKey") -SkipCertificateCheck -Headers $headers
    if(@($customRoleSearch|Where-Object {$_.id -eq $customMessage.id}).Count -ne 1){throw 'Nexus search custom-role filter did not return the matching author message.'}
    Write-Output 'PASS community role catalog and Nexus history/search filters include assigned custom roles'
    $customChannel='customrole_'+$suffix
    Invoke-Sql "INSERT INTO astatradon.chat_channels(slug,title,access_role,post_mode,allowed_roles) VALUES('$customChannel','Custom role policy fixture','$roleKey','Everyone',ARRAY[]::text[])"
    try{
        $customChannelPolicy=@{postMode='Selected';allowedRoles=@($roleKey);isClosed=$false}|ConvertTo-Json -Compress
        $customChannelPolicyResponse=Invoke-WebRequest ($base+"account/admin/community/channels/$customChannel") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $customChannelPolicy -SkipHttpErrorCheck
        Assert-Status $customChannelPolicyResponse 204 'Channel policy accepts a catalog-backed custom role'
        $customRoleChannels=Invoke-RestMethod ($base+'community/channels') -SkipCertificateCheck -Headers $otherHeaders
        if(@($customRoleChannels|Where-Object {$_.slug -eq $customChannel}).Count -ne 1){throw 'An assigned custom role could not discover a channel protected by that role.'}
        $customChannelMessage=Invoke-RestMethod ($base+"community/channels/$customChannel/messages") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body="custom-channel-role-$suffix"}|ConvertTo-Json -Compress)
        if(!$customChannelMessage.id){throw 'A selected custom role could not post to its configured channel.'}
        $ownerChannelPolicy=@{postMode='Selected';allowedRoles=@('Owner');isClosed=$false}|ConvertTo-Json -Compress
        $ownerChannelPolicyResponse=Invoke-WebRequest ($base+"account/admin/community/channels/$customChannel") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $ownerChannelPolicy -SkipHttpErrorCheck
        Assert-Status $ownerChannelPolicyResponse 400 'Owner cannot be granted through a channel allowlist'
        Invoke-Sql "UPDATE astatradon.accounts SET professional_status='Analyst' WHERE id='$otherFixtureId'"
        $analystChannelPolicy=@{postMode='Selected';allowedRoles=@('Analyst');isClosed=$false}|ConvertTo-Json -Compress
        $analystChannelPolicyResponse=Invoke-WebRequest ($base+"account/admin/community/channels/$customChannel") -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $analystChannelPolicy -SkipHttpErrorCheck
        Assert-Status $analystChannelPolicyResponse 204 'Channel policy accepts a catalog-backed professional status'
        $analystChannelMessage=Invoke-RestMethod ($base+"community/channels/$customChannel/messages") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body="custom-channel-status-$suffix"}|ConvertTo-Json -Compress)
        if(!$analystChannelMessage.id){throw 'A selected professional status could not post to its configured channel.'}
        Write-Output 'PASS dynamic channel visibility, custom-role posting, professional-status posting, and Owner allowlist protection'
    } finally {
        Invoke-Sql "DELETE FROM astatradon.chat_messages WHERE channel='$customChannel'; DELETE FROM astatradon.chat_channels WHERE slug='$customChannel'; UPDATE astatradon.accounts SET professional_status='Member' WHERE id='$otherFixtureId'"
    }
    $customProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $otherHeaders
    if(!$customProfile.capabilities.canModerateCommunity -or !$customProfile.capabilities.canManageUsers -or $customProfile.capabilities.canManageRoles){throw 'Custom role capabilities did not match its stored permissions.'}
    $customModerationQueue=Invoke-WebRequest ($base+'account/admin/community/reports') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customModerationQueue 200 'Custom ModerateCommunity permission grants community moderation access'
    $customCatalogDenied=Invoke-WebRequest ($base+'account/admin/role-catalog') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customCatalogDenied 403 'Custom role without ManageRoles cannot administer roles'
    $customUpdate=@{title='Test Operations Updated';description='Updated temporary integration role';color='#118855';icon='shield';priority=400;permissions=@('ManageUsers');assignable=$true;reauthPassword=$fixturePassword}|ConvertTo-Json -Compress
    $roleUpdate=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $customUpdate -SkipHttpErrorCheck
    Assert-Status $roleUpdate 204 'Administrator edits a custom role without increasing priority'
    $rolePriorityIncrease=@{title='Test Operations Updated';description='Priority must remain capped';color='#118855';icon='shield';priority=450;permissions=@('ManageUsers');assignable=$true;reauthPassword=$fixturePassword}|ConvertTo-Json -Compress
    $rolePriorityIncreaseAttempt=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $rolePriorityIncrease -SkipHttpErrorCheck
    Assert-Status $rolePriorityIncreaseAttempt 400 'Administrator cannot increase an existing custom role priority'
    $customProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $otherHeaders
    if($customProfile.capabilities.canModerateCommunity -or !$customProfile.capabilities.canManageUsers){throw 'Custom role permission edits were not applied to subsequent authorization checks.'}
    $customModerationDenied=Invoke-WebRequest ($base+'account/admin/community/reports') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $customModerationDenied 403 'Role priority alone does not grant moderation access'
    $roleDeleteBody=@{reauthPassword=$fixturePassword}|ConvertTo-Json -Compress
    $assignedRoleDelete=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey+'/delete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $roleDeleteBody -SkipHttpErrorCheck
    Assert-Status $assignedRoleDelete 409 'Assigned custom role cannot be deleted'
    $customHistory=Invoke-RestMethod ($base+'account/admin/role-definitions/'+$roleKey+'/history') -SkipCertificateCheck -Headers $headers
    if(@($customHistory|Where-Object {$_.action -eq 'created'}).Count -ne 1 -or @($customHistory|Where-Object {$_.action -eq 'updated'}).Count -ne 1){throw 'Custom role create/edit history was not recorded.'}
    Write-Output 'PASS custom role metadata, permission scoping, updates, assignment guards, and history'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$otherFixtureId'"
    $lockProcess=$null
    $lockSqlPath=Join-Path $tempDirectory ('astatradon-role-race-'+$suffix+'.sql')
    try {
        Set-Content -LiteralPath $lockSqlPath -Value "BEGIN; UPDATE astatradon.platform_roles SET permissions=ARRAY['ManageSecurity'] WHERE role_key='$roleKey'; SELECT pg_sleep(8); COMMIT;" -Encoding ascii
        $lockStartParameters=@{FilePath=$psql;ArgumentList=@('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f',$lockSqlPath);PassThru=$true}
        if($IsWindows){$lockStartParameters.WindowStyle='Hidden'}
        $lockProcess=Start-Process @lockStartParameters
        $lockReady=$false
        for($attempt=0;$attempt -lt 80;$attempt++){
            if($lockProcess.HasExited){throw 'Concurrent role update transaction ended before its lock could be verified.'}
            if((Read-Sql "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND state='active' AND left(query,18)='SELECT pg_sleep(8)'") -gt 0){$lockReady=$true;break}
            Start-Sleep -Milliseconds 100
        }
        if(!$lockReady){throw 'Could not confirm the concurrent role update held its database lock.'}
        $raceTimer=[Diagnostics.Stopwatch]::StartNew()
        $raceAssignment=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role=$roleKey;reason='concurrent role permission regression'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        $raceTimer.Stop()
        Write-Output "INFO concurrent role assignment returned HTTP $($raceAssignment.StatusCode) after $([math]::Round($raceTimer.Elapsed.TotalSeconds,2)) seconds"
        Assert-Status $raceAssignment 403 'Role assignment rechecks permissions after a concurrent role update'
        if($raceTimer.Elapsed.TotalSeconds -lt 1.5){throw 'Role assignment did not wait for the concurrent role definition lock.'}
    }
    finally {
        if($lockProcess -and !$lockProcess.HasExited){Wait-Process -Id $lockProcess.Id -Timeout 15 -ErrorAction SilentlyContinue}
        Remove-Item -LiteralPath $lockSqlPath -Force -ErrorAction SilentlyContinue
    }
    if((Read-Sql "SELECT permissions @> ARRAY['ManageSecurity'] FROM astatradon.platform_roles WHERE role_key='$roleKey'") -ne 't'){throw 'Concurrent role update did not commit its test permission change.'}
    if((Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'") -ne 'Member'){throw 'Concurrent permission denial changed the target account role.'}
    if(@((Invoke-RestMethod ($base+'account/admin/audit') -SkipCertificateCheck -Headers $headers)|Where-Object {$_.target -eq $otherUsername -and $_.action -eq 'role_changed' -and $_.reason -eq 'concurrent role permission regression'}).Count -ne 0){throw 'Denied concurrent role assignment was recorded as successful.'}
    Write-Output 'PASS concurrent role permission changes cannot authorize a stale assignment'
    $selfRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$username;role='Owner';reason='self promotion probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $selfRoleAttempt 403 'Administrator cannot promote own account'
    $ownerRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Owner';reason='protected role probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $ownerRoleAttempt 403 'Administrator cannot assign Owner role'
    $peerRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Admin';reason='peer promotion probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $peerRoleAttempt 403 'Administrator cannot assign peer-level role'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Admin' WHERE id='$otherFixtureId'"
    $equalPriorityRoleAttempt=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Guest';reason='equal-priority target probe';reauthPassword=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $equalPriorityRoleAttempt 403 'Administrator cannot change an equal-priority administrator role'
    if((Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'") -ne 'Admin'){throw 'Denied equal-priority role assignment changed the target role.'}
    if(@((Invoke-RestMethod ($base+'account/admin/audit') -SkipCertificateCheck -Headers $headers)|Where-Object {$_.target -eq $otherUsername -and $_.action -eq 'role_changed' -and $_.reason -eq 'equal-priority target probe'}).Count -ne 0){throw 'Denied equal-priority role assignment was recorded as successful.'}
    Write-Output 'PASS equal-priority account management is denied without changing the target or recording a successful role change'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$otherFixtureId'"
    $validRoleChange=Invoke-WebRequest ($base+'account/admin/roles') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{userName=$otherUsername;role='Guest';reason='integration role assignment';reauthPassword=$fixturePassword}|ConvertTo-Json -Compress)
    Assert-Status $validRoleChange 204 'Administrator can assign a lower role'
    $customRoleDelete=Invoke-WebRequest ($base+'account/admin/role-definitions/'+$roleKey+'/delete') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $roleDeleteBody -SkipHttpErrorCheck
    Assert-Status $customRoleDelete 204 'Unassigned custom role can be deleted'
    $customHistory=Invoke-RestMethod ($base+'account/admin/role-definitions/'+$roleKey+'/history') -SkipCertificateCheck -Headers $headers
    if(@($customHistory|Where-Object {$_.action -eq 'deleted'}).Count -ne 1){throw 'Custom role deletion was not retained in history.'}
    $assignedRole=Read-Sql "SELECT role FROM astatradon.accounts WHERE id='$otherFixtureId'"
    if($assignedRole -ne 'Guest'){throw 'Authorized role assignment did not persist.'}
    $roleAuditCount=Read-Sql "SELECT count(*) FROM astatradon.admin_audit au JOIN astatradon.accounts actor ON actor.id=au.actor JOIN astatradon.accounts target ON target.id=au.target WHERE au.action='role_changed' AND au.reason='integration role assignment' AND lower(actor.name)=lower('$username') AND lower(target.name)=lower('$otherUsername')"
    if($roleAuditCount -ne '1'){throw 'Authorized role assignment was not recorded in the administrative audit log.'}
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'; UPDATE astatradon.accounts SET role='Member' WHERE id='$otherFixtureId'"
    Write-Output 'PASS role assignment enforces server-side hierarchy, self-promotion denial, and audited lower-role changes'

    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if($mfaStatus.enabled){throw 'MFA fixture unexpectedly began enabled.'}
    $missingMfaEnrollPassword=Invoke-WebRequest ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body '{}' -SkipHttpErrorCheck
    Assert-Status $missingMfaEnrollPassword 400 'MFA enrollment requires password re-authentication'
    $wrongMfaEnrollPassword=Invoke-WebRequest ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{password='incorrect re-authentication'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongMfaEnrollPassword 401 'MFA enrollment rejects an incorrect re-authentication password'
    $pendingBeforeMfaEnroll=Read-Sql "SELECT count(*) FROM astatradon.account_mfa WHERE account='$fixtureId' AND enabled_at IS NULL AND pending_secret IS NOT NULL"
    if($pendingBeforeMfaEnroll -ne '0'){throw 'Rejected MFA enrollment attempts created a pending secret.'}
    $mfaSetup=Invoke-RestMethod ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{password=$fixturePassword}|ConvertTo-Json -Compress)
    if(!$mfaSetup.otpauthUri.StartsWith('otpauth://')){throw 'TOTP enrollment returned no provisioning URI.'}
    $invalidConfirm=Invoke-WebRequest ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='bad'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $invalidConfirm 400 'MFA enrollment rejects malformed proof'
    if($mfaSetup.secret -notmatch '^[A-Z2-7]+$'){throw "TOTP enrollment secret format invalid (length=$($mfaSetup.secret.Length))."}
    $totpSecret=ConvertFrom-Base32 $mfaSetup.secret;$totpCode=Get-Totp $totpSecret
    $mfaConfirm=Invoke-RestMethod ($base+'account/mfa/confirm') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code=$totpCode}|ConvertTo-Json -Compress)
    $mfaStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if(!$mfaStatus.enabled -or $mfaStatus.recoveryCodesRemaining -ne 10 -or @($mfaConfirm.recoveryCodes).Count -ne 10 -or @($mfaConfirm.recoveryCodes|Where-Object {$_ -notmatch '^[A-F0-9]{32}$'}).Count){throw 'MFA confirmation or one-time recovery code response was invalid.'}
    Write-Output 'PASS encrypted TOTP enrollment, proof confirmation, and one-time recovery code issuance'
    $totpEncryptionKey=$env:Security__TotpEncryptionKey
    Stop-TestApi $api;$api=$null
    Remove-Item Env:Security__TotpEncryptionKey -ErrorAction Stop
    try {
        $api=Start-TestApi
        $missingKeyEnrollment=Invoke-WebRequest ($base+'account/mfa/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{password=$fixturePassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $missingKeyEnrollment 503 'MFA enrollment fails closed without encryption key'
        if(($missingKeyEnrollment.Content|ConvertFrom-Json).message -ne 'Серверная защита MFA не настроена.'){throw 'Missing-key enrollment returned an unexpected response.'}
        $missingKeyStep=[int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)+1
        $missingKeyLogin=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=(Get-Totp $totpSecret $missingKeyStep);deviceName='Missing MFA key probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $missingKeyLogin 503 'MFA login fails closed without encryption key'
        $pendingEnrollmentCount=Read-Sql "SELECT count(*) FROM astatradon.account_mfa WHERE account='$fixtureId' AND enabled_at IS NULL AND pending_secret IS NOT NULL"
        $missingKeySessionCount=Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE account='$fixtureId' AND device_name='Missing MFA key probe'"
        if($pendingEnrollmentCount -ne '0' -or $missingKeySessionCount -ne '0'){throw 'Missing-key probes persisted pending enrollment data or created a login session.'}
        Write-Output 'PASS missing-key probes leave enrollment and session state unchanged'
    }
    finally {
        Stop-TestApi $api;$api=$null
        $env:Security__TotpEncryptionKey=$totpEncryptionKey
        $api=Start-TestApi
    }
    $restoredKeyStep=[int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)+1
    $restoredKeyLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=(Get-Totp $totpSecret $restoredKeyStep);deviceName='Restored MFA key probe'}|ConvertTo-Json -Compress)
    if(!$restoredKeyLogin.accessToken){throw 'Restored encryption key did not decrypt the persisted TOTP secret after API restart.'}
    Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$restoredKeyLogin.refreshToken}|ConvertTo-Json -Compress)|Out-Null
    Write-Output 'PASS persisted TOTP secret remains usable after API restart with the original encryption key restored'
    while([int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30) -le $restoredKeyStep){Start-Sleep -Milliseconds 250}
    $loginJson=@{email=$email;password=$fixturePassword}|ConvertTo-Json -Compress
    $mfaChallenge=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $loginJson -SkipHttpErrorCheck
    Assert-Status $mfaChallenge 401 'MFA login challenge after password validation'
    if(($mfaChallenge.Content|ConvertFrom-Json).code -ne 'totp_required'){throw 'MFA login response did not identify the required second factor.'}
    $wrongMfa=Invoke-WebRequest ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode='1234'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongMfa 401 'Invalid second factor rejected'
    $nextStep=[int64][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)+1;if($nextStep -le $restoredKeyStep){$nextStep=$restoredKeyStep+1};$freshCode=Get-Totp $totpSecret $nextStep
    $totpLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$fixturePassword;totpCode=$freshCode;deviceName='Password MFA device';operatingSystem='Test Linux';appVersion='api-fixture'}|ConvertTo-Json -Compress)
    if(!$totpLogin.accessToken){throw 'Valid TOTP did not issue a session.'}
    $verifiedDigest=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($totpLogin.accessToken))).ToLowerInvariant()
    if((Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE access=decode('$verifiedDigest','hex') AND mfa_verified_at IS NOT NULL") -ne '1'){throw 'Successful MFA login did not mark its session.'}
    Invoke-Sql "UPDATE astatradon.sessions SET mfa_verified_at=NULL WHERE account='$fixtureId' AND access=decode('$accessHash','hex')"
    $preMfaAccess=Invoke-RestMethod ($base+'account/black-ops/access') -SkipCertificateCheck -Headers $headers
    if($preMfaAccess.enabled){throw 'A session created before MFA enrollment gained BLACK OPS access.'}
    Invoke-Sql "UPDATE astatradon.account_mfa SET enabled_at=now()+interval '1 minute' WHERE account='$fixtureId'"
    try {
        $staleProof=Invoke-RestMethod ($base+'account/black-ops/access') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$totpLogin.accessToken}
        if($staleProof.enabled){throw 'An older MFA proof survived a new enrollment.'}
    } finally { Invoke-Sql "UPDATE astatradon.account_mfa SET enabled_at=now()-interval '1 minute' WHERE account='$fixtureId'" }
    Write-Output 'PASS MFA login records session proof and enrollment does not upgrade older sessions'
    $passwordHistory=Invoke-RestMethod ($base+'account/security/login-history') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$totpLogin.accessToken}
    if(@($passwordHistory.items|Where-Object {$_.loginType -eq 'password' -and $_.deviceName -eq 'Password MFA device' -and $_.operatingSystem -eq 'Test Linux' -and $_.appVersion -eq 'api-fixture'}).Count -ne 1){throw 'Password/TOTP login history did not retain supplied device metadata.'}
    Write-Output 'PASS password/TOTP login metadata is recorded in security history'
    $verifiedRotation=Invoke-RestMethod ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$totpLogin.refreshToken}|ConvertTo-Json -Compress)
    $verifiedRotationDigest=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($verifiedRotation.accessToken))).ToLowerInvariant()
    if((Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE access=decode('$verifiedRotationDigest','hex') AND mfa_verified_at IS NOT NULL") -ne '1'){throw 'Refresh lost verified MFA proof.'}
    Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$verifiedRotation.refreshToken}|ConvertTo-Json -Compress)|Out-Null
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
    $keyPair=[Security.Cryptography.ECDsa]::Create([Security.Cryptography.ECCurve]::CreateFromFriendlyName('nistP256'))
    $challengeText=$trustChallenge.challenge.Replace('-','+').Replace('_','/');switch($challengeText.Length%4){2{$challengeText+='=='}3{$challengeText+='='}}
    $challengeBytes=[Convert]::FromBase64String($challengeText);$signature=[Convert]::ToBase64String($keyPair.SignData($challengeBytes,[Security.Cryptography.HashAlgorithmName]::SHA256))
    $spki=[Convert]::ToBase64String($keyPair.ExportSubjectPublicKeyInfo())
    $sidPseudonym=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
    $installationId=[guid]::NewGuid().ToString('N')
    $badSignature=Invoke-WebRequest ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$trustChallenge.challengeId;password=$fixturePassword;publicKeySpki=$spki;signature=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64));name='Forged';operatingSystem='Windows test';appVersion='0.5.0';installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $badSignature 401 'Invalid device proof rejected'
    $enrollBody=@{challengeId=$trustChallenge.challengeId;password=$fixturePassword;publicKeySpki=$spki;signature=$signature;name='Integration device';operatingSystem='Windows test';appVersion='0.5.0';strictIp=$false;sidPseudonym=$sidPseudonym;installationId=$installationId}
    $missingEnrollFactor=Invoke-WebRequest ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body ($enrollBody|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $missingEnrollFactor 401 'MFA-protected trusted-device enrollment requires a fresh second factor'
    if(($missingEnrollFactor.Content|ConvertFrom-Json).code -ne 'totp_required'){throw 'Trusted-device enrollment did not identify its missing MFA factor.'}
    $invalidEnrollFactor=Invoke-WebRequest ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (($enrollBody+@{totpCode='00000000'})|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $invalidEnrollFactor 401 'Invalid MFA proof rejects trusted-device enrollment'
    $replayedEnrollFactor=Invoke-WebRequest ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (($enrollBody+@{totpCode=$freshCode})|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $replayedEnrollFactor 401 'Previously consumed TOTP step cannot enroll a trusted device'
    $mfaBeforeTrustEnrollment=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if($mfaBeforeTrustEnrollment.recoveryCodesRemaining -ne 9){throw 'Rejected trusted-device enrollment attempts consumed an MFA recovery code.'}
    $enrollBody.totpCode=$mfaConfirm.recoveryCodes[1]
    $enrolled=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body ($enrollBody|ConvertTo-Json -Compress)
    if(!$enrolled.deviceId){throw 'Signed trusted-device enrollment returned no device ID.'}
    $mfaAfterTrustEnrollment=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers $headers
    if($mfaAfterTrustEnrollment.recoveryCodesRemaining -ne 8){throw 'Successful trusted-device enrollment did not consume exactly one recovery code.'}
    Write-Output 'PASS trusted-device enrollment requires password plus fresh MFA; rejected proofs preserve factors and success consumes one recovery code'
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
    $autoTotp=$mfaConfirm.recoveryCodes[7]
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
    $strictKey=[Security.Cryptography.ECDsa]::Create([Security.Cryptography.ECCurve]::CreateFromFriendlyName('nistP256'))
    $strictProof=[Convert]::ToBase64String($strictKey.SignData([Convert]::FromBase64String($strictNonceText),[Security.Cryptography.HashAlgorithmName]::SHA256))
    $strictDevice=Invoke-RestMethod ($base+'account/device-trust/enroll') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId=$strictChallenge.challengeId;password=$fixturePassword;totpCode=$mfaConfirm.recoveryCodes[6];publicKeySpki=[Convert]::ToBase64String($strictKey.ExportSubjectPublicKeyInfo());signature=$strictProof;name='Strict IP test';operatingSystem='Windows test';appVersion='0.5.0';strictIp=$true;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    Invoke-Sql "UPDATE astatradon.trusted_devices SET bound_ip='192.0.2.1' WHERE id='$($strictDevice.deviceId)'"
    $strictIpDenied=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$strictDevice.deviceId;trustToken=$strictDevice.trustToken;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $strictIpDenied 401 'Strict IP mode rejects a changed server-observed address'
    Invoke-Sql "UPDATE astatradon.trusted_devices SET bound_ip=last_ip WHERE id='$($strictDevice.deviceId)'"
    $strictLoginChallenge=Invoke-RestMethod ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$strictDevice.deviceId;trustToken=$strictDevice.trustToken;sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    $strictCanonical=([guid]$strictLoginChallenge.challengeId).ToString('N')+':'+$strictLoginChallenge.challenge
    $strictLoginSignature=[Convert]::ToBase64String($strictKey.SignData([Text.Encoding]::UTF8.GetBytes($strictCanonical),[Security.Cryptography.HashAlgorithmName]::SHA256))
    Invoke-Sql "UPDATE astatradon.trusted_devices SET bound_ip='192.0.2.1' WHERE id='$($strictDevice.deviceId)'"
    $strictIpChangedAfterChallenge=Invoke-WebRequest ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$strictLoginChallenge.challengeId;deviceId=$strictDevice.deviceId;trustToken=$strictDevice.trustToken;signature=$strictLoginSignature;totpCode=$mfaConfirm.recoveryCodes[2];sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $strictIpChangedAfterChallenge 401 'Strict IP mode rechecks the server-observed address when completing device login'
    if(($strictIpChangedAfterChallenge.Content|ConvertFrom-Json).code -ne 'trusted_ip_changed'){throw 'Strict trusted-device login rejected a changed IP for an unexpected reason.'}
    Invoke-Sql "UPDATE astatradon.trusted_devices SET bound_ip=last_ip WHERE id='$($strictDevice.deviceId)'"
    $strictTrustedLogin=Invoke-RestMethod ($base+'auth/device/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{challengeId=$strictLoginChallenge.challengeId;deviceId=$strictDevice.deviceId;trustToken=$strictDevice.trustToken;signature=$strictLoginSignature;totpCode=$mfaConfirm.recoveryCodes[2];sidPseudonym=$sidPseudonym;installationId=$installationId}|ConvertTo-Json -Compress)
    $strictTrustedHeaders=@{Authorization='Bearer '+$strictTrustedLogin.accessToken}
    Assert-Status (Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $strictTrustedHeaders -SkipHttpErrorCheck) 200 'Trusted device session exists before explicit revocation'
    Invoke-WebRequest ($base+'account/device-trust/revoke') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{deviceId=$strictDevice.deviceId;password=$fixturePassword}|ConvertTo-Json -Compress)|Out-Null
    Assert-Status (Invoke-WebRequest ($base+'account/sessions') -SkipCertificateCheck -Headers $strictTrustedHeaders -SkipHttpErrorCheck) 401 'Explicit single-device revocation terminates its active session'
    Write-Output 'PASS explicit trusted-device revocation terminates existing sessions'
    $strictKey.Dispose()
    $keyPair.Dispose()
    $otherSessionList=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $otherHeaders
    if($otherSessionList.Count -ne 1 -or $otherSessionList[0].deviceName -ne 'Other account device'){throw 'Session list crossed account boundaries.'};Write-Output 'PASS session listing isolation between accounts'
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
    $dispatchOwnerInitial=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $headers
    $dispatchOtherInitial=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $otherHeaders
    if(@($dispatchOwnerInitial|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1 -or @($dispatchOtherInitial|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1){throw 'Dispatch fixture did not start unread for both accounts.'}
    $dispatchRead=Invoke-WebRequest ($base+'dispatch/'+$dispatchFixtureId+'/read') -Method Post -SkipCertificateCheck -Headers $headers
    Assert-Status $dispatchRead 204 'Dispatch read state is account-scoped'
    $dispatchOwnerAfter=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $headers
    $dispatchOtherAfter=Invoke-RestMethod ($base+'dispatch') -SkipCertificateCheck -Headers $otherHeaders
    if(@($dispatchOwnerAfter|Where-Object {$_.id -eq [long]$dispatchFixtureId -and $_.read}).Count -ne 1 -or @($dispatchOtherAfter|Where-Object {$_.id -eq [long]$dispatchFixtureId -and !$_.read}).Count -ne 1){throw 'Reading Dispatch as one account changed the other account read-state.'}
    Write-Output 'PASS Dispatch read-state isolation between accounts'
    $crossRevoke=Invoke-WebRequest ($base+'account/revoke-session') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{family=$otherFamily}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $crossRevoke 401 'Cross-account session revoke denied'
    $ownerSessionsAfterCrossRevoke=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    $otherSessionsAfterCrossRevoke=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $otherHeaders
    if(@($ownerSessionsAfterCrossRevoke|Where-Object {[guid]$_.family -eq [guid]$ownFamily}).Count -ne 1 -or @($ownerSessionsAfterCrossRevoke|Where-Object {[guid]$_.family -eq [guid]$extraFamily}).Count -ne 1){throw 'Denied cross-account revoke changed the acting account session families.'}
    if(@($otherSessionsAfterCrossRevoke|Where-Object {[guid]$_.family -eq [guid]$otherFamily}).Count -ne 1){throw 'Denied cross-account revoke changed the target account session family.'}
    Write-Output 'PASS cross-account session revoke preserves both accounts sessions'
    $revokeExtra=Invoke-WebRequest ($base+'account/revoke-session') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{family=$extraFamily}|ConvertTo-Json)
    Assert-Status $revokeExtra 204 'Revoke selected session'
    $remainingSessions=Invoke-RestMethod ($base+'account/sessions') -SkipCertificateCheck -Headers $headers
    if($remainingSessions.Count -ne 1){throw 'Revoked session remained in the account session list.'};Write-Output 'PASS selected session disappears after revocation'

    $safeHealth=Invoke-RestMethod ($base+'api/health') -SkipCertificateCheck
    if($safeHealth.status -ne 'ready' -or $safeHealth.PSObject.Properties.Name -contains 'buildHash'){throw 'Public health check did not report readiness safely.'};Write-Output 'PASS public API health and information minimization'
    $securityHeaders=Invoke-WebRequest ($base+'api/health') -SkipCertificateCheck
    if($securityHeaders.Headers['X-Content-Type-Options'] -ne 'nosniff' -or $securityHeaders.Headers['X-Frame-Options'] -ne 'DENY' -or $securityHeaders.Headers['Referrer-Policy'] -ne 'no-referrer' -or $securityHeaders.Headers['Permissions-Policy'] -notmatch 'camera=\(\)'){throw 'Global browser security headers are missing or incomplete.'};Write-Output 'PASS global anti-sniffing, framing, referrer, and permissions headers'
    $staticProbe=Invoke-WebRequest ($base+'workspace/') -SkipCertificateCheck
    $csp=[string]$staticProbe.Headers['Content-Security-Policy']
    foreach($directive in @("default-src 'self'","script-src 'self'","object-src 'none'","frame-ancestors 'none'","worker-src 'self' blob:")){if(!$csp.Contains($directive)){throw "Static page Content-Security-Policy is missing $directive"}}
    if($csp.Contains('unsafe-eval')){throw 'Static page Content-Security-Policy must not enable unsafe-eval.'}
    Write-Output 'PASS Content Security Policy on served HTML restricts scripts, frames, objects, and workers'
    $incidents=Invoke-RestMethod ($base+'status/incidents') -SkipCertificateCheck
    if(@($incidents).Count -ne 0){throw 'Fixture database unexpectedly contains status incidents.'};Write-Output 'PASS status history is backend-backed'
    $componentHealth=Invoke-RestMethod ($base+'status/health') -SkipCertificateCheck
    if(@($componentHealth.components).Count -lt 5 -or @($componentHealth.components|Where-Object {![regex]::IsMatch([string]$_.message,'[А-Яа-яЁё]') -or $_.message -match '(?i)release manifest|smtp|health endpoint'}).Count -gt 0){throw 'Public component health messages are missing Russian display copy.'}
    Write-Output 'PASS component health API returns Russian descriptions while preserving machine status keys'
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

    Invoke-Sql "UPDATE astatradon.chat_channels SET is_closed=true WHERE slug='general'; INSERT INTO astatradon.chat_channel_members(channel,account,granted_by) VALUES('general','$fixtureId','$fixtureId') ON CONFLICT(channel,account) DO NOTHING"
    try{
        $closedMemberChannels=Invoke-RestMethod ($base+'community/channels') -SkipCertificateCheck -Headers $headers
        if(!(@($closedMemberChannels)|Where-Object {$_.slug -eq 'general' -and $_.isClosed})){throw 'An invited account could not discover its closed channel.'}
        $closedOutsiderChannels=Invoke-RestMethod ($base+'community/channels') -SkipCertificateCheck -Headers $otherHeaders
        if(@($closedOutsiderChannels|Where-Object {$_.slug -eq 'general'}).Count -ne 0){throw 'A non-member discovered a closed channel.'}
        $closedMemberHistory=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
        if(!(@($closedMemberHistory)|Where-Object {$_.id -eq $created.id -and $_.body -eq $messageText})){throw 'A closed-channel member could not read channel history.'}
        Assert-Status (Invoke-WebRequest ($base+'community/channels/general/messages') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck) 403 'Closed-channel history denied to non-member'
        Assert-Status (Invoke-WebRequest ($base+'community/channels/general/events') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck) 403 'Closed-channel event stream denied to non-member'
        $closedSend=Invoke-WebRequest ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Closed channel outsider probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
        Assert-Status $closedSend 403 'Closed-channel send denied to non-member'
        $closedSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($messageText)+'&channel=general') -SkipCertificateCheck -Headers $otherHeaders
        if(@($closedSearch|Where-Object {$_.id -eq $created.id}).Count -ne 0){throw 'A closed-channel outsider found a message through search.'}
        $closedMemberSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($messageText)+'&channel=general') -SkipCertificateCheck -Headers $headers
        if(!(@($closedMemberSearch)|Where-Object {$_.id -eq $created.id})){throw 'A closed-channel member could not search channel messages.'}
        Invoke-Sql "DELETE FROM astatradon.chat_channel_members WHERE channel='general' AND account='$fixtureId'"
        $revokedChannels=Invoke-RestMethod ($base+'community/channels') -SkipCertificateCheck -Headers $headers
        if(@($revokedChannels|Where-Object {$_.slug -eq 'general'}).Count -ne 0){throw 'A revoked member could still discover the closed channel.'}
        Assert-Status (Invoke-WebRequest ($base+'community/channels/general/messages') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 403 'Removed closed-channel member loses history access immediately'
        Assert-Status (Invoke-WebRequest ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Revoked channel send probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck) 403 'Removed closed-channel member cannot send'
        Assert-Status (Invoke-WebRequest ($base+'community/messages/'+$created.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Revoked channel edit probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck) 403 'Removed closed-channel member cannot edit'
        Assert-Status (Invoke-WebRequest ($base+'community/messages/'+$created.id) -Method Delete -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 403 'Removed closed-channel member cannot delete'
        Assert-Status (Invoke-WebRequest ($base+'community/messages/'+$created.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck) 403 'Removed closed-channel member cannot react'
        Assert-Status (Invoke-WebRequest ($base+'community/messages/'+$created.id+'/reports') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{reason='revoked membership probe'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck) 404 'Removed closed-channel member cannot report hidden message'
        Write-Output 'PASS Nexus closed-channel discovery, history, events, sends, search, edits, deletes, reactions, reports, membership removal, and immediate revocation'
    } finally {
        Invoke-Sql "DELETE FROM astatradon.chat_channel_members WHERE channel='general' AND account='$fixtureId'; UPDATE astatradon.chat_channels SET is_closed=false WHERE slug='general'"
    }

    $invalidReaction=Invoke-WebRequest ($base+'community/messages/'+$created.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='💣'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $invalidReaction 400 'Nexus reaction allowlist'
    $ownReaction=Invoke-RestMethod ($base+'community/messages/'+$created.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json)
    if(!(@($ownReaction)|Where-Object {$_.emoji -eq '👍' -and $_.count -eq 1 -and $_.reacted})){throw 'Nexus reaction add did not return the viewer-specific count.'}
    $otherReaction=Invoke-RestMethod ($base+'community/messages/'+$created.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json)
    if(!(@($otherReaction)|Where-Object {$_.emoji -eq '👍' -and $_.count -eq 2 -and $_.reacted})){throw 'Nexus reaction count did not aggregate across authorized users.'}
    $reactionHistory=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
    $reactedMessage=@($reactionHistory)|Where-Object {$_.id -eq $created.id}
    if(!$reactedMessage -or !(@($reactedMessage.reactions)|Where-Object {$_.emoji -eq '👍' -and $_.count -eq 2 -and $_.reacted})){throw 'Nexus message history omitted reaction aggregates or viewer state.'}
    $reactionSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($messageText)+'&channel=general') -SkipCertificateCheck -Headers $headers
    $searchReactedMessage=@($reactionSearch)|Where-Object {$_.id -eq $created.id}
    if(!$searchReactedMessage -or !(@($searchReactedMessage.reactions)|Where-Object {$_.emoji -eq '👍' -and $_.count -eq 2 -and $_.reacted})){throw 'Nexus message search omitted reaction aggregates or viewer state.'}
    $toggledReaction=Invoke-RestMethod ($base+'community/messages/'+$created.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json)
    if(!(@($toggledReaction)|Where-Object {$_.emoji -eq '👍' -and $_.count -eq 1 -and !$_.reacted})){throw 'Nexus reaction toggle did not remove only the caller reaction.'}
    Write-Output 'PASS Nexus reaction allowlist, shared counts, viewer state, and toggle'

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
    if(!(@($search)|Where-Object {$_.id -eq $created.id -and $_.channel -eq 'general'})){throw 'Nexus search did not find the edited message and channel.'}
    $globalSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($editedText)) -SkipCertificateCheck -Headers $headers
    if(!(@($globalSearch)|Where-Object {$_.id -eq $created.id -and $_.channel -eq 'general'})){throw 'Nexus all-channel search did not return the message channel.'}
    Write-Output 'PASS Nexus authorized-channel and all-channel search with source channel'

    $otherAstatId=[long](Read-Sql "SELECT public_id FROM astatradon.accounts WHERE id='$otherFixtureId'")
    $selfAstatId=[long](Read-Sql "SELECT public_id FROM astatradon.accounts WHERE id='$fixtureId'")
    $unauthenticatedDialogs=Invoke-WebRequest ($base+'community/dialogs') -SkipCertificateCheck -SkipHttpErrorCheck
    Assert-Status $unauthenticatedDialogs 401 'Nexus direct dialogs require authentication'
    $selfDialog=Invoke-WebRequest ($base+'community/dialogs') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{recipientAstatId=$selfAstatId}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $selfDialog 400 'Nexus direct dialog cannot target self'
    $dialog=Invoke-RestMethod ($base+'community/dialogs') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{recipientAstatId=$otherAstatId}|ConvertTo-Json -Compress)
    $duplicateDialog=Invoke-RestMethod ($base+'community/dialogs') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{recipientAstatId=$otherAstatId}|ConvertTo-Json -Compress)
    if(!$dialog.id -or $dialog.id -ne $duplicateDialog.id){throw 'Nexus direct dialog creation was not idempotent.'}
    $outsiderDialogHistory=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $outsiderDialogHistory 404 'Nexus direct history denies non-participant access'
    $directBody='Nexus private message fixture '+$suffix
    $directMessage=Invoke-RestMethod ($base+"community/dialogs/$($dialog.id)/messages") -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body=$directBody}|ConvertTo-Json -Compress)
    $recipientDialogs=Invoke-RestMethod ($base+'community/dialogs') -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($recipientDialogs)|Where-Object {$_.id -eq $dialog.id -and $_.astatId -eq $selfAstatId})){throw 'Nexus recipient dialog list omitted its private conversation.'}
    $recipientHistoryResponse=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -SkipCertificateCheck -Headers $otherHeaders
    if($recipientHistoryResponse.Headers['Cache-Control'] -notmatch 'no-store'){throw 'Nexus direct history response was cacheable.'}
    $recipientHistory=@($recipientHistoryResponse.Content|ConvertFrom-Json)
    if(!(@($recipientHistory)|Where-Object {$_.id -eq $directMessage.id -and $_.body -ceq $directBody -and !$_.own})){throw 'Nexus recipient could not read the private message.'}
    $replyBody='Nexus private reply fixture '+$suffix
    $directReply=Invoke-RestMethod ($base+"community/dialogs/$($dialog.id)/messages") -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body=$replyBody}|ConvertTo-Json -Compress)
    $ownerHistory=Invoke-RestMethod ($base+"community/dialogs/$($dialog.id)/messages") -SkipCertificateCheck -Headers $headers
    if(!(@($ownerHistory)|Where-Object {$_.id -eq $directReply.id -and $_.body -ceq $replyBody -and !$_.own})){throw 'Nexus dialog owner could not read the recipient reply.'}
    $foreignDialog=Invoke-WebRequest ($base+'community/dialogs/9223372036854775807/messages') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $foreignDialog 404 'Nexus direct history hides unknown dialogs'
    $longDirectMessage=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body=('x'*4001)}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $longDirectMessage 400 'Nexus direct message body bound'
    Write-Output 'PASS Nexus private dialog creation, authenticated delivery, participant visibility, IDOR denial, and input bounds'
    $otherMessageText='Nexus block visibility fixture '+$suffix
    $otherMessage=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body=$otherMessageText}|ConvertTo-Json -Compress)
    if(!$otherMessage.id){throw 'Other-account Nexus block fixture returned no message id.'}
    $blockSelf=Invoke-WebRequest ($base+"community/blocks/$selfAstatId") -Method Post -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $blockSelf 400 'Nexus user cannot block self'
    $block=Invoke-WebRequest ($base+"community/blocks/$otherAstatId") -Method Post -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $block 204 'Nexus account block'
    $duplicateBlock=Invoke-WebRequest ($base+"community/blocks/$otherAstatId") -Method Post -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $duplicateBlock 204 'Nexus duplicate block is idempotent'
    $blockList=Invoke-RestMethod ($base+'community/blocks') -SkipCertificateCheck -Headers $headers
    if(!(@($blockList)|Where-Object {$_.astatId -eq $otherAstatId -and $_.username -eq $otherUsername})){throw 'Nexus blocked-user list omitted the selected account.'}
    $blockState=Invoke-RestMethod ($base+"community/blocks/$otherAstatId") -SkipCertificateCheck -Headers $headers
    if(!$blockState.blocked){throw 'Nexus block status did not reflect the saved block.'}
    $blockedDialogHistory=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $blockedDialogHistory 404 'Nexus blocked user cannot read direct history'
    $reciprocalBlockedDialogHistory=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $reciprocalBlockedDialogHistory 404 'Nexus account blocked by participant cannot read direct history'
    $blockedDialogSend=Invoke-WebRequest ($base+"community/dialogs/$($dialog.id)/messages") -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='blocked fixture'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $blockedDialogSend 404 'Nexus blocked user cannot send direct message'
    $blockedDialogList=Invoke-RestMethod ($base+'community/dialogs') -SkipCertificateCheck -Headers $otherHeaders
    if(@($blockedDialogList|Where-Object {$_.id -eq $dialog.id}).Count){throw 'A block did not hide the direct dialog from its other participant.'}
    $eventHandler=[Net.Http.HttpClientHandler]::new();$eventHandler.ServerCertificateCustomValidationCallback=[Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $eventClient=[Net.Http.HttpClient]::new($eventHandler);$eventClient.Timeout=[Threading.Timeout]::InfiniteTimeSpan
    $eventRequest=[Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::Get,($base+'community/channels/general/events'))
    $eventRequest.Headers.Authorization=[Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer',$access)
    $eventResponse=$eventClient.SendAsync($eventRequest,[Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
    if([int]$eventResponse.StatusCode -ne 200){throw "Nexus event stream returned HTTP $([int]$eventResponse.StatusCode)."}
    $eventReader=[IO.StreamReader]::new($eventResponse.Content.ReadAsStream())
    if($eventReader.ReadLine() -ne 'retry: 5000' -or $eventReader.ReadLine() -ne ''){throw 'Nexus event stream did not send its initial retry marker.'}
    $blockedLiveText='Nexus blocked live-event fixture '+$suffix
    $blockedLiveMessage=Invoke-RestMethod ($base+'community/channels/general/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body=$blockedLiveText}|ConvertTo-Json -Compress)
    if(!$blockedLiveMessage.id){throw 'Blocked live-event fixture returned no message id.'}
    $blockedEventLine=$eventReader.ReadLineAsync()
    if($blockedEventLine.Wait(2000)){throw "Blocked Nexus event stream leaked activity: $($blockedEventLine.Result)"}
    $eventReader.Dispose();$eventResponse.Dispose();$eventRequest.Dispose();$eventClient.Dispose();$eventHandler.Dispose()
    Write-Output 'PASS Nexus live event stream withholds message IDs from a blocked account'
    $blockedHistory=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
    if(@($blockedHistory|Where-Object {$_.id -eq $otherMessage.id}).Count){throw 'Blocked account messages remained visible to the blocker.'}
    $blockedSearch=Invoke-RestMethod ($base+'community/search?q='+[uri]::EscapeDataString($otherMessageText)) -SkipCertificateCheck -Headers $headers
    if(@($blockedSearch|Where-Object {$_.id -eq $otherMessage.id}).Count){throw 'Blocked account messages remained visible in Nexus search.'}
    $reciprocalHistory=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $otherHeaders
    if(@($reciprocalHistory|Where-Object {$_.id -eq $created.id}).Count){throw 'A block did not hide the blocker messages from the blocked account.'}
    $unblock=Invoke-WebRequest ($base+"community/blocks/$otherAstatId") -Method Delete -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $unblock 204 'Nexus account unblock'
    $unblockedHistory=Invoke-RestMethod ($base+'community/channels/general/messages?roleFilter=all') -SkipCertificateCheck -Headers $headers
    if(!(@($unblockedHistory|Where-Object {$_.id -eq $otherMessage.id}).Count)){throw 'Unblocking did not restore the other account messages.'}
    $unblockedState=Invoke-RestMethod ($base+"community/blocks/$otherAstatId") -SkipCertificateCheck -Headers $headers
    if($unblockedState.blocked){throw 'Nexus unblock did not clear the block status.'}
    Write-Output 'PASS Nexus account block/unblock, self/duplicate handling, reciprocal message visibility, and search filtering'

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
    $roadmapWrite=Invoke-WebRequest ($base+'account/admin/roadmap') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{title='Fixture';description='Test';category='Platform';status='Planned';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $roadmapWrite 403 'Roadmap editing Owner-only'
    $academyAdmin=Invoke-WebRequest ($base+'account/admin/academy/progression/'+$fixtureId) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $academyAdmin 403 'Academy admin progression Owner-only'

    $forumTopic=Invoke-RestMethod ($base+'forum/topics') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='OSINT Research';title='Forum integration '+$suffix;body='Fixture topic body'}|ConvertTo-Json)
    if(!$forumTopic.id){throw 'Forum topic create returned no id.'};Write-Output 'PASS forum topic creation'
    $forumTopicEdit=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='OSINT Research';title='Forum integration '+$suffix+' edited';body='Fixture topic edited body';tags=@('fixture','edit')}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumTopicEdit 204 'Forum topic owner can edit own topic'
    $forumTopicEditDenied=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id) -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{category='OSINT Research';title='Unauthorized edit '+$suffix;body='Should not persist'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumTopicEditDenied 404 'Other account cannot edit topic'
    $forumListResponse=Invoke-WebRequest ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $headers
    if([string]$forumListResponse.Headers['Cache-Control'] -notmatch 'no-store'){throw 'Personalized forum topic list response was cacheable.'}
    $forumList=$forumListResponse.Content|ConvertFrom-Json
    if(!(@($forumList)|Where-Object {$_.id -eq $forumTopic.id -and $_.own})){throw 'Forum topic missing from own filtered list.'};Write-Output 'PASS forum topic search and list'
    $forumOther=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString($suffix)) -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($forumOther)|Where-Object {$_.id -eq $forumTopic.id -and $_.author -eq $username})){throw 'Shared forum topic was not visible to other members.'};Write-Output 'PASS shared forum topic visibility'
    $firstView=Invoke-RestMethod ($base+'forum/topics/'+$forumTopic.id+'/views') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body '{}'
    $repeatView=Invoke-RestMethod ($base+'forum/topics/'+$forumTopic.id+'/views') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body '{}'
    if($firstView.views -ne 1 -or $repeatView.views -ne 1){throw 'Forum topic view count must be unique per account.'}
    $secondView=Invoke-RestMethod ($base+'forum/topics/'+$forumTopic.id+'/views') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{}'
    if($secondView.views -ne 2){throw 'Forum topic view count did not include a second account.'};Write-Output 'PASS forum topic views count distinct accounts only'
    $bookmark=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/bookmark') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{bookmarked=$true}|ConvertTo-Json)
    Assert-Status $bookmark 204 'Forum topic bookmark'
    $savedTopics=Invoke-RestMethod ($base+'forum/topics?bookmarked=true') -SkipCertificateCheck -Headers $headers
    if(!(@($savedTopics)|Where-Object {$_.id -eq $forumTopic.id -and $_.bookmarked -and $_.views -eq 2})){throw 'Forum bookmark filter or view total was not returned.'}
    $otherSavedTopics=Invoke-RestMethod ($base+'forum/topics?bookmarked=true') -SkipCertificateCheck -Headers $otherHeaders
    if(@($otherSavedTopics|Where-Object {$_.id -eq $forumTopic.id}).Count -ne 0){throw 'Forum bookmarks must be private to the account that saved them.'};Write-Output 'PASS private forum bookmarks and saved-topic filter'
    $reaction=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json)
    Assert-Status $reaction 204 'Forum topic reaction'
    $invalidReaction=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{emoji='💣'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $invalidReaction 400 'Forum topic rejects unsupported reactions'
    $otherReaction=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/reactions') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{emoji='👍'}|ConvertTo-Json)
    Assert-Status $otherReaction 204 'Second account forum topic reaction'
    $reactionState=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString('Forum integration '+$suffix)) -SkipCertificateCheck -Headers $headers
    $thumbsUp=@($reactionState|Where-Object {$_.id -eq $forumTopic.id})[0].reactions|Where-Object {$_.emoji -eq '👍'}
    if(!$thumbsUp -or $thumbsUp.count -ne 2 -or !$thumbsUp.reacted){throw 'Forum reaction count or requesting-account state was incorrect.'};Write-Output 'PASS forum reactions count and account state'
    $forumReply=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Member response fixture'}|ConvertTo-Json)
    Assert-Status $forumReply 201 'Forum reply create'
    $forumReplyId=($forumReply.Content|ConvertFrom-Json).id
    $forumReplyEditDenied=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts/'+$forumReplyId) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Unauthorized reply edit'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumReplyEditDenied 404 'Other account cannot edit forum reply'
    $forumReplyEdit=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts/'+$forumReplyId) -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Member response edited'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $forumReplyEdit 204 'Forum reply owner can edit own reply'
    $forumPostsResponse=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts') -SkipCertificateCheck -Headers $headers
    if([string]$forumPostsResponse.Headers['Cache-Control'] -notmatch 'no-store'){throw 'Personalized forum post list response was cacheable.'}
    $forumPosts=$forumPostsResponse.Content|ConvertFrom-Json
    if(!(@($forumPosts)|Where-Object {$_.id -eq $forumReplyId -and $_.body -eq 'Member response edited' -and $_.editedAt})){throw 'Edited forum reply body or edit timestamp was not returned.'};Write-Output 'PASS forum reply edit persists an edit timestamp'
    $secondForumTopic=Invoke-RestMethod ($base+'forum/topics') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='OSINT Research';title='Forum parent isolation '+$suffix;body='Second fixture topic'}|ConvertTo-Json)
    $secondForumReply=Invoke-RestMethod ($base+'forum/topics/'+$secondForumTopic.id+'/posts') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Reply belongs to second topic'}|ConvertTo-Json)
    $crossParentEdit=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/posts/'+$secondForumReply.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Cross-parent edit must not persist'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $crossParentEdit 404 'Forum post cannot be edited through a different parent topic URL'
    $secondForumPosts=Invoke-RestMethod ($base+'forum/topics/'+$secondForumTopic.id+'/posts') -SkipCertificateCheck -Headers $headers
    if(!(@($secondForumPosts)|Where-Object {$_.id -eq $secondForumReply.id -and $_.body -eq 'Reply belongs to second topic' -and !$_.editedAt})){throw 'Cross-parent forum post edit changed the original reply.'}
    Write-Output 'PASS cross-parent forum post edit is denied without changing the owner content'
    $otherVote=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/vote') -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{helpful=$true}|ConvertTo-Json)
    Assert-Status $otherVote 204 'Second account records its forum vote'
    $foreignVoteRemoval=Invoke-WebRequest ($base+'forum/topics/'+$forumTopic.id+'/vote') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{helpful=$null}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $foreignVoteRemoval 204 'Account cannot remove another account forum vote'
    $otherVoteState=Invoke-RestMethod ($base+'forum/topics?q='+[uri]::EscapeDataString('Forum integration '+$suffix)) -SkipCertificateCheck -Headers $otherHeaders
    if(!(@($otherVoteState)|Where-Object {$_.id -eq $forumTopic.id -and $_.helpful -eq 1 -and $_.myVote -eq $true})){throw 'A cross-account vote removal changed the original voter state.'}
    Write-Output 'PASS cross-account forum vote removal preserves the original voter state'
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

    $invalidPriority=Invoke-WebRequest ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='Technical';subject='Invalid priority fixture '+$suffix;body='Invalid priority';priority='Critical'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $invalidPriority 400 'Support ticket creation rejects unknown priorities'
    $ticket=Invoke-RestMethod ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='Technical';subject='Integration support fixture '+$suffix;body='Initial support message';priority='High'}|ConvertTo-Json)
    if(!$ticket.id){throw 'Support ticket create returned no id.'};Write-Output 'PASS support ticket create with requested priority'
    $ticketList=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($ticketList)|Where-Object {$_.id -eq $ticket.id -and $_.subject -like '*'+$suffix -and $_.priority -eq 'High'})){throw 'User ticket list did not contain the ticket with its requested priority.'};Write-Output 'PASS owner-only support ticket list and saved priority'
    $otherTickets=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $otherHeaders
    if(@($otherTickets).Count -ne 0){throw 'A different member can see another account ticket.'};Write-Output 'PASS support ticket isolation between accounts'
    $otherTicket=Invoke-RestMethod ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{category='Technical';subject='Other support fixture '+$suffix;body='Other account support message'}|ConvertTo-Json)
    $otherTicketList=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $otherHeaders
    if(!$otherTicket.id -or !(@($otherTicketList)|Where-Object {$_.id -eq $otherTicket.id -and $_.priority -eq 'Normal'})){throw 'Second account support ticket did not default an omitted priority to Normal.'};Write-Output 'PASS support ticket default priority'
    Invoke-Sql "UPDATE astatradon.accounts SET role='SupportAgent' WHERE id='$fixtureId'"
    $supportAgentProfile=Invoke-RestMethod ($base+'account/profile') -SkipCertificateCheck -Headers $headers
    if(!$supportAgentProfile.capabilities.canManageSupport -or $supportAgentProfile.capabilities.canManageUsers -or $supportAgentProfile.capabilities.canManageAccounts -or $supportAgentProfile.capabilities.canModerateCommunity){throw 'SupportAgent profile capabilities must expose support without user/account management or community moderation.'}
    $supportAgentUserDetail=Invoke-WebRequest ($base+"account/admin/users/$otherFixtureId/detail") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $supportAgentUserDetail 403 'Support Agent cannot read confidential administrative user details without ManageUsers'
    $supportAgentUserNotes=Invoke-WebRequest ($base+"account/admin/users/$otherFixtureId/notes") -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $supportAgentUserNotes 403 'Support Agent cannot read private administrative user notes without ManageAccounts'
    $notesBeforeSupportWrite=Read-Sql "SELECT count(*) FROM astatradon.admin_user_notes WHERE account='$otherFixtureId'"
    $supportAgentNoteWrite=Invoke-WebRequest ($base+"account/admin/users/$otherFixtureId/notes") -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{note='Unauthorized support-only account note'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $supportAgentNoteWrite 403 'Support Agent cannot create private administrative user notes without ManageAccounts'
    $notesAfterSupportWrite=Read-Sql "SELECT count(*) FROM astatradon.admin_user_notes WHERE account='$otherFixtureId'"
    if($notesAfterSupportWrite -ne $notesBeforeSupportWrite){throw 'Denied Support Agent note creation changed private administrative notes.'}
    Write-Output 'PASS support-only role cannot read confidential user details or read/write private administrative notes'
    $supportAgentTickets=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($supportAgentTickets)|Where-Object {$_.id -eq $otherTicket.id})){throw 'Support Agent permission did not expose staff ticket data.'}
    Write-Output 'PASS Support Agent role receives support staff access without community moderation permissions'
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
    $privateTicket=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $privateTicket 404 'Other-account support thread isolation'
    $ticketMessages=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $headers
    if(@($ticketMessages).Count -ne 1){throw 'Ticket history did not include initial message.'};Write-Output 'PASS support message history'
    $ticketReply=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Follow-up support fixture'}|ConvertTo-Json)
    Assert-Status $ticketReply 201 'Support ticket reply'
    $privateReply=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{body='Unauthorized cross-account reply'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $privateReply 404 'Other-account support reply denied'
    $attachmentText='AstatRadon safe support attachment '+$suffix+"`n"
    $attachmentBytes=[Text.Encoding]::UTF8.GetBytes($attachmentText)
    $attachmentBody=@{fileName='diagnostic.txt';contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json
    $attachment=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $attachmentBody
    $attachmentSha=[Security.Cryptography.SHA256]::Create();$expectedAttachmentHash=([BitConverter]::ToString($attachmentSha.ComputeHash($attachmentBytes))).Replace('-','');$attachmentSha.Dispose()
    if($attachment.size -ne $attachmentBytes.Length -or $attachment.sha256 -ne $expectedAttachmentHash){throw 'Support attachment size/hash mismatch.'};Write-Output 'PASS safe text attachment upload and SHA-256'
    $privateUpload=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $attachmentBody -SkipHttpErrorCheck
    Assert-Status $privateUpload 404 'Other-account support attachment upload denied'
    $otherAttachment=Invoke-RestMethod ($base+'support/tickets/'+$otherTicket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body $attachmentBody
    $misboundAttachment=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$otherAttachment.id) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $misboundAttachment 404 'Attachment ID cannot be rebound to a different ticket'
    $ticketAfterDeniedWrites=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $headers
    if(@($ticketAfterDeniedWrites).Count -ne 3 -or @($ticketAfterDeniedWrites|Where-Object {$_.body -eq 'Unauthorized cross-account reply'}).Count -ne 0){throw 'Denied cross-account support writes changed the ticket.'}
    Write-Output 'PASS denied cross-account support writes leave ticket unchanged'
    $unsupported=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName='payload.exe';contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $unsupported 400 'Support executable attachment rejection'
    $pathLikeUpload=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName='..\..\safe-name.txt';contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json)
    if($pathLikeUpload.fileName -cne 'safe-name.txt'){throw "Support attachment filename was not reduced to a safe basename: $($pathLikeUpload.fileName)."};Write-Output 'PASS support attachment path-like filename is reduced to a safe basename'
    $headerInjection=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName="header`r`n.txt";contentBase64=[Convert]::ToBase64String($attachmentBytes)}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $headerInjection 400 'Support attachment CR/LF filename rejected'
    $binaryUpload=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName='binary.txt';contentBase64=[Convert]::ToBase64String([byte[]](0xff,0x00))}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $binaryUpload 400 'Support attachment non-UTF8 content rejected'
    $oversizedAttachmentBytes=[byte[]]::new(131073);[Array]::Fill[byte]($oversizedAttachmentBytes,65)
    $oversizedAttachment=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{fileName='oversized.txt';contentBase64=[Convert]::ToBase64String($oversizedAttachmentBytes)}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $oversizedAttachment 400 'Support attachment decoded-size limit enforced'
    $attachmentPath=Join-Path $tempDirectory ('astat-support-'+$suffix+'.txt')
    $attachmentDownload=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$attachment.id) -SkipCertificateCheck -Headers $headers -OutFile $attachmentPath -PassThru
    Assert-Status $attachmentDownload 200 'Support attachment download'
    if([IO.File]::ReadAllText($attachmentPath)-ne$attachmentText){throw 'Downloaded support attachment content differs.'};Remove-Item -LiteralPath $attachmentPath;Write-Output 'PASS support attachment round-trip'
    $privateAttachment=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$attachment.id) -SkipCertificateCheck -Headers $otherHeaders -SkipHttpErrorCheck
    Assert-Status $privateAttachment 404 'Other-account attachment isolation'
    Invoke-Sql "UPDATE astatradon.support_attachments SET content=decode('00','hex') WHERE id=$($attachment.id)"
    $corruptAttachment=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/attachments/'+$attachment.id) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $corruptAttachment 500 'Corrupted support attachment is rejected before download'
    $ticketStatus=Invoke-WebRequest ($base+'account/admin/support/tickets/'+$ticket.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Resolved';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ticketStatus 403 'Support status staff-only'
    Invoke-Sql "UPDATE astatradon.accounts SET role='SupportAgent' WHERE id='$fixtureId'"
    $resolveForReopen=Invoke-WebRequest ($base+'account/admin/support/tickets/'+$ticket.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Resolved';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $resolveForReopen 204 'Support staff resolves ticket before owner reopen test'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    $foreignReopen=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/reopen') -Method Post -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body '{}' -SkipHttpErrorCheck
    Assert-Status $foreignReopen 404 'Other account cannot reopen a private support ticket'
    $ownerReopen=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/reopen') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body '{}'
    Assert-Status $ownerReopen 204 'Ticket owner can reopen a resolved support ticket'
    $reopenedTicket=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($reopenedTicket)|Where-Object {$_.id -eq $ticket.id -and $_.status -eq 'Open'})){throw 'Reopened ticket did not return to Open status.'}
    $ratingBeforeResolve=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/rating') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{rating=5}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ratingBeforeResolve 409 'Open support ticket cannot be rated'
    Invoke-Sql "UPDATE astatradon.accounts SET role='SupportAgent' WHERE id='$fixtureId'"
    $resolveForRating=Invoke-WebRequest ($base+'account/admin/support/tickets/'+$ticket.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Resolved';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $resolveForRating 204 'Support staff resolves ticket before owner rating test'
    Invoke-Sql "UPDATE astatradon.accounts SET role='Member' WHERE id='$fixtureId'"
    $foreignRating=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/rating') -Method Put -SkipCertificateCheck -Headers $otherHeaders -ContentType 'application/json' -Body (@{rating=4}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $foreignRating 404 'Other account cannot rate a private support ticket'
    $invalidRating=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/rating') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{rating=6}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $invalidRating 400 'Support rating range is enforced'
    $ownerRating=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/rating') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{rating=5}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ownerRating 200 'Ticket owner can rate a resolved support ticket'
    $updatedRating=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/rating') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{rating=3}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $updatedRating 200 'Ticket owner can update a support rating'
    $reopenedTicket=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($reopenedTicket)|Where-Object {$_.id -eq $ticket.id -and $_.status -eq 'Resolved' -and $_.rating -eq 3})){throw 'Resolved ticket rating did not persist in the owner ticket list.'}
    Write-Output 'PASS support ticket owner reopen and satisfaction-rating permission, status, range and persistence'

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
    if($ctfHard.xpAdded -ne 500 -or $ctfHard.difficulty -ne 'Hard' -or $ctfHard.level -ne 7 -or $ctfHard.rank -ne 'Intern'){throw 'CTF Hard award or Rank threshold was invalid.'};Write-Output 'PASS CTF Hard award and nonlinear Rank boundary'
    $ctfBeginner=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-base64-warmup';answer='ASTAT{offline_lab}'}|ConvertTo-Json)
    if($ctfBeginner.xpAdded -ne 50 -or $ctfBeginner.difficulty -ne 'Beginner'){throw 'CTF Beginner award was invalid.'};Write-Output 'PASS CTF Beginner server-verified award'
    $ctfExpertWrong=Invoke-WebRequest ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-timeline';answer='00:03:41'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ctfExpertWrong 400 'CTF Expert incorrect answer rejected'
    $ctfExpert=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-timeline';answer='00:03:42'}|ConvertTo-Json)
    if($ctfExpert.xpAdded -ne 750 -or $ctfExpert.difficulty -ne 'Expert' -or $ctfExpert.level -ne 10 -or $ctfExpert.rank -ne 'Operator'){throw 'CTF Expert award or nonlinear Rank threshold was invalid.'};Write-Output 'PASS CTF Expert answer check, award and nonlinear Rank boundary'
    $ctfExpertRepeat=Invoke-RestMethod ($base+'academy/ctf/submit') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{challengeId='lab-auth-timeline';answer='00:03:42'}|ConvertTo-Json)
    if(!$ctfExpertRepeat.alreadyCompleted -or $ctfExpertRepeat.xpAdded -ne 0){throw 'Repeated CTF Expert award was not idempotent.'};Write-Output 'PASS CTF Expert duplicate denied'
    $finalProgress=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    $earnedCodes=@($finalProgress.achievements.code)
    if($finalProgress.xp -ne 1800 -or $finalProgress.level -ne 10 -or $finalProgress.rank -ne 'Operator' -or $finalProgress.xpToNextLevel -ne 325 -or @($finalProgress.ctfCompletions).Count -ne 5 -or @($finalProgress.achievements).Count -lt 17 -or @($finalProgress.completions).Count -ne 2 -or @($finalProgress.achievementProgress).Count -ne @($achievementCatalog).Count -or $earnedCodes -notcontains 'xp_1000' -or $earnedCodes -notcontains 'academy_2' -or $earnedCodes -notcontains 'ctf_hard_1' -or $earnedCodes -notcontains 'ctf_expert_1' -or $earnedCodes -notcontains 'ctf_beginner_1'){throw 'Progression did not reflect the persisted XP, nonlinear Rank, all CTF tiers, course and milestone achievement state.'};Write-Output 'PASS synced nonlinear Rank, five-tier CTF, course and verified achievement milestones'
    $xpHistory=Invoke-RestMethod ($base+'account/progression/history') -SkipCertificateCheck -Headers $headers
    if(@($xpHistory).Count -ne 7 -or (@($xpHistory)|Measure-Object -Property xp -Sum).Sum -ne 1800){throw 'XP history did not return the account-specific awards.'};Write-Output 'PASS private idempotent XP history'
    $rankBoard=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($rankBoard).PSObject.Properties.Name -ccontains 'userName'){throw 'Rank leaderboard unexpectedly returned an unapproved identity property.'}
    if(@($rankBoard).username -notcontains $username){throw 'Rank leaderboard omitted the public account.'};Write-Output 'PASS privacy-aware Rank leaderboard'
    foreach($direction in @('academy','ctf')){
        $sources=switch($direction){'academy'{@('academy_course')}'ctf'{@('ctf_beginner','ctf_easy','ctf_medium','ctf_hard','ctf_expert')}}
        $expected=(@($xpHistory|Where-Object {$sources -contains $_.source})|Measure-Object -Property xp -Sum).Sum
        foreach($period in @('overall','season')){
            $rows=Invoke-RestMethod ($base+'rank/leaderboard?period='+$period+'&direction='+$direction) -SkipCertificateCheck -Headers $headers
            $entry=@($rows|Where-Object username -eq $username|Select-Object -First 1)
            if(!$entry -or $entry[0].xp -ne $expected){throw "$period $direction leaderboard did not match XP history."}
        }
    };Write-Output 'PASS seasonal and per-direction XP leaderboards'
    $badRankFilter=Invoke-WebRequest ($base+'rank/leaderboard?period=weekly&direction=admin') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
    Assert-Status $badRankFilter 400 'Invalid leaderboard filter rejected'
    foreach($attack in @(
        @{period="overall' OR TRUE --";direction='overall';name='SQL-like leaderboard period'},
        @{period='overall';direction="community' OR TRUE --";name='SQL-like leaderboard direction'}
    )){
        $periodValue=[uri]::EscapeDataString($attack.period);$directionValue=[uri]::EscapeDataString($attack.direction)
        $attackResponse=Invoke-WebRequest ($base+'rank/leaderboard?period='+$periodValue+'&direction='+$directionValue) -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck
        Assert-Status $attackResponse 400 "$($attack.name) rejected"
    }
    $publicProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($publicProfile.xp -ne 1800 -or $publicProfile.level -ne 10 -or $publicProfile.rank -ne 'Operator' -or @($publicProfile.achievements).Count -ne @($finalProgress.achievements).Count -or $publicProfile.PSObject.Properties.Name -contains 'email'){throw 'Public profile did not expose only the configured public progression.'};Write-Output 'PASS public profile nonlinear progression and email privacy'
    $tinyPng='data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAABHNCSVQICAgIfAhkiAAAAAtJREFUCJljYAACAAAFAAFiVTKIAAAAAElFTkSuQmCC'
    $imageProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$tinyPng;bannerData=$tinyPng;visibility=@{avatar=$true;banner=$true}}|ConvertTo-Json -Depth 6
    $savedImages=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $imageProfile
    Assert-Status $savedImages 204 'Valid profile image upload'
    $imagesPublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($imagesPublic.avatarData -ne $tinyPng -or $imagesPublic.bannerData -ne $tinyPng){throw 'Valid avatar or banner was not returned when public visibility was enabled.'};Write-Output 'PASS avatar and banner upload and public rendering data'
    $tinyJpeg='data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAMCAgMCAgMDAwMEAwMEBQgFBQQEBQoHBwYIDAoMDAsKCwsNDhIQDQ4RDgsLEBYQERMUFRUVDA8XGBYUGBIUFRT/2wBDAQMEBAUEBQkFBQkUDQsNFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBT/wAARCAABAAEDASIAAhEBAxEB/8QAFQABAQAAAAAAAAAAAAAAAAAAAAn/xAAUEAEAAAAAAAAAAAAAAAAAAAAA/8QAFAEBAAAAAAAAAAAAAAAAAAAAAP/EABQRAQAAAAAAAAAAAAAAAAAAAAD/2gAMAwEAAhEDEQA/AJVAA//Z'
    $tinyWebp='data:image/webp;base64,UklGRkIAAABXRUJQVlA4WAoAAAAQAAAAAAAAAAAAQUxQSAIAAAAAAFZQOCAaAAAAMAEAnQEqAQABAADAEiWkAANwAP7+7qoAAAA='
    $variantProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$tinyJpeg;bannerData=$tinyWebp;visibility=@{avatar=$true;banner=$true}}|ConvertTo-Json -Depth 6
    $savedVariants=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $variantProfile
    Assert-Status $savedVariants 204 'JPEG and WebP profile image upload'
    $variantsPublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($variantsPublic.avatarData -ne $tinyJpeg -or $variantsPublic.bannerData -ne $tinyWebp){throw 'JPEG or WebP was not decoded and returned in the public profile.'};Write-Output 'PASS PNG, JPEG, and WebP image decoding'
    $malformedImage='data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+/l3sAAAAASUVORK5CYII='
    $malformedProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$malformedImage;bannerData=$null;visibility=@{avatar=$true}}|ConvertTo-Json -Depth 6
    $malformedResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $malformedProfile -SkipHttpErrorCheck
    Assert-Status $malformedResult 400 'Malformed image rejected by decoder'
    $oversizedImage=[byte[]]::new(24);$oversizedImage[0]=137;$oversizedImage[1]=80;$oversizedImage[2]=78;$oversizedImage[3]=71;$oversizedImage[4]=13;$oversizedImage[5]=10;$oversizedImage[6]=26;$oversizedImage[7]=10;$oversizedImage[11]=13;$oversizedImage[12]=73;$oversizedImage[13]=72;$oversizedImage[14]=68;$oversizedImage[15]=82;$oversizedImage[18]=19;$oversizedImage[19]=136;$oversizedImage[23]=1
    $oversizedData='data:image/png;base64,'+[Convert]::ToBase64String($oversizedImage)
    $oversizedProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$oversizedData;bannerData=$null;visibility=@{avatar=$true}}|ConvertTo-Json -Depth 6
    $oversizedResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $oversizedProfile -SkipHttpErrorCheck
    Assert-Status $oversizedResult 400 'Oversized image dimensions rejected'
    $pixelBudgetImage=[byte[]]::new(24);$pixelBudgetImage[0]=137;$pixelBudgetImage[1]=80;$pixelBudgetImage[2]=78;$pixelBudgetImage[3]=71;$pixelBudgetImage[4]=13;$pixelBudgetImage[5]=10;$pixelBudgetImage[6]=26;$pixelBudgetImage[7]=10;$pixelBudgetImage[11]=13;$pixelBudgetImage[12]=73;$pixelBudgetImage[13]=72;$pixelBudgetImage[14]=68;$pixelBudgetImage[15]=82;$pixelBudgetImage[18]=8;$pixelBudgetImage[19]=0;$pixelBudgetImage[22]=4;$pixelBudgetImage[23]=1
    $pixelBudgetData='data:image/png;base64,'+[Convert]::ToBase64String($pixelBudgetImage)
    $pixelBudgetProfile=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$pixelBudgetData;bannerData=$null;visibility=@{avatar=$true}}|ConvertTo-Json -Depth 6
    $pixelBudgetResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $pixelBudgetProfile -SkipHttpErrorCheck
    Assert-Status $pixelBudgetResult 400 'Over-budget pixel count rejected before image decode'
    $hiddenImages=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$tinyPng;bannerData=$tinyPng;visibility=@{avatar=$false;banner=$false}}|ConvertTo-Json -Depth 6
    $savedHiddenImages=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $hiddenImages
    Assert-Status $savedHiddenImages 204 'Profile image privacy save'
    $privateImages=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    $ownerImages=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck -Headers $headers
    if($null -ne $privateImages.avatarData -or $null -ne $privateImages.bannerData -or $ownerImages.avatarData -ne $tinyPng -or $ownerImages.bannerData -ne $tinyPng){throw 'Profile image privacy was not enforced or owner access lost the private images.'};Write-Output 'PASS profile image privacy and owner access'
    $featuredProfile=@{displayName='Public Profile Display';about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{achievements=$true;customLinks=$true;activity=$true;displayName=$true};featuredAchievements=@('investigator','first_trace');customLinks=@('https://example.org/research','https://example.net/tools')}|ConvertTo-Json -Depth 6
    $savedFeatured=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $featuredProfile
    Assert-Status $savedFeatured 204 'Featured achievement profile save'
    $featuredPublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($featuredPublic.displayName -ne 'Public Profile Display'){throw 'Public display name was not returned when visible.'};if(@($featuredPublic.featuredAchievements).Count -ne 2 -or @($featuredPublic.featuredAchievements) -cnotcontains 'investigator' -or @($featuredPublic.featuredAchievements) -cnotcontains 'first_trace'){throw 'Profile did not expose the selected earned achievements.'};if(@($featuredPublic.customLinks).Count -ne 2 -or @($featuredPublic.customLinks) -cnotcontains 'https://example.org/research'){throw 'Public profile did not expose the enabled HTTPS links.'};if($featuredPublic.courseCount -ne 2 -or $featuredPublic.ctfCount -ne 5 -or @($featuredPublic.completedCourses).Count -ne 2 -or @($featuredPublic.ctfCompletions).Count -ne 5){throw 'Public profile did not expose enabled Academy and five-tier CTF progress.'};Write-Output 'PASS selected badges, enabled HTTPS links, and public learning statistics are returned'
    $legacyDisplayProfile=@{displayName='Legacy Public Name';visibility=@{achievements=$true;customLinks=$true;activity=$true}}|ConvertTo-Json -Depth 4
    Assert-Status (Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $legacyDisplayProfile) 204 'Older client profile update without displayName visibility'
    $legacyDisplayPublic=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($legacyDisplayPublic.displayName -ne 'Legacy Public Name' -or $legacyDisplayPublic.visibility.displayName -ne $true){throw 'Older client profile update did not preserve the legacy public display-name default.'};Write-Output 'PASS older profile clients retain public display-name behavior when the preference is omitted'
    $unearnedFeatured=@{featuredAchievements=@('xp_100000')}|ConvertTo-Json -Depth 4
    $unearnedFeaturedResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $unearnedFeatured -SkipHttpErrorCheck
    Assert-Status $unearnedFeaturedResult 400 'Unearned achievement cannot be featured'
    $nullFeatured=@{featuredAchievements=@($null)}|ConvertTo-Json -Depth 4
    $nullFeaturedResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $nullFeatured -SkipHttpErrorCheck
    Assert-Status $nullFeaturedResult 400 'Null achievement code is rejected'
    $featuredAfterRejectedWrite=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if(@($featuredAfterRejectedWrite.featuredAchievements).Count -ne 2 -or @($featuredAfterRejectedWrite.featuredAchievements) -cnotcontains 'investigator' -or @($featuredAfterRejectedWrite.featuredAchievements) -cnotcontains 'first_trace'){throw 'Rejected unearned achievement update changed the existing profile selections.'};Write-Output 'PASS unearned achievement rejected without changing saved profile selections'
    $unsafeLinks=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{customLinks=$true};customLinks=@('javascript:alert(1)')}|ConvertTo-Json -Depth 6
    $unsafeLinksResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $unsafeLinks -SkipHttpErrorCheck
    Assert-Status $unsafeLinksResult 400 'Unsafe profile link rejection'
    $unknownVisibility=@{displayName=$null;about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{customLinks=$true;internalFlag=$true}}|ConvertTo-Json -Depth 6
    $unknownVisibilityResult=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $unknownVisibility -SkipHttpErrorCheck
    Assert-Status $unknownVisibilityResult 400 'Unknown profile visibility key rejection'
    $profileAfterUnknownVisibility=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if(@($profileAfterUnknownVisibility.customLinks).Count -ne 2 -or @($profileAfterUnknownVisibility.featuredAchievements).Count -ne 2){throw 'Rejected visibility setting changed the saved profile.'};Write-Output 'PASS unknown profile visibility key is rejected without changing saved profile data'
    $privateProfile=@{displayName='Private Display Name';about=$null;specialization=$null;skills=@();languages=@();operatingSystems=@();interests=@();githubUrl=$null;experience=$null;avatarData=$null;bannerData=$null;visibility=@{achievements=$false;displayName=$false}}|ConvertTo-Json -Depth 6
    $savedPrivacy=Invoke-WebRequest ($base+'account/profile') -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body $privateProfile
    Assert-Status $savedPrivacy 204 'Profile achievements privacy save'
    $hiddenProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck
    if($null -ne $hiddenProfile.displayName -or $null -ne $hiddenProfile.xp -or $null -ne $hiddenProfile.achievements -or $null -ne $hiddenProfile.customLinks -or $null -ne $hiddenProfile.courseCount -or $null -ne $hiddenProfile.ctfCount){throw 'Private profile fields leaked through the public profile.'};Write-Output 'PASS profile achievement, custom-link, and activity privacy enforcement'
    $otherViewerProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck -Headers $otherHeaders
    if($null -ne $otherViewerProfile.displayName -or $null -ne $otherViewerProfile.xp -or $null -ne $otherViewerProfile.achievements -or $null -ne $otherViewerProfile.customLinks -or $null -ne $otherViewerProfile.courseCount -or $null -ne $otherViewerProfile.ctfCount){throw 'Private profile fields leaked to another authenticated account.'};Write-Output 'PASS profile privacy for another authenticated account'
    $ownerProfile=Invoke-RestMethod ($base+'profiles/'+$username) -SkipCertificateCheck -Headers $headers
    if($ownerProfile.displayName -ne 'Private Display Name' -or @($ownerProfile.achievements).Count -lt 15 -or @($ownerProfile.featuredAchievements).Count -ne 2 -or @($ownerProfile.customLinks).Count -ne 2 -or $ownerProfile.courseCount -ne 2 -or $ownerProfile.ctfCount -ne 5){throw 'Profile owner could not review earned achievements, selected badges, hidden links, or progress.'};Write-Output 'PASS profile owner can edit private fields while public visibility is disabled'
    $privateRank=Invoke-RestMethod ($base+'rank/leaderboard') -SkipCertificateCheck -Headers $headers
    if(@($privateRank).username -contains $username){throw 'Private Rank entry was not removed from the leaderboard.'};Write-Output 'PASS private Rank leaderboard visibility'
    Test-PublicIntelEndpoint 'intel/dns' @{domain='example.com';types='A,AAAA,CNAME,MX,NS,TXT'} {param($payload) @($payload.records).Count -eq 6 -and @($payload.records.type) -ccontains 'TXT' -and @($payload.records.type) -ccontains 'MX'} 'bounded DNS POST and six record types'
    $dnsInvalid=Invoke-WebRequest ($base+'intel/dns') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='example.com';types='A,CAA'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $dnsInvalid 400 'DNS record type allowlist'
    Test-PublicIntelGetEndpoint 'intel/dns?domain=example.com&types=A,AAAA,CNAME' {param($payload) @($payload.records).Count -eq 3} 'legacy DNS GET compatibility'
    Test-PublicIntelEndpoint 'intel/ripe/ip' @{address='8.8.8.8'} {param($payload) $payload.state -eq 'ready' -and $payload.queriedIp} 'RIPE IP POST route'
    Test-PublicIntelEndpoint 'intel/ripe/asn' @{asn='AS15169'} {param($payload) $payload.state -eq 'ready' -and $payload.resource -eq 'AS15169'} 'RIPE ASN POST route'
    Test-PublicIntelEndpoint 'intel/rdap/domain' @{domain='example.com'} {param($payload) $payload.state -eq 'ready' -and $payload.domain -and $payload.PSObject.Properties.Name -cnotcontains 'entities' -and $payload.PSObject.Properties.Name -cnotcontains 'vcardArray'} 'IANA-bootstrap RDAP POST with contact redaction'
    $certInvalid=Invoke-WebRequest ($base+'intel/certificates') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{domain='invalid..domain'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $certInvalid 400 'Certificate lookup validates JSON POST domain'
    if(($certInvalid.Content|ConvertFrom-Json).message -cne 'Укажите корректный публичный домен DNS.'){throw 'Certificate lookup validation error is not localized.'};Write-Output 'PASS Russian certificate lookup validation message'
    $certMalformed=Invoke-WebRequest ($base+'intel/certificates') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body '{' -SkipHttpErrorCheck
    Assert-Status $certMalformed 400 'Certificate lookup rejects malformed JSON'
    if(($certMalformed.Content|ConvertFrom-Json).message -cne 'Тело JSON-запроса некорректно или превышает 4 КиБ.'){throw 'Certificate lookup JSON error is not localized.'};Write-Output 'PASS Russian malformed JSON message with unchanged message field'
    $manualAward=Invoke-WebRequest ($base+'account/admin/achievements/'+$fixtureId) -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{code='bug_hunter';reason='fixture'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $manualAward 403 'Manual achievement Owner-only'
    $rotated=Invoke-RestMethod ($base+'auth/refresh') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$refresh}|ConvertTo-Json)
    $rotatedDigest=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($rotated.accessToken))).ToLowerInvariant()
    if((Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE access=decode('$rotatedDigest','hex') AND mfa_verified_at IS NULL") -ne '1'){throw 'Refresh upgraded an unverified session.'}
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
    $disableMfa=Invoke-WebRequest ($base+'account/mfa/disable') -Method Post -SkipCertificateCheck -Headers @{Authorization='Bearer '+$mfaAdminLogin.accessToken} -ContentType 'application/json' -Body (@{password=$fixturePassword;code=$mfaConfirm.recoveryCodes[5]}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $disableMfa 204 'Disable MFA with password and recovery code'
    $revokedAfterDisable=Invoke-WebRequest ($base+'account/mfa/status') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$mfaAdminLogin.accessToken} -SkipHttpErrorCheck
    Assert-Status $revokedAfterDisable 401 'MFA disable revokes all prior sessions'
    $passwordLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $loginJson
    $disabledStatus=Invoke-RestMethod ($base+'account/mfa/status') -SkipCertificateCheck -Headers @{Authorization='Bearer '+$passwordLogin.accessToken}
    if($disabledStatus.enabled){throw 'MFA remained enabled after disable.'}
    Invoke-WebRequest ($base+'auth/logout') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$passwordLogin.refreshToken}|ConvertTo-Json -Compress)|Out-Null
    Write-Output 'PASS password re-authentication for MFA removal and session revocation'

    $resetToken=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
    $resetCode='482951';$resetDeviceId=[guid]::NewGuid().ToString();$resetTrustToken=[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_')
    $resetHash=[Security.Cryptography.SHA256]::Create()
    $resetTokenHash=([BitConverter]::ToString($resetHash.ComputeHash([Text.Encoding]::UTF8.GetBytes($resetToken)))).Replace('-','')
    $resetCodeHash=([BitConverter]::ToString($resetHash.ComputeHash([Text.Encoding]::UTF8.GetBytes($resetToken+$resetCode)))).Replace('-','')
    $resetTrustHash=([BitConverter]::ToString($resetHash.ComputeHash([Text.Encoding]::UTF8.GetBytes($resetTrustToken)))).Replace('-','')
    $resetHash.Dispose()
    Invoke-Sql "INSERT INTO astatradon.password_resets(account,token_hash,code_hash,expires) VALUES('$fixtureId',decode('$resetTokenHash','hex'),decode('$resetCodeHash','hex'),now()+interval '10 minutes'); INSERT INTO astatradon.trusted_devices(id,account,name,os,app_version,public_key,expires_at,trust_token_hash) VALUES('$resetDeviceId','$fixtureId','Reset invalidation fixture','Windows test','0.5.0',decode('00','hex'),now()+interval '30 days',decode('$resetTrustHash','hex'))"
    $replacementPassword='Reset-Verified-'+$suffix+'!'
    $passwordReset=Invoke-WebRequest ($base+'auth/reset') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{token=$resetToken;code=$resetCode;password=$replacementPassword}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $passwordReset 204 'Password reset completes with a valid one-time token and code'
    if((Read-Sql "SELECT count(*) FROM astatradon.trusted_devices WHERE id='$resetDeviceId' AND revoked_at IS NOT NULL AND trust_token_hash IS NULL") -ne '1'){throw 'Successful password reset left the trusted device active.'}
    if((Read-Sql "SELECT count(*) FROM astatradon.sessions WHERE account='$fixtureId'") -ne '0'){throw 'Successful password reset left an active account session.'}
    Assert-Status (Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers $headers -SkipHttpErrorCheck) 401 'Password reset revokes the previous account session'
    $staleTrustedChallenge=Invoke-WebRequest ($base+'auth/device/challenge') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{deviceId=$resetDeviceId;trustToken=$resetTrustToken}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $staleTrustedChallenge 401 'Password reset invalidates existing trusted-device credentials'
    $resetLogin=Invoke-RestMethod ($base+'auth/login') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body (@{email=$email;password=$replacementPassword}|ConvertTo-Json -Compress)
    if(!$resetLogin.accessToken){throw 'Password reset did not permit a fresh password login.'}
    Write-Output 'PASS successful password reset revokes sessions and trusted devices and allows fresh login'

    $deviceChallengeStatuses=[System.Collections.Generic.List[int]]::new()
    for($attempt=0;$attempt -lt 61;$attempt++){
        $deviceChallengeProbe=Invoke-WebRequest ($base+'account/device-trust/challenges/enroll') -Method Post -SkipCertificateCheck -SkipHttpErrorCheck
        $deviceChallengeStatuses.Add([int]$deviceChallengeProbe.StatusCode)
    }
    if(-not $deviceChallengeStatuses.Contains(429)){throw 'Device Trust enrollment challenge endpoint did not enforce the strict authentication request limit.'}
    Write-Output 'PASS trusted-device enrollment challenge endpoint enforces the strict per-IP authentication limit'

    # Exercise self-service deletion on an isolated fixture only.
    Invoke-Sql "UPDATE astatradon.accounts SET password_hash='$fixturePasswordHash' WHERE id='$outsiderFixtureId'; INSERT INTO astatradon.profiles(account,display_name) VALUES('$outsiderFixtureId','Deletion fixture') ON CONFLICT(account) DO NOTHING"
    $deleteBody=@{password=$fixturePassword;confirmation=$outsiderUsername}|ConvertTo-Json -Compress
    $noAuthDelete=Invoke-WebRequest ($base+'account/delete') -Method Post -SkipCertificateCheck -ContentType 'application/json' -Body $deleteBody -SkipHttpErrorCheck
    Assert-Status $noAuthDelete 401 'Self deletion requires a session'
    $wrongDelete=Invoke-WebRequest ($base+'account/delete') -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{password='incorrect';confirmation=$outsiderUsername}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongDelete 401 'Self deletion requires fresh password'
    $wrongName=Invoke-WebRequest ($base+'account/delete') -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body (@{password=$fixturePassword;confirmation='wrong-name'}|ConvertTo-Json -Compress) -SkipHttpErrorCheck
    Assert-Status $wrongName 400 'Self deletion requires exact confirmation'
    $deleted=Invoke-WebRequest ($base+'account/delete') -Method Post -SkipCertificateCheck -Headers $outsiderHeaders -ContentType 'application/json' -Body $deleteBody -SkipHttpErrorCheck
    Assert-Status $deleted 204 'Self deletion completes'
    $remaining=Read-Sql "SELECT (SELECT count(*) FROM astatradon.profiles WHERE account='$outsiderFixtureId') + (SELECT count(*) FROM astatradon.sessions WHERE account='$outsiderFixtureId') + (SELECT count(*) FROM astatradon.accounts WHERE id='$outsiderFixtureId' AND deleted_at IS NULL)"
    if ("$remaining".Trim() -ne '0') { throw 'Self deletion left active profile or session data.' }
    $oldSession=Invoke-WebRequest ($base+'account/profile') -SkipCertificateCheck -Headers $outsiderHeaders -SkipHttpErrorCheck
    Assert-Status $oldSession 401 'Deleted account session is revoked'
    $authThrottleHandler=[System.Net.Http.HttpClientHandler]::new()
    $authThrottleHandler.ServerCertificateCustomValidationCallback=[System.Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $authThrottleClient=[System.Net.Http.HttpClient]::new($authThrottleHandler)
    $authThrottleClient.Timeout=[TimeSpan]::FromSeconds(30)
    $authThrottleRequests=[System.Collections.Generic.List[System.Net.Http.HttpRequestMessage]]::new()
    $authThrottleTasks=[System.Collections.Generic.List[System.Threading.Tasks.Task[System.Net.Http.HttpResponseMessage]]]::new()
    $authThrottleResponses=@()
    try {
        $invalidLoginBody=@{email='rate-limit-probe@invalid.example';password='deliberately-invalid-password'}|ConvertTo-Json -Compress
        for($attempt=0;$attempt -lt 128;$attempt++){
            $authProbe=[System.Net.Http.HttpRequestMessage]::new([System.Net.Http.HttpMethod]::Post,($base+'auth/login'))
            $authProbe.Content=[System.Net.Http.StringContent]::new($invalidLoginBody,[Text.Encoding]::UTF8,'application/json')
            $authThrottleRequests.Add($authProbe)
            $authThrottleTasks.Add($authThrottleClient.SendAsync($authProbe))
        }
        $authThrottleResponses=[System.Threading.Tasks.Task]::WhenAll($authThrottleTasks.ToArray()).GetAwaiter().GetResult()
        $authThrottleResponse=@($authThrottleResponses|Where-Object StatusCode -eq ([System.Net.HttpStatusCode]::TooManyRequests)|Select-Object -First 1)
        if(!$authThrottleResponse.Count){throw 'Authentication endpoint did not enforce its per-IP request limit.'}
        $retryAfter=@($authThrottleResponse[0].Headers.GetValues('Retry-After'))[0]
        if([string]$retryAfter -ne '60'){throw 'Authentication rate limit did not return Retry-After: 60.'}
    }
    finally {
        foreach($response in $authThrottleResponses){$response.Dispose()}
        foreach($request in $authThrottleRequests){$request.Dispose()}
        $authThrottleClient.Dispose()
    }
    Write-Output 'PASS authentication endpoint per-IP rate limit and Retry-After header'
}
finally {
    if($oversizedHttpResponse){$oversizedHttpResponse.Dispose()};if($oversizedRequest){$oversizedRequest.Dispose()};if($oversizedClient){$oversizedClient.Dispose()}
    Stop-TestApi $api
    if($attachmentPath -and (Test-Path -LiteralPath $attachmentPath)){Remove-Item -LiteralPath $attachmentPath -ErrorAction SilentlyContinue}
    try {if($releaseFixtureIds.Count){$ids=$releaseFixtureIds -join ',';$reasonFilters=($releaseFixtureIds|ForEach-Object {"reason LIKE 'release:$_%'"}) -join ' OR ';Invoke-Sql "DELETE FROM astatradon.admin_audit WHERE action='release.updated' AND ($reasonFilters); DELETE FROM astatradon.releases WHERE id IN ($ids)"};Invoke-Sql "DELETE FROM astatradon.role_audit WHERE actor IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId') OR target IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.professional_status_audit WHERE actor IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId') OR account_id IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId','$legacyAnalystId'); DELETE FROM astatradon.black_ops_access WHERE account IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId') OR granted_by IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.black_ops_access_audit WHERE actor IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId') OR account IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.admin_audit WHERE actor IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId') OR target IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.forum_reports WHERE reporter IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.forum_subscriptions WHERE account IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.forum_topics WHERE author IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.chat_reports WHERE reporter IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.chat_messages WHERE author IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.news WHERE author IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.session_refresh_history WHERE family IN ('$ownFamily','$extraFamily','$otherFamily','$outsiderFamily'); DELETE FROM astatradon.black_ops_material_transfers WHERE source_operation IN (SELECT id FROM astatradon.black_ops_operations WHERE created_by IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId')) OR destination_operation IN (SELECT id FROM astatradon.black_ops_operations WHERE created_by IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId')); DELETE FROM astatradon.black_ops_operations WHERE created_by IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.sessions WHERE account IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId'); DELETE FROM astatradon.accounts WHERE id IN ('$fixtureId','$otherFixtureId','$outsiderFixtureId','$legacyAnalystId');";if($roleKey){Invoke-Sql "DELETE FROM astatradon.platform_roles WHERE role_key='$roleKey'"}} catch {}
        Remove-Item Env:ConnectionStrings__Accounts,Env:PGPASSWORD,Env:Smtp__Password,Env:RateLimit__RequestsPerMinute,Env:AuthenticationRateLimit__RequestsPerMinute,Env:Security__TotpEncryptionKey,Env:Security__BlackVaultEncryptionKey,Env:Security__BlackVault__ActiveKeyId,Env:Security__BlackVault__Keys__key-a,Env:Security__BlackVault__Keys__key-b -ErrorAction SilentlyContinue
}
