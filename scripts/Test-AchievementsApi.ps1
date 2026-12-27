param([int]$Port=17044,[int]$PgPort=55432,[string]$ServicesPath='',[string]$PgDataDirectory='')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$services=if([string]::IsNullOrWhiteSpace($ServicesPath)){Join-Path $root '.tools/services'}else{[IO.Path]::GetFullPath($ServicesPath)}
$pgData=if([string]::IsNullOrWhiteSpace($PgDataDirectory)){Join-Path $services 'devdata'}else{[IO.Path]::GetFullPath($PgDataDirectory)}
$credential=Import-Clixml (Join-Path $services 'local-pg.xml')
$password=$credential.GetNetworkCredential().Password
$env:PGPASSWORD=$password
$psql=Join-Path $services 'pgsql/bin/psql.exe'
$serverDll=Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
$env:ConnectionStrings__Accounts="Host=127.0.0.1;Port=$PgPort;Database=postgres;Username=astat_dev;Password=$password"
$env:ASPNETCORE_URLS="https://localhost:$Port"
$env:ASPNETCORE_ENVIRONMENT='Development'
$env:RateLimit__RequestsPerMinute='1200'
$fixtureId=[guid]::NewGuid().ToString();$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$username='achievement_'+$suffix;$email=$username+'@example.test'
$accessBytes=New-Object byte[] 32;$refreshBytes=New-Object byte[] 32
$rng=[Security.Cryptography.RandomNumberGenerator]::Create();$rng.GetBytes($accessBytes);$rng.GetBytes($refreshBytes);$rng.Dispose()
$access=[Convert]::ToBase64String($accessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$refresh=[Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$sha=[Security.Cryptography.SHA256]::Create()
$accessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($access)))).Replace('-','')
$refreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh)))).Replace('-','');$sha.Dispose()
$api=$null;$apiLog=Join-Path $env:TEMP 'astatradon-achievements-api-test.log';$apiError=Join-Path $env:TEMP 'astatradon-achievements-api-test-error.log'
function Invoke-Sql([string]$Sql){& $psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql|Out-Null;if($LASTEXITCODE -ne 0){throw 'Isolated PostgreSQL fixture operation failed.'}}
try {
    if(!(Test-Path $serverDll)){throw 'Build the Release solution before running this integration check.'}
    $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe';& $pg -D $pgData status *> $null
    if($LASTEXITCODE -ne 0){throw 'The isolated local PostgreSQL test service is not running.'}
    & dotnet $serverDll --migrate;if($LASTEXITCODE -ne 0){throw 'Local test database migration failed.'}
    $seed=@"
INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,xp,created_at) VALUES('$fixtureId','$username','$email','integration-fixture',true,5000,now()-interval '3 years');
INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day');
INSERT INTO astatradon.profiles(account,display_name,about,specialization,skills,languages,operating_systems,interests,github_url,experience,avatar_data,banner_data,visibility) VALUES('$fixtureId','Fixture','about','specialist','["one"]','["one"]','["one"]','["one"]','https://github.com/example','experience','data:image/png;base64,AA==','data:image/png;base64,AA==','{"achievements":true}');
INSERT INTO astatradon.xp_events(account,event_key,source,amount,created_at) VALUES('$fixtureId','achievement-test-season','test_fixture',5000,now());
INSERT INTO astatradon.academy_completions(account,course,score) VALUES
('$fixtureId','osint-fundamentals',100),('$fixtureId','ethical-hacking',100),('$fixtureId','digital-forensics',100),
('$fixtureId','network-security',100),('$fixtureId','web-security',100),('$fixtureId','linux-fundamentals',100),
('$fixtureId','programming',100),('$fixtureId','ctf-challenges',100),('$fixtureId','digital-privacy',100);
INSERT INTO astatradon.academy_ctf_completions(account,challenge,difficulty,score) VALUES
('$fixtureId','lab-base64-warmup','Beginner',50),('$fixtureId','lab-auth-source','Easy',100),
('$fixtureId','lab-evidence-sha256','Medium',250),('$fixtureId','lab-auth-pattern','Hard',500),
('$fixtureId','lab-auth-timeline','Expert',750);
"@
    Invoke-Sql $seed
    $api=Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"'+$serverDll+'"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $base="https://localhost:$Port/";$ready=$false
    for($i=0;$i -lt 30;$i++){try{$health=Invoke-RestMethod ($base+'health') -SkipCertificateCheck -TimeoutSec 2;if($health.status -eq 'ready'){$ready=$true;break}}catch{};Start-Sleep -Milliseconds 300}
    if(!$ready){throw 'Achievement API did not become ready on its isolated loopback port.'}
    $headers=@{Authorization='Bearer '+$access}
    $catalogResponse=Invoke-WebRequest ($base+'achievements/catalog') -SkipCertificateCheck
    $catalog=ConvertFrom-Json -InputObject $catalogResponse.Content -NoEnumerate
    if($catalog.Count -lt 60 -or @($catalog.code|Select-Object -Unique).Count -ne $catalog.Count){throw "Expected at least 60 unique achievement entries; received $($catalog.Count)."}
    if(@($catalog|Where-Object {$_.hidden -and ($_.code -match 'founder|responsible|partner|contribution|beta|developer' -or $_.title -ne 'Скрытое достижение' -or $_.condition -ne 'Скрытое условие' -or $_.icon -ne 'lock-keyhole')}).Count){throw 'Hidden achievement metadata was exposed.'}
    Write-Output "PASS public achievement catalog ($($catalog.Count) entries; hidden metadata masked)"
    $unauthorized=Invoke-WebRequest ($base+'account/progression') -SkipCertificateCheck -SkipHttpErrorCheck
    if([int]$unauthorized.StatusCode -ne 401){throw "Anonymous progress returned HTTP $($unauthorized.StatusCode), expected 401."}
    $before=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    $progress=@($before.achievementProgress)
    if($progress.Count -ne $catalog.Count){throw 'Authenticated progress catalog does not match the public catalog.'}
    $concealed=@($progress|Where-Object {$_.hidden -and $null -eq $_.earnedAt})
    if(@($concealed|Where-Object {$null -ne $_.code -or $_.title -ne 'Скрытое достижение' -or $_.condition -ne 'Скрытое условие' -or $_.icon -ne 'lock-keyhole'}).Count){throw 'Un-earned hidden progress exposed its original metadata.'}
    if(@($before.achievements|Where-Object {$_.code -in @('early_access','bug_hunter','founder')}).Count){throw 'A non-owner fixture received an owner-only achievement.'}
    Write-Output 'PASS authenticated progress catalog, hidden-condition privacy, and Owner-only award boundaries'
    $required=@('tenure_1095','xp_5000','academy_9','first_trace','investigator','network_hunter','code_master','cyber_defender','digital_ghost','course_ethical_hacking','course_digital_forensics','course_linux_fundamentals','course_ctf_challenges','ctf_1','ctf_2','ctf_5','ctf_beginner_1','ctf_easy_1','ctf_medium_1','ctf_hard_1','ctf_expert_1','profile_10','winter_learner')
    $earnedCodes=@($before.achievements|ForEach-Object {$_.code})
    foreach($code in $required){if($earnedCodes -notcontains $code){throw "Verified fixture conditions did not award '$code'."}}
    $allLabs=@($progress|Where-Object {$_.code -eq 'ctf_5'})
    $invalidProgress=@($progress|Where-Object {$_.progress -lt 0 -or $_.progress -gt $_.target})
    if($allLabs.Count -ne 1 -or $null -eq $allLabs[0].earnedAt -or $allLabs[0].progress -ne 5 -or $allLabs[0].target -ne 5 -or $invalidProgress.Count){throw "Achievement progress invalid: all-labs=$($allLabs|ConvertTo-Json -Compress); out-of-range=$($invalidProgress.Count)."}
    if(@($progress|Where-Object {$_.hidden -and $null -ne $_.earnedAt -and $_.title -eq 'Скрытое достижение'}).Count){throw 'Earned hidden achievements did not reveal their earned metadata.'}
    $snapshot=@($before.achievements|Sort-Object code|ForEach-Object {"$($_.code)|$($_.earnedAt)"}) -join "`n"
    $again=Invoke-RestMethod ($base+'account/progression') -SkipCertificateCheck -Headers $headers
    $repeatSnapshot=@($again.achievements|Sort-Object code|ForEach-Object {"$($_.code)|$($_.earnedAt)"}) -join "`n"
    if($again.xp -ne $before.xp -or $repeatSnapshot -cne $snapshot){throw 'Repeated progression reads changed XP or achievement award history.'}
    Write-Output "PASS verified achievement conditions, repeat-read idempotency, earned metadata, and bounded progress ($(@($progress|Where-Object {$null -ne $_.earnedAt}).Count)/$($progress.Count))"
}
finally {
    if($api -and !$api.HasExited){Stop-Process -Id $api.Id -Force;Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue}
    try {Invoke-Sql "DELETE FROM astatradon.sessions WHERE account='$fixtureId'; DELETE FROM astatradon.accounts WHERE id='$fixtureId';"} catch {}
    Remove-Item Env:ConnectionStrings__Accounts,Env:ASPNETCORE_URLS,Env:ASPNETCORE_ENVIRONMENT,Env:RateLimit__RequestsPerMinute,Env:PGPASSWORD -ErrorAction SilentlyContinue
}
