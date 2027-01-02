# PostgreSQL integration helper. Uses the disposable fixture database and HTTP API
# initialized by Test-CommunityApi.ps1.
param(
    [string]$Base, [string]$OperationId, [string]$MemberId,
    [hashtable]$LeadHeaders, [hashtable]$MemberHeaders,
    [string]$Psql, [int]$PgPort, [string]$TempDirectory,
    [string[]]$OriginalPermissions,
    [ValidateSet('Permission','Session')][string]$Revocation = 'Permission'
)

$ErrorActionPreference = 'Stop'
$suffix = [guid]::NewGuid().ToString('N')
$lockPath = Join-Path $TempDirectory "lease-lock-$suffix.sql"
$revokePath = Join-Path $TempDirectory "lease-revoke-$suffix.sql"
$restorePath = Join-Path $TempDirectory "lease-restore-$suffix.sql"
$argsPsql = @('-X','-w','-h','127.0.0.1','-p',"$PgPort",'-U','astat_dev','-d','postgres','-v','ON_ERROR_STOP=1','-f')
function Read-LeaseCount([string]$Query) {
    $result = & $Psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -At -c $Query
    if ($LASTEXITCODE -ne 0) { throw 'Fixture query failed.' }
    return [int]$result
}
function Get-LeaseTaskVersion([string]$TaskId) {
    $query="SELECT replace(to_char(updated_at AT TIME ZONE 'UTC','YYYY-MM-DD HH24:MI:SS.US'),' ','T') || 'Z' FROM astatradon.black_ops_operation_tasks WHERE id='$TaskId' AND operation='$OperationId'"
    $value=& $Psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -At -c $query
    if($LASTEXITCODE -ne 0 -or !$value){throw 'Task version unavailable.'}
    return [string]$value
}
function Start-LeaseSql([string]$Path) {
    $parameters = @{FilePath=$Psql; ArgumentList=$argsPsql+@($Path); PassThru=$true}
    if ($IsWindows) { $parameters.WindowStyle='Hidden' }
    Start-Process @parameters
}
$lockProcess=$null; $revokeProcess=$null; $requestJob=$null
try {
    $created = Invoke-RestMethod ($Base+"black-ops/operations/$OperationId/tasks") -Method Post -SkipCertificateCheck -Headers $LeadHeaders -ContentType 'application/json' -Body (@{title='Lease ordering';description='Disposable concurrency fixture';priority=1;assignedTo=$MemberId}|ConvertTo-Json -Compress)
    Set-Content -LiteralPath $lockPath -Encoding ascii -Value "BEGIN; SELECT id FROM astatradon.black_ops_operations WHERE id='$OperationId' FOR UPDATE; SELECT pg_sleep(8); COMMIT;"
    $sessionToken = $MemberHeaders.Authorization.Substring(7)
    $sessionHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($sessionToken))).ToLowerInvariant()
    $revokeSql = if($Revocation -eq 'Session') {
        "UPDATE astatradon.sessions SET expires=now()-interval '1 minute' WHERE access=decode('$sessionHash','hex');"
    } else {
        "UPDATE astatradon.black_ops_access SET permissions=array_remove(permissions,'UpdateAssignedTasks') WHERE account='$MemberId';"
    }
    Set-Content -LiteralPath $revokePath -Encoding ascii -Value $revokeSql
    $lockProcess = Start-LeaseSql $lockPath
    $ready=$false
    for($i=0;$i -lt 70;$i++) {
        if($lockProcess.HasExited){break}
        if((Read-LeaseCount "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND state='active' AND left(query,18)='SELECT pg_sleep(8)'") -gt 0){$ready=$true;break}
        Start-Sleep -Milliseconds 100
    }
    if(!$ready){throw 'Operation lock was not verified.'}
    $body = @{status='in_progress';reason='Lease ordering fixture';expectedUpdatedAt=(Get-LeaseTaskVersion $created.id)}|ConvertTo-Json -Compress
    $requestJob=Start-Job -ScriptBlock {param($uri,$headers,$body); $r=Invoke-WebRequest $uri -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $headers -ContentType 'application/json' -Body $body; [int]$r.StatusCode} -ArgumentList ($Base+"black-ops/operations/$OperationId/tasks/$($created.id)/status"),$MemberHeaders,$body
    $ready=$false
    for($i=0;$i -lt 60;$i++) {
        if($requestJob.State -in @('Failed','Completed','Stopped')){break}
        if((Read-LeaseCount "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND wait_event_type='Lock' AND query LIKE '%black_ops_operations%' AND query NOT LIKE '%black_ops_access access%'") -gt 0){$ready=$true;break}
        Start-Sleep -Milliseconds 100
    }
    if(!$ready){throw 'Authorized request did not reach the operation lock.'}
    $revokeProcess=Start-LeaseSql $revokePath
    $ready=$false
    for($i=0;$i -lt 50;$i++) {
        if($revokeProcess.HasExited){break}
        $queryPattern = if($Revocation -eq 'Session') { 'UPDATE astatradon.sessions SET expires=%' } else { 'UPDATE astatradon.black_ops_access SET permissions=array_remove%' }
        if((Read-LeaseCount "SELECT count(*) FROM pg_stat_activity WHERE datname='postgres' AND wait_event_type='Lock' AND query LIKE '$queryPattern'") -gt 0){$ready=$true;break}
        Start-Sleep -Milliseconds 100
    }
    if(!$ready){throw 'Revocation did not wait for the authorized request.'}
    Wait-Job $requestJob -Timeout 15 | Out-Null
    if($requestJob.State -ne 'Completed'){throw 'Authorized request did not complete.'}
    if([int](Receive-Job $requestJob -ErrorAction Stop | Select-Object -Last 1) -ne 200){throw 'Authorized mutation failed.'}
    if(!$revokeProcess.WaitForExit(10000)){throw 'Revocation did not complete.'}
    if($revokeProcess.ExitCode -ne 0){throw 'Revocation failed.'}
    if((Read-LeaseCount "SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation='$OperationId' AND id='$($created.id)' AND status='in_progress'") -ne 1){throw 'Mutation was not saved.'}
    $denied=Invoke-WebRequest ($Base+"black-ops/operations/$OperationId/tasks/$($created.id)/status") -Method Post -SkipCertificateCheck -SkipHttpErrorCheck -Headers $MemberHeaders -ContentType 'application/json' -Body $body
    $expectedStatus = if($Revocation -eq 'Session'){401}else{403}
    if([int]$denied.StatusCode -ne $expectedStatus){throw 'Request after revocation was not denied.'}
    if($Revocation -eq 'Session') {
        & $Psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c "UPDATE astatradon.sessions SET expires=now()+interval '1 hour' WHERE access=decode('$sessionHash','hex')" | Out-Null
        if($LASTEXITCODE -ne 0){throw 'Session fixture restoration failed.'}
    }
    $resolved=Invoke-WebRequest ($Base+"black-ops/operations/$OperationId/tasks/$($created.id)/status") -Method Post -SkipCertificateCheck -Headers $LeadHeaders -ContentType 'application/json' -Body (@{status='cancelled';reason='Resolve lease ordering fixture';expectedUpdatedAt=(Get-LeaseTaskVersion $created.id)}|ConvertTo-Json -Compress)
    if([int]$resolved.StatusCode -ne 200){throw 'Could not resolve the lease ordering fixture.'}
}
finally {
    if($lockProcess -and !$lockProcess.HasExited){$lockProcess.WaitForExit(15000) | Out-Null}
    if($requestJob){Wait-Job $requestJob -Timeout 15 | Out-Null; Remove-Job $requestJob -Force -ErrorAction SilentlyContinue}
    if($revokeProcess -and !$revokeProcess.HasExited){$revokeProcess.WaitForExit(15000) | Out-Null}
    if($Revocation -eq 'Session' -and $sessionHash) {
        & $Psql -X -w -h 127.0.0.1 -p $PgPort -U astat_dev -d postgres -v ON_ERROR_STOP=1 -c "UPDATE astatradon.sessions SET expires=now()+interval '1 hour' WHERE access=decode('$sessionHash','hex')" | Out-Null
    }
    $quoted = ($OriginalPermissions | ForEach-Object { "'" + $_.Replace("'","''") + "'" }) -join ','
    Set-Content -LiteralPath $restorePath -Encoding ascii -Value "UPDATE astatradon.black_ops_access SET permissions=ARRAY[$quoted]::text[] WHERE account='$MemberId';"
    & $Psql @argsPsql $restorePath | Out-Null
    Remove-Item -LiteralPath $lockPath,$revokePath,$restorePath -Force -ErrorAction SilentlyContinue
}
