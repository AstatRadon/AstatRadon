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
$api=$null;$fixtureId=[guid]::NewGuid().ToString()
$suffix=[guid]::NewGuid().ToString('N').Substring(0,10)
$username='nexustest_'+$suffix;$email=$username+'@example.test'
$rng=[Security.Cryptography.RandomNumberGenerator]::Create()
$accessBytes=New-Object byte[] 32;$refreshBytes=New-Object byte[] 32
$rng.GetBytes($accessBytes);$rng.GetBytes($refreshBytes);$rng.Dispose()
$access=[Convert]::ToBase64String($accessBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$refresh=[Convert]::ToBase64String($refreshBytes).TrimEnd('=').Replace('+','-').Replace('/','_')
$sha=[Security.Cryptography.SHA256]::Create()
$accessHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($access)))).Replace('-','')
$refreshHash=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($refresh)))).Replace('-','')
$sha.Dispose()
$seed="INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed) VALUES('$fixtureId','$username','$email','integration-fixture',true); INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$fixtureId',now()+interval '10 minutes',now()+interval '1 day');"
$apiLog=Join-Path $env:TEMP 'astatradon-community-api-test.log'
$apiError=Join-Path $env:TEMP 'astatradon-community-api-test-error.log'
function Invoke-Sql([string]$Sql) {
    & $psql -X -w -h 127.0.0.1 -p 55432 -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c $Sql | Out-Null
    if($LASTEXITCODE -ne 0){throw 'Local PostgreSQL fixture operation failed.'}
}
function Assert-Status($Response,[int]$Expected,[string]$Name) {
    if([int]$Response.StatusCode -ne $Expected){throw "$Name returned HTTP $($Response.StatusCode), expected $Expected."}
    Write-Output "PASS $Name ($Expected)"
}
try {
    if(!(Test-Path $serverDll)){throw 'Build the Release solution before running this integration check.'}
    $pg=Join-Path $services 'pgsql/bin/pg_ctl.exe'
    & $pg -D (Join-Path $services 'devdata') status *> $null
    if($LASTEXITCODE -ne 0){throw 'The isolated local PostgreSQL test service is not running.'}
    & dotnet $serverDll --migrate
    if($LASTEXITCODE -ne 0){throw 'Local test database migration failed.'}
    Invoke-Sql $seed
    $api=Start-Process -FilePath (Get-Command dotnet.exe).Source -ArgumentList @('"'+$serverDll+'"') -WorkingDirectory (Join-Path $root 'src/AstatRadon.Server') -WindowStyle Hidden -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $base="https://localhost:$Port/";$ready=$false
    for($i=0;$i -lt 20;$i++) {
        try {$health=Invoke-RestMethod ($base+'health') -SkipCertificateCheck -TimeoutSec 2;if($health.status -eq 'ready'){$ready=$true;break}} catch {}
        Start-Sleep -Milliseconds 300
    }
    if(!$ready){throw 'Source API did not become ready on its loopback test port.'}
    $headers=@{Authorization='Bearer '+$access}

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

    $ticket=Invoke-RestMethod ($base+'support/tickets') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{category='Technical';subject='Integration support fixture '+$suffix;body='Initial support message'}|ConvertTo-Json)
    if(!$ticket.id){throw 'Support ticket create returned no id.'};Write-Output 'PASS support ticket create'
    $ticketList=Invoke-RestMethod ($base+'support/tickets') -SkipCertificateCheck -Headers $headers
    if(!(@($ticketList)|Where-Object {$_.id -eq $ticket.id -and $_.subject -like '*'+$suffix})){throw 'User ticket list did not contain its ticket.'};Write-Output 'PASS owner-only support ticket list'
    $ticketMessages=Invoke-RestMethod ($base+'support/tickets/'+$ticket.id+'/messages') -SkipCertificateCheck -Headers $headers
    if(@($ticketMessages).Count -ne 1){throw 'Ticket history did not include initial message.'};Write-Output 'PASS support message history'
    $ticketReply=Invoke-WebRequest ($base+'support/tickets/'+$ticket.id+'/messages') -Method Post -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{body='Follow-up support fixture'}|ConvertTo-Json)
    Assert-Status $ticketReply 201 'Support ticket reply'
    $ticketStatus=Invoke-WebRequest ($base+'account/admin/support/tickets/'+$ticket.id) -Method Put -SkipCertificateCheck -Headers $headers -ContentType 'application/json' -Body (@{status='Resolved';priority='Normal'}|ConvertTo-Json) -SkipHttpErrorCheck
    Assert-Status $ticketStatus 403 'Support status staff-only'
}
finally {
    if($api -and !$api.HasExited){Stop-Process -Id $api.Id -Force;Wait-Process -Id $api.Id -Timeout 5 -ErrorAction SilentlyContinue}
    try {Invoke-Sql "DELETE FROM astatradon.chat_reports WHERE reporter='$fixtureId'; DELETE FROM astatradon.chat_messages WHERE author='$fixtureId'; DELETE FROM astatradon.sessions WHERE account='$fixtureId'; DELETE FROM astatradon.accounts WHERE id='$fixtureId';"} catch {}
    Remove-Item Env:ConnectionStrings__Accounts,Env:PGPASSWORD,Env:Smtp__Password -ErrorAction SilentlyContinue
}
