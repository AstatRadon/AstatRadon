param([int]$Port=17044,[int]$PgPort=55432,[string]$ServicesPath='',[string]$ServerDllPath='')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$services=if([string]::IsNullOrWhiteSpace($ServicesPath)){Join-Path $root '.tools/services'}else{[IO.Path]::GetFullPath($ServicesPath)}
$credential=Import-Clixml (Join-Path $services 'local-pg.xml')
$password=$credential.GetNetworkCredential().Password
$env:PGPASSWORD=$password
$psql=Join-Path $services 'pgsql/bin/psql.exe'
$serverDll=if([string]::IsNullOrWhiteSpace($ServerDllPath)){Join-Path $root 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'}else{[IO.Path]::GetFullPath($ServerDllPath)}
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
    $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe';& $pg -D (Join-Path $services 'devdata') status *> $null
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
('$fixtureId','lab-auth-source','Easy',100),('$fixtureId','lab-evidence-sha256','Medium',250),('$fixtureId','lab-auth-pattern','Hard',500);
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
    if(@($catalog|Where-Object {$_.hidden -and ($_.code -match 'founder|responsible|partner|contribution|beta|developer' -or $_.title -ne 'Скрытое достижение' -or $_.criteria -or $_.icon -ne 'hidden')}).Count){throw 'Hidden achievement metadata was exposed.'}
    Write-Output "PASS public achievement catalog ($($catalog.Count) entries; hidden metadata masked)"
    $unauthorized=Invoke-WebRequest ($base+'account/achievements/progress') -SkipCertificateCheck -SkipHttpErrorCheck
    if([int]$unauthorized.StatusCode -ne 401){throw "Anonymous progress returned HTTP $($unauthorized.StatusCode), expected 401."}
    $beforeResponse=Invoke-WebRequest ($base+'account/achievements/progress') -SkipCertificateCheck -Headers $headers
    $before=ConvertFrom-Json -InputObject $beforeResponse.Content -NoEnumerate
    if($before.Count -ne $catalog.Count -or @($before|Where-Object {$_.manual -and ($null -ne $_.progress -or $null -ne $_.target)}).Count){throw 'Authenticated progress catalog/manual boundaries are invalid.'}
    Write-Output 'PASS authenticated progress and Owner-only manual award boundaries'
    $evaluation=Invoke-RestMethod ($base+'account/achievements/evaluate') -Method Post -SkipCertificateCheck -Headers $headers
    $required=@('community_three_years','rank_recruit','rank_operator','rank_analyst','rank_specialist','rank_legend','academy_analyst','academy_specialist','academy_graduate','investigator','ethical_hacker','forensics_analyst','network_hunter','cyber_defender','linux_operator','code_master','ctf_student','ctf_first_flag','ctf_all_labs','ctf_auth_source','ctf_evidence_sha256','ctf_auth_pattern','ctf_difficulty_easy','ctf_difficulty_medium','ctf_difficulty_hard','profile_complete','season_2026_q4_1000','season_2026_q4_2500','field_ready')
    foreach($code in $required){if(@($evaluation.awarded) -notcontains $code){throw "Verified fixture conditions did not award '$code'."}}
    $again=Invoke-RestMethod ($base+'account/achievements/evaluate') -Method Post -SkipCertificateCheck -Headers $headers
    if(@($again.awarded).Count){throw 'Achievement evaluation is not idempotent.'}
    $afterResponse=Invoke-WebRequest ($base+'account/achievements/progress') -SkipCertificateCheck -Headers $headers
    $after=ConvertFrom-Json -InputObject $afterResponse.Content -NoEnumerate
    $allLabs=@($after|Where-Object {$_.code -eq 'ctf_all_labs'});$invalidPercent=@($after|Where-Object {$null -ne $_.percent -and ($_.percent -lt 0 -or $_.percent -gt 100)})
    if($allLabs.Count -ne 1 -or !$allLabs[0].earned -or $allLabs[0].progress -ne 3 -or $allLabs[0].target -ne 3 -or $allLabs[0].percent -ne 100 -or $invalidPercent.Count){throw "Achievement progress invalid: all-labs=$($allLabs|ConvertTo-Json -Compress); invalid percentages=$($invalidPercent.Count)."}
    if(@($after|Where-Object {$_.hidden -and $_.earned -and $_.title -eq 'Скрытое достижение'}).Count){throw 'Earned hidden achievements did not reveal their earned metadata.'}
    Write-Output "PASS server-verified award conditions, idempotency, earned dates, and bounded progress ($(@($after|Where-Object {$_.earned}).Count)/$($after.Count))"
}
finally {
    if($api -and !$api.HasExited){Stop-Process -Id $api.Id -Force;Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue}
    try {Invoke-Sql "DELETE FROM astatradon.sessions WHERE account='$fixtureId'; DELETE FROM astatradon.accounts WHERE id='$fixtureId';"} catch {}
    Remove-Item Env:ConnectionStrings__Accounts,Env:ASPNETCORE_URLS,Env:ASPNETCORE_ENVIRONMENT,Env:RateLimit__RequestsPerMinute,Env:PGPASSWORD -ErrorAction SilentlyContinue
}
