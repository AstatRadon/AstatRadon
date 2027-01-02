param([string]$ServerDll = '', [int]$Port = 17045)
$ErrorActionPreference = 'Stop'

if ($env:ASTAT_INTEGRATION_TEST -cne '1') { throw 'Set ASTAT_INTEGRATION_TEST=1 to enable this isolated database test.' }
if ($env:PGHOST -notin @('localhost', '127.0.0.1', '::1')) { throw 'This test may connect only to a loopback PostgreSQL host.' }
foreach ($key in @('ConnectionStrings__Accounts', 'PGPASSWORD', 'PGUSER', 'PGDATABASE', 'PGPORT')) {
    if ([string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($key))) { throw "Missing isolated PostgreSQL setting: $key" }
}
if ([string]::IsNullOrWhiteSpace($ServerDll)) {
    $ServerDll = Join-Path (Split-Path $PSScriptRoot) 'src/AstatRadon.Server/bin/Release/net10.0/AstatRadon.Server.dll'
}
if (-not (Test-Path -LiteralPath $ServerDll)) { throw 'Build the Release server before running this integration check.' }
$psql = (Get-Command psql -ErrorAction Stop).Source
$base = "https://127.0.0.1:$Port/"
$suffix = [Guid]::NewGuid().ToString('N').Substring(0, 10)
$ownerId = [Guid]::NewGuid().ToString()
$memberId = [Guid]::NewGuid().ToString()
$outsiderId = [Guid]::NewGuid().ToString()
$mfaId = [Guid]::NewGuid().ToString()
$ownerName = "closedowner_$suffix"
$memberName = "closedmember_$suffix"
$outsiderName = "closedoutsider_$suffix"
$mfaName = "closedmfa_$suffix"
$ownerToken = $null; $memberToken = $null; $outsiderToken = $null
$mfaToken = $null
$mfaSessionFamilies = @()
$ownerPublicId = 0L; $memberPublicId = 0L; $outsiderPublicId = 0L
$mfaPublicId = 0L
$apiProcess = $null
$deviceKey = $null
$apiLog = Join-Path ([IO.Path]::GetTempPath()) "astat-closed-channels-$suffix.log"
$apiError = Join-Path ([IO.Path]::GetTempPath()) "astat-closed-channels-$suffix.err.log"

function Invoke-Sql([string]$Sql) {
    $result = & $psql -X -q -w -h $env:PGHOST -p $env:PGPORT -U $env:PGUSER -d $env:PGDATABASE -v ON_ERROR_STOP=1 -At -c $Sql
    if ($LASTEXITCODE -ne 0) { throw 'Isolated PostgreSQL fixture operation failed.' }
    return $result
}
function New-TestToken {
    return [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_')
}
function Get-TokenDigest([string]$Token) {
    return [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($Token)))
}
function New-TestPasswordHash([string]$Identity, [string]$Password) {
    $runtime = & dotnet --list-runtimes | Where-Object { $_ -match '^Microsoft\.AspNetCore\.App\s+10\.' } | Select-Object -Last 1
    if ($runtime -notmatch '^Microsoft\.AspNetCore\.App\s+([^ ]+)\s+\[(.+)\]$') { throw 'The ASP.NET Core 10 Identity runtime is required for the isolated password fixture.' }
    $identityAssembly = Join-Path $Matches[2] (Join-Path $Matches[1] 'Microsoft.Extensions.Identity.Core.dll')
    [Reflection.Assembly]::LoadFrom($identityAssembly) | Out-Null
    $hasher = [Microsoft.AspNetCore.Identity.PasswordHasher[string]]::new()
    return $hasher.HashPassword($Identity, $Password)
}
function Get-TestTotpStep {
    return [long][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds() / 30.0)
}
function Get-TestTotpCode([string]$Base32, [long]$Step) {
    $alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ234567'
    $secret = [Collections.Generic.List[byte]]::new()
    $buffer = 0; $bits = 0
    foreach ($char in $Base32.TrimEnd('=').ToUpperInvariant().ToCharArray()) {
        $index = $alphabet.IndexOf($char)
        if ($index -lt 0) { throw 'The isolated API returned an invalid Base32 TOTP secret.' }
        $buffer = ($buffer -shl 5) -bor $index; $bits += 5
        if ($bits -ge 8) { $bits -= 8; $secret.Add([byte](($buffer -shr $bits) -band 255)); $buffer = $buffer -band ((1 -shl $bits) - 1) }
    }
    $counter = $Step; $message = [byte[]]::new(8)
    for ($i = 7; $i -ge 0; $i--) { $message[$i] = [byte]($counter -band 255); $counter = [long][Math]::Floor($counter / 256) }
    $hmac = [Security.Cryptography.HMACSHA1]::new($secret.ToArray())
    try { $hash = $hmac.ComputeHash($message) } finally { $hmac.Dispose() }
    $offset = $hash[19] -band 15
    $binary = (($hash[$offset] -band 127) * 16777216) + ($hash[$offset + 1] * 65536) + ($hash[$offset + 2] * 256) + $hash[$offset + 3]
    return ('{0:D6}' -f ($binary % 1000000))
}
function Assert-Status($Response, [int]$Expected, [string]$Name) {
    if ([int]$Response.StatusCode -ne $Expected) { throw "$Name returned HTTP $($Response.StatusCode), expected $Expected." }
    Write-Output "PASS $Name ($Expected)"
}
function Invoke-Api([string]$Token, [string]$Method, [string]$Path, $Body = $null) {
    $request = [System.Net.Http.HttpRequestMessage]::new([System.Net.Http.HttpMethod]::new($Method), ($base + $Path))
    if ($Token) { $request.Headers.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer', $Token) }
    if ($null -ne $Body) { $request.Content = [System.Net.Http.StringContent]::new(($Body | ConvertTo-Json -Depth 10 -Compress), [Text.Encoding]::UTF8, 'application/json') }
    try {
        $response = $script:http.SendAsync($request).GetAwaiter().GetResult()
        try { return [pscustomobject]@{ StatusCode = [int]$response.StatusCode; Content = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult(); CacheControl = $response.Headers.CacheControl?.ToString() } }
        finally { $response.Dispose() }
    } finally { $request.Dispose() }
}

try {
    # Create the schema before fixture rows. This script is restricted to the
    # disposable loopback database provisioned by the integration workflow.
    Remove-Item Env:OwnerBootstrap__AccountId -ErrorAction SilentlyContinue
    dotnet $ServerDll --migrate
    if ($LASTEXITCODE -ne 0) { throw 'Test database migration failed.' }

    $ownerToken = New-TestToken; $memberToken = New-TestToken; $outsiderToken = New-TestToken; $mfaToken = New-TestToken
    $ownerPublicId = [long](Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,role) VALUES('$ownerId','$ownerName','$ownerName@example.test','fixture',true,'Owner') RETURNING public_id")
    $memberPublicId = [long](Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,role) VALUES('$memberId','$memberName','$memberName@example.test','fixture',true,'Member') RETURNING public_id")
    $outsiderPublicId = [long](Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,role) VALUES('$outsiderId','$outsiderName','$outsiderName@example.test','fixture',true,'Member') RETURNING public_id")
    $mfaPublicId = [long](Invoke-Sql "INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmed,role) VALUES('$mfaId','$mfaName','$mfaName@example.test','fixture',true,'Member') RETURNING public_id")
    $mfaPassword = 'Integration-Password-92!'
    $mfaPasswordHash = New-TestPasswordHash "$mfaName@example.test" $mfaPassword
    Invoke-Sql "UPDATE astatradon.accounts SET password_hash='$mfaPasswordHash' WHERE id='$mfaId'" | Out-Null
    foreach ($fixture in @(@{Id=$ownerId;Token=$ownerToken}, @{Id=$memberId;Token=$memberToken}, @{Id=$outsiderId;Token=$outsiderToken}, @{Id=$mfaId;Token=$mfaToken})) {
        $accessHash = Get-TokenDigest $fixture.Token
        $refreshHash = Get-TokenDigest (New-TestToken)
        Invoke-Sql "INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until) VALUES(decode('$accessHash','hex'),decode('$refreshHash','hex'),'$($fixture.Id)',now()+interval '10 minutes',now()+interval '1 day')" | Out-Null
    }
    $previousVaultKey = $env:Security__BlackVaultEncryptionKey
    $env:Security__BlackVaultEncryptionKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
    $env:OwnerBootstrap__AccountId = $ownerId
    $handler = [System.Net.Http.HttpClientHandler]::new()
    $handler.ServerCertificateCustomValidationCallback = [System.Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $script:http = [System.Net.Http.HttpClient]::new($handler)
    $script:http.Timeout = [TimeSpan]::FromSeconds(10)
    $apiProcess = Start-Process -FilePath (Get-Command dotnet).Source -ArgumentList @('"' + $ServerDll + '"') -WorkingDirectory (Join-Path (Split-Path $PSScriptRoot) 'src/AstatRadon.Server') -PassThru -RedirectStandardOutput $apiLog -RedirectStandardError $apiError
    $ready = $false
    for ($i = 0; $i -lt 60; $i++) {
        try { $health = Invoke-Api '' 'GET' 'health'; if ($health.StatusCode -eq 200) { $ready = $true; break } } catch { }
        if ($apiProcess.HasExited) { break }
        Start-Sleep -Milliseconds 500
    }
    if (-not $ready) { throw "Test API failed to become ready. See $apiError" }

    Assert-Status (Invoke-Api '' 'GET' 'community/dialogs') 401 'Unauthenticated direct-dialog list denied'
    Assert-Status (Invoke-Api $ownerToken 'POST' 'community/dialogs' @{ recipientAstatId = $ownerPublicId }) 400 'Self-dialog creation denied'
    Assert-Status (Invoke-Api $ownerToken 'POST' 'community/dialogs' @{ recipientAstatId = 9999999999999999 }) 404 'Unknown direct-dialog recipient hidden'
    $dialog = Invoke-Api $ownerToken 'POST' 'community/dialogs' @{ recipientAstatId = $memberPublicId }
    Assert-Status $dialog 200 'Participant creates direct dialog'
    $dialogId = [long](($dialog.Content | ConvertFrom-Json).id)
    $duplicateDialog = Invoke-Api $memberToken 'POST' 'community/dialogs' @{ recipientAstatId = $ownerPublicId }
    Assert-Status $duplicateDialog 200 'Reverse participant reuses direct dialog'
    if ([long](($duplicateDialog.Content | ConvertFrom-Json).id) -ne $dialogId) { throw 'Duplicate direct-dialog creation returned a second dialog.' }
    $outsiderDialogHistory = Invoke-Api $outsiderToken 'GET' "community/dialogs/$dialogId/messages"
    Assert-Status $outsiderDialogHistory 404 'Non-participant direct-dialog history hidden'
    $emptyDirectMessage = Invoke-Api $ownerToken 'POST' "community/dialogs/$dialogId/messages" @{ body = '   ' }
    Assert-Status $emptyDirectMessage 400 'Empty direct message rejected'
    $oversizedDirectMessage = Invoke-Api $ownerToken 'POST' "community/dialogs/$dialogId/messages" @{ body = ('x' * 4001) }
    Assert-Status $oversizedDirectMessage 400 'Oversized direct message rejected'
    $directBody = "private fixture $suffix"
    $directMessage = Invoke-Api $ownerToken 'POST' "community/dialogs/$dialogId/messages" @{ body = $directBody }
    Assert-Status $directMessage 201 'Participant sends direct message'
    $directHistory = Invoke-Api $memberToken 'GET' "community/dialogs/$dialogId/messages"
    Assert-Status $directHistory 200 'Other participant reads direct history'
    if ($directHistory.CacheControl -ne 'no-store' -or @((($directHistory.Content | ConvertFrom-Json) | Where-Object { $_.body -eq $directBody -and -not $_.own })).Count -ne 1) { throw 'Direct-message history was cached or did not return the private message to its recipient.' }
    $senderHistory = Invoke-Api $ownerToken 'GET' "community/dialogs/$dialogId/messages"
    if (@((($senderHistory.Content | ConvertFrom-Json) | Where-Object { $_.body -eq $directBody -and $_.own })).Count -ne 1) { throw 'Direct-message history did not mark the sender message as own for its author.' }
    $ownerDialogs = Invoke-Api $ownerToken 'GET' 'community/dialogs'
    if ($ownerDialogs.CacheControl -ne 'no-store' -or @((($ownerDialogs.Content | ConvertFrom-Json) | Where-Object { $_.id -eq $dialogId -and $_.lastMessage -eq $directBody })).Count -ne 1) { throw 'Direct-dialog list was cached or omitted its latest message.' }
    Assert-Status (Invoke-Api $ownerToken 'POST' "community/blocks/$memberPublicId") 204 'Participant blocks peer'
    $blockedDialogs = Invoke-Api $ownerToken 'GET' 'community/dialogs'
    if (@((($blockedDialogs.Content | ConvertFrom-Json) | Where-Object id -eq $dialogId)).Count -ne 0) { throw 'A blocked peer remained visible in direct dialogs.' }
    Assert-Status (Invoke-Api $ownerToken 'GET' "community/dialogs/$dialogId/messages") 404 'Blocked direct history hidden'
    Assert-Status (Invoke-Api $memberToken 'POST' "community/dialogs/$dialogId/messages" @{ body = 'blocked probe' }) 404 'Peer cannot message while blocked'
    Assert-Status (Invoke-Api $ownerToken 'DELETE' "community/blocks/$memberPublicId") 204 'Participant removes peer block'
    Assert-Status (Invoke-Api $memberToken 'POST' "community/dialogs/$dialogId/messages" @{ body = 'unblocked probe' }) 201 'Direct messaging resumes after unblock'
    Write-Output 'PASS direct-message participant access, idempotency, privacy, bounds, and reciprocal blocking'

    # Exercise trusted-device authentication end to end using only the ephemeral
    # integration database. The fixture key is generated in-process and never
    # leaves this test except for its public SPKI value.
    $deviceId = [Guid]::NewGuid().ToString()
    $deviceToken = New-TestToken
    $installationId = [Guid]::NewGuid().ToString('N')
    $deviceKey = [Security.Cryptography.ECDsa]::Create()
    $deviceKey.GenerateKey([Security.Cryptography.ECCurve]::CreateFromValue('1.2.840.10045.3.1.7'))
    $publicKey = [Convert]::ToHexString($deviceKey.ExportSubjectPublicKeyInfo())
    $deviceTokenHash = Get-TokenDigest $deviceToken
    $installationHash = Get-TokenDigest $installationId
    Invoke-Sql "INSERT INTO astatradon.trusted_devices(id,account,name,os,app_version,public_key,expires_at,trust_token_hash,installation_id_hash,strict_ip) VALUES('$deviceId','$memberId','integration device','Windows','test',decode('$publicKey','hex'),now()+interval '90 days',decode('$deviceTokenHash','hex'),decode('$installationHash','hex'),false)" | Out-Null

    $changedInstallation = [Guid]::NewGuid().ToString('N')
    $changedContext = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $changedInstallation }
    Assert-Status $changedContext 401 'Trusted-device login rejects changed installation identifier'

    Invoke-Sql "UPDATE astatradon.trusted_devices SET strict_ip=true,bound_ip='192.0.2.123'::inet WHERE id='$deviceId'" | Out-Null
    $changedIp = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $installationId }
    Assert-Status $changedIp 401 'Strict trusted-device login rejects changed IP address'
    Invoke-Sql "UPDATE astatradon.trusted_devices SET strict_ip=false,bound_ip=NULL WHERE id='$deviceId'" | Out-Null

    $expectedSid = New-TestToken; $changedSid = New-TestToken
    $expectedSidHash = Get-TokenDigest $expectedSid
    Invoke-Sql "UPDATE astatradon.trusted_devices SET sid_pseudonym_hash=decode('$expectedSidHash','hex') WHERE id='$deviceId'" | Out-Null
    $sidMismatch = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $installationId; sidPseudonym = $changedSid }
    Assert-Status $sidMismatch 401 'Trusted-device login rejects changed SID pseudonym'
    Invoke-Sql "UPDATE astatradon.trusted_devices SET sid_pseudonym_hash=NULL WHERE id='$deviceId'" | Out-Null

    Invoke-Sql "UPDATE astatradon.trusted_devices SET expires_at=now()-interval '1 second' WHERE id='$deviceId'" | Out-Null
    $expiredDevice = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $installationId }
    Assert-Status $expiredDevice 401 'Expired trusted-device token denied'
    Invoke-Sql "UPDATE astatradon.trusted_devices SET expires_at=now()+interval '90 days' WHERE id='$deviceId'" | Out-Null

    $deviceChallengeResponse = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $installationId }
    Assert-Status $deviceChallengeResponse 200 'Trusted-device challenge issued'
    $deviceChallenge = $deviceChallengeResponse.Content | ConvertFrom-Json
    $challengeIdText = [Guid]::Parse([string]$deviceChallenge.challengeId).ToString('N')
    $signedPayload = [Text.Encoding]::UTF8.GetBytes("${challengeIdText}:$($deviceChallenge.challenge)")
    $deviceSignature = [Convert]::ToBase64String($deviceKey.SignData($signedPayload,[Security.Cryptography.HashAlgorithmName]::SHA256))
    $deviceLogin = Invoke-Api '' 'POST' 'auth/device/login' @{ challengeId = $deviceChallenge.challengeId; deviceId = $deviceId; trustToken = $deviceToken; signature = $deviceSignature; installationId = $installationId }
    Assert-Status $deviceLogin 200 'Trusted-device P-256 login succeeds'
    $deviceSession = $deviceLogin.Content | ConvertFrom-Json
    if ([string]::IsNullOrWhiteSpace($deviceSession.accessToken) -or [string]::IsNullOrWhiteSpace($deviceSession.refreshToken) -or $deviceSession.trustToken -eq $deviceToken) { throw 'Trusted-device login did not issue a session and rotate its trust token.' }

    $reusedChallenge = Invoke-Api '' 'POST' 'auth/device/login' @{ challengeId = $deviceChallenge.challengeId; deviceId = $deviceId; trustToken = $deviceSession.trustToken; signature = $deviceSignature; installationId = $installationId }
    Assert-Status $reusedChallenge 401 'Consumed trusted-device challenge cannot be replayed'
    $replayedToken = Invoke-Api '' 'POST' 'auth/device/challenge' @{ deviceId = $deviceId; trustToken = $deviceToken; installationId = $installationId }
    Assert-Status $replayedToken 401 'Reused previous trusted-device token rejected'
    $deviceState = Invoke-Sql "SELECT (revoked_at IS NOT NULL)::text || ':' || (trust_token_hash IS NULL)::text || ':' || (SELECT count(*) FROM astatradon.sessions WHERE device_hash=decode('$(Get-TokenDigest $deviceId.Replace('-','').ToLowerInvariant())','hex')) FROM astatradon.trusted_devices WHERE id='$deviceId'"
    if ($deviceState -ne 'true:true:0') { throw 'Replaying a rotated trusted-device token did not revoke the device and remove its session.' }
    Write-Output 'PASS trusted-device installation, IP, SID, expiry, challenge, token rotation, replay, revocation, and session invalidation'
    $deviceKey.Dispose(); $deviceKey = $null

    # Verify the full MFA enrollment and login contract on a fourth isolated
    # fixture account so revoking its test sessions cannot affect other cases.
    Assert-Status (Invoke-Api $mfaToken 'POST' 'account/mfa/enroll' @{}) 400 'MFA enrollment requires a password'
    Assert-Status (Invoke-Api $mfaToken 'POST' 'account/mfa/enroll' @{ password = 'Incorrect-Password!' }) 401 'MFA enrollment rejects an incorrect password'
    $mfaEnroll = Invoke-Api $mfaToken 'POST' 'account/mfa/enroll' @{ password = $mfaPassword }
    Assert-Status $mfaEnroll 200 'MFA enrollment accepts the account password'
    $mfaSecret = [string](($mfaEnroll.Content | ConvertFrom-Json).secret)
    if ($mfaSecret.Length -ne 32) { throw 'MFA enrollment returned a secret with an unexpected length.' }
    $currentMfaStep = Get-TestTotpStep
    $validSteps = @(($currentMfaStep - 1), $currentMfaStep, ($currentMfaStep + 1))
    $validCodes = @($validSteps | ForEach-Object { Get-TestTotpCode $mfaSecret $_ })
    $invalidCode = 0
    while ($validCodes -contains ('{0:D6}' -f $invalidCode)) { $invalidCode++ }
    Assert-Status (Invoke-Api $mfaToken 'POST' 'account/mfa/confirm' @{ code = ('{0:D6}' -f $invalidCode) }) 400 'MFA confirmation rejects an incorrect code'
    $mfaConfirm = $null
    for ($attempt = 0; $attempt -lt 4; $attempt++) {
        $candidateCode = Get-TestTotpCode $mfaSecret (Get-TestTotpStep)
        $mfaConfirm = Invoke-Api $mfaToken 'POST' 'account/mfa/confirm' @{ code = $candidateCode }
        if ($mfaConfirm.StatusCode -eq 200) { break }
        if ($mfaConfirm.StatusCode -ne 400) { break }
        Start-Sleep -Seconds 1
    }
    Assert-Status $mfaConfirm 200 'MFA confirmation enables TOTP and creates recovery codes'
    $recoveryCodes = @((($mfaConfirm.Content | ConvertFrom-Json).recoveryCodes))
    if ($recoveryCodes.Count -ne 10) { throw 'MFA confirmation did not return ten one-time recovery codes.' }

    $mfaLoginRequest = @{ email = "$mfaName@example.test"; password = $mfaPassword }
    $missingMfaCode = Invoke-Api '' 'POST' 'auth/login' $mfaLoginRequest
    Assert-Status $missingMfaCode 401 'MFA login requires a second factor'
    if (($missingMfaCode.Content | ConvertFrom-Json).code -ne 'totp_required') { throw 'MFA login did not identify the missing second factor.' }
    Assert-Status (Invoke-Api '' 'POST' 'auth/login' ($mfaLoginRequest + @{ totpCode = ('{0:D6}' -f $invalidCode) })) 401 'MFA login rejects an incorrect TOTP code'
    $freshTotp = Get-TestTotpCode $mfaSecret ((Get-TestTotpStep) + 1)
    $validMfaLogin = Invoke-Api '' 'POST' 'auth/login' ($mfaLoginRequest + @{ totpCode = $freshTotp })
    Assert-Status $validMfaLogin 200 'MFA login accepts a fresh TOTP code'
    $mfaSession = $validMfaLogin.Content | ConvertFrom-Json
    Assert-Status (Invoke-Api '' 'POST' 'auth/login' ($mfaLoginRequest + @{ totpCode = $freshTotp })) 401 'MFA login rejects replayed TOTP'
    $recoveryLogin = Invoke-Api '' 'POST' 'auth/login' ($mfaLoginRequest + @{ totpCode = $recoveryCodes[0] })
    Assert-Status $recoveryLogin 200 'MFA login accepts a one-time recovery code'
    $recoverySession = $recoveryLogin.Content | ConvertFrom-Json
    Assert-Status (Invoke-Api '' 'POST' 'auth/login' ($mfaLoginRequest + @{ totpCode = $recoveryCodes[0] })) 401 'MFA login rejects a reused recovery code'
    $mfaStatus = Invoke-Api $recoverySession.accessToken 'GET' 'account/mfa/status'
    Assert-Status $mfaStatus 200 'MFA status is available to the authenticated fixture'
    if (-not (($mfaStatus.Content | ConvertFrom-Json).enabled) -or ($mfaStatus.Content | ConvertFrom-Json).recoveryCodesRemaining -ne 9) { throw 'MFA state did not retain nine unused recovery codes after a one-time recovery login.' }
    $mfaSessionFamilies = @((Invoke-Sql "SELECT family FROM astatradon.sessions WHERE account='$mfaId'") | ForEach-Object {
        $family = [Guid]::Empty
        if (-not [Guid]::TryParse([string]$_, [ref]$family)) { throw 'MFA fixture returned an invalid session family.' }
        $family.ToString()
    })
    Assert-Status (Invoke-Api $recoverySession.accessToken 'POST' 'account/mfa/disable' @{ password = 'Incorrect-Password!'; code = $recoveryCodes[1] }) 401 'MFA disable rejects an incorrect password'
    Assert-Status (Invoke-Api $recoverySession.accessToken 'POST' 'account/mfa/disable' @{ password = $mfaPassword; code = $recoveryCodes[1] }) 204 'MFA disable requires password and consumes a recovery code'
    Assert-Status (Invoke-Api $recoverySession.accessToken 'GET' 'account/mfa/status') 401 'MFA disable revokes every prior session'
    $passwordOnlyLogin = Invoke-Api '' 'POST' 'auth/login' $mfaLoginRequest
    Assert-Status $passwordOnlyLogin 200 'Password-only login works after MFA is disabled'
    $disabledMfaStatus = Invoke-Api (($passwordOnlyLogin.Content | ConvertFrom-Json).accessToken) 'GET' 'account/mfa/status'
    Assert-Status $disabledMfaStatus 200 'Disabled MFA status is available after reauthentication'
    if (($disabledMfaStatus.Content | ConvertFrom-Json).enabled) { throw 'MFA remained enabled after the authenticated disable flow.' }
    Write-Output 'PASS MFA password re-authentication, TOTP enrollment/login, replay rejection, recovery-code single-use, disable, and session revocation'

    $memberChannels = Invoke-Api $memberToken 'GET' 'community/channels'
    Assert-Status $memberChannels 200 'Member channel catalog before closure'
    if (-not (@(($memberChannels.Content | ConvertFrom-Json) | Where-Object slug -eq 'general'))) { throw 'Open General channel was not discoverable.' }
    $created = Invoke-Api $memberToken 'POST' 'community/channels/general/messages' @{ body = "closed channel fixture $suffix" }
    Assert-Status $created 201 'Member message before channel closure'
    $messageId = ([long](($created.Content | ConvertFrom-Json).id))

    $close = Invoke-Api $ownerToken 'PUT' 'account/admin/community/channels/general' @{ postMode = 'Everyone'; allowedRoles = @(); isClosed = $true }
    Assert-Status $close 204 'Owner closes channel'
    $grant = Invoke-Api $ownerToken 'PUT' "account/admin/community/channels/general/members/$memberPublicId"
    Assert-Status $grant 204 'Owner grants channel membership'
    $grantOwner = Invoke-Api $ownerToken 'PUT' "account/admin/community/channels/general/members/$ownerPublicId"
    Assert-Status $grantOwner 204 'Owner grants self channel membership'
    $ownerCanManage = Invoke-Api $ownerToken 'GET' 'account/admin/community/channels'
    Assert-Status $ownerCanManage 200 'Owner reads channel administration catalog'
    $memberClosedChannels = Invoke-Api $memberToken 'GET' 'community/channels'
    if (-not (@(($memberClosedChannels.Content | ConvertFrom-Json) | Where-Object { $_.slug -eq 'general' -and $_.isClosed }))) { throw 'Invited member could not discover the closed channel.' }
    $outsiderClosedChannels = Invoke-Api $outsiderToken 'GET' 'community/channels'
    if (@(($outsiderClosedChannels.Content | ConvertFrom-Json) | Where-Object slug -eq 'general').Count -ne 0) { throw 'Non-member discovered the closed channel.' }
    Assert-Status (Invoke-Api $outsiderToken 'GET' 'community/channels/general/messages') 403 'Closed-channel history denied'
    Assert-Status (Invoke-Api $outsiderToken 'GET' 'community/channels/general/events') 403 'Closed-channel event stream denied'
    Assert-Status (Invoke-Api $outsiderToken 'POST' 'community/channels/general/messages' @{ body = 'outsider probe' }) 403 'Closed-channel send denied'
    $query = [Uri]::EscapeDataString("closed channel fixture $suffix")
    $outsiderSearch = Invoke-Api $outsiderToken 'GET' "community/search?q=$query&channel=general"
    if (@(($outsiderSearch.Content | ConvertFrom-Json) | Where-Object id -eq $messageId).Count -ne 0) { throw 'Non-member found a closed-channel message through search.' }
    $memberHistory = Invoke-Api $memberToken 'GET' 'community/channels/general/messages'
    if (-not (@(($memberHistory.Content | ConvertFrom-Json) | Where-Object id -eq $messageId))) { throw 'Invited member could not read channel history.' }
    Write-Output 'PASS closed-channel discovery, history, events, sends, and search authorization'

    $revoke = Invoke-Api $ownerToken 'DELETE' "account/admin/community/channels/general/members/$memberPublicId"
    Assert-Status $revoke 204 'Owner revokes channel membership'
    $revokedChannels = Invoke-Api $memberToken 'GET' 'community/channels'
    if (@(($revokedChannels.Content | ConvertFrom-Json) | Where-Object slug -eq 'general').Count -ne 0) { throw 'Revoked member could still discover the closed channel.' }
    Assert-Status (Invoke-Api $memberToken 'GET' 'community/channels/general/messages') 403 'Revoked member history denied'
    Assert-Status (Invoke-Api $memberToken 'POST' 'community/channels/general/messages' @{ body = 'revoked send probe' }) 403 'Revoked member send denied'
    Assert-Status (Invoke-Api $memberToken 'PUT' "community/messages/$messageId" @{ body = 'revoked edit probe' }) 403 'Revoked member edit denied'
    Assert-Status (Invoke-Api $memberToken 'DELETE' "community/messages/$messageId") 403 'Revoked member delete denied'
    Assert-Status (Invoke-Api $memberToken 'POST' "community/messages/$messageId/reactions" @{ emoji = '👍' }) 403 'Revoked member reaction denied'
    Assert-Status (Invoke-Api $memberToken 'POST' "community/messages/$messageId/reports" @{ reason = 'revoked member probe' }) 404 'Revoked member report denied'
    Assert-Status (Invoke-Api $ownerToken 'DELETE' "account/admin/community/channels/general/members/$ownerPublicId") 204 'Owner revokes self channel membership'
    Assert-Status (Invoke-Api $ownerToken 'POST' "community/messages/$messageId/pin" @{ pinned = $true }) 403 'Closed-channel pin requires channel membership'
    Write-Output 'PASS revoked membership blocks discovery, history, sends, edits, deletes, reactions, and reports'

    $capabilities = "ARRAY['AccessBlackOperations','ViewOperations','ManageOperations','ReadMaterials','SubmitMaterials','ReviewMaterials']::text[]"
    Invoke-Sql "INSERT INTO astatradon.account_mfa(account,enabled_at) VALUES('$ownerId',now()),('$memberId',now()),('$outsiderId',now()) ON CONFLICT(account) DO UPDATE SET enabled_at=now(); INSERT INTO astatradon.black_ops_access(account,granted_by,reason,permissions) VALUES('$ownerId','$ownerId','Integration fixture',$capabilities),('$memberId','$ownerId','Integration fixture',$capabilities),('$outsiderId','$ownerId','Integration fixture',$capabilities)" | Out-Null
    Invoke-Sql "UPDATE astatradon.sessions SET mfa_verified_at=now() WHERE account IN ('$ownerId','$memberId','$outsiderId')" | Out-Null
    $sourceOp = [Guid]::NewGuid().ToString()
    $destOp = [Guid]::NewGuid().ToString()
    Invoke-Sql "INSERT INTO astatradon.black_ops_operations(id,title,objective,authorized_scope,authorization_basis,created_by) VALUES('$sourceOp','Source fixture','Test source operation','Owned test fixture','Isolated test fixture','$ownerId'),('$destOp','Destination fixture','Test destination operation','Owned test fixture','Isolated test fixture','$ownerId'); INSERT INTO astatradon.black_ops_operation_members(operation,account,member_role,added_by) VALUES('$sourceOp','$ownerId','lead','$ownerId'),('$sourceOp','$memberId','analyst','$ownerId'),('$destOp','$ownerId','lead','$ownerId')" | Out-Null
    $material = Invoke-Api $memberToken 'POST' "black-ops/operations/$sourceOp/materials" @{ title='Fixture evidence'; sourceLabel='Local fixture'; sourceReference='test'; summary='Synthetic test evidence'; confidence=1; classification='hypothesis' }
    Invoke-Sql "INSERT INTO astatradon.moderation_state(account,blocked) VALUES('$memberId',true) ON CONFLICT(account) DO UPDATE SET blocked=true" | Out-Null
    try {
        Assert-Status (Invoke-Api $memberToken 'GET' "black-ops/operations/$sourceOp/materials") 401 'Blocked specialist cannot read materials'
    }
    finally { Invoke-Sql "UPDATE astatradon.moderation_state SET blocked=false WHERE account='$memberId'" | Out-Null }
    Assert-Status $material 201 'Submit source material'
    $materialId = ($material.Content | ConvertFrom-Json).id
    $bytes = [Text.Encoding]::UTF8.GetBytes('Synthetic attachment transfer fixture')
    $digest = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
    $sourcePath = "black-ops/operations/$sourceOp/materials/$materialId"
    Assert-Status (Invoke-Api $memberToken 'POST' "$sourcePath/file" @{ fileName='fixture.txt'; contentBase64=[Convert]::ToBase64String($bytes); sha256=$digest }) 201 'Attach source fixture'
    Assert-Status (Invoke-Api $ownerToken 'POST' "$sourcePath/review" @{ decision='accepted'; reason='Independent fixture review' }) 200 'Accept source fixture'
    $transfer = @{ destinationOperation=$destOp; reason='Transfer synthetic fixture'; includeAttachment=$true }
    Assert-Status (Invoke-Api $memberToken 'POST' "$sourcePath/transfer" $transfer) 403 'Transfer requires destination membership'
    Assert-Status (Invoke-Api $outsiderToken 'POST' "$sourcePath/transfer" $transfer) 403 'Transfer requires source membership'
    $result = Invoke-Api $ownerToken 'POST' "$sourcePath/transfer" $transfer
    Assert-Status $result 201 'Transfer encrypted attachment'
    $newId = ($result.Content | ConvertFrom-Json).id
    $destPath = "black-ops/operations/$destOp/materials/$newId"
    $download = Invoke-Api $ownerToken 'GET' "$destPath/file"
    Assert-Status $download 200 'Download transferred attachment'
    $payload = $download.Content | ConvertFrom-Json
    if ($payload.sha256 -ne $digest -or $payload.contentBase64 -ne [Convert]::ToBase64String($bytes) -or $payload.fileName -ne 'fixture.txt') { throw 'Transferred attachment differs.' }
    Assert-Status (Invoke-Api $memberToken 'GET' "$destPath/file") 403 'Source member cannot download destination attachment'
    Assert-Status (Invoke-Api $ownerToken 'POST' "$sourcePath/transfer" $transfer) 409 'Duplicate transfer rejected'
    $stored = Invoke-Sql "SELECT count(*) FROM astatradon.black_ops_material_files WHERE material='$newId' AND plaintext_sha256='$digest' AND content_ciphertext<>decode('$digest','hex')"
    if ([int]$stored -ne 1) { throw 'Transferred encrypted record missing.' }
    # Corrupt only the synthetic fixture in this disposable database.
    Invoke-Sql "BEGIN; ALTER TABLE astatradon.black_ops_material_custody DISABLE TRIGGER black_ops_material_custody_immutable_rows; UPDATE astatradon.black_ops_material_custody SET detail='Corrupted fixture' WHERE material='$materialId' AND sequence_no=1; ALTER TABLE astatradon.black_ops_material_custody ENABLE TRIGGER black_ops_material_custody_immutable_rows; COMMIT" | Out-Null
    $rejected = Invoke-Api $ownerToken 'POST' "$sourcePath/transfer" $transfer
    Assert-Status $rejected 409 'Corrupted custody rejected'
    if (($rejected.Content | ConvertFrom-Json).error -ne 'source_custody_invalid') { throw 'Custody failure was not detected.' }
    Write-Output 'PASS BLACK OPS attachment transfer and authorization'

}
finally {
    if ($sourceOp -and $destOp) {
        try {
            Invoke-Sql "DELETE FROM astatradon.black_ops_material_transfers WHERE source_operation IN ('$sourceOp','$destOp') OR destination_operation IN ('$sourceOp','$destOp'); DELETE FROM astatradon.black_ops_operations WHERE id IN ('$sourceOp','$destOp'); DELETE FROM astatradon.black_ops_access WHERE account IN ('$ownerId','$memberId','$outsiderId')" | Out-Null
        } catch { Write-Warning 'BLACK OPS fixture cleanup failed in disposable database.' }
    }
    $env:Security__BlackVaultEncryptionKey = $previousVaultKey
    if ($null -ne $deviceKey) { $deviceKey.Dispose() }
    if ($null -ne $script:http) { $script:http.Dispose(); $handler.Dispose() }
    if ($null -ne $apiProcess -and -not $apiProcess.HasExited) { $apiProcess.Kill(); $apiProcess.WaitForExit() }
    try {
        $mfaFamilySql = if ($mfaSessionFamilies.Count -gt 0) { "family IN ('$($mfaSessionFamilies -join "','")') OR " } else { '' }
        Invoke-Sql "UPDATE astatradon.chat_channels SET is_closed=false WHERE slug='general'; DELETE FROM astatradon.admin_audit WHERE actor IN ('$ownerId','$memberId','$outsiderId','$mfaId') OR target IN ('$ownerId','$memberId','$outsiderId','$mfaId'); DELETE FROM astatradon.chat_reports WHERE reporter IN ('$ownerId','$memberId','$outsiderId','$mfaId') OR message IN (SELECT id FROM astatradon.chat_messages WHERE author IN ('$ownerId','$memberId','$outsiderId','$mfaId')); DELETE FROM astatradon.chat_messages WHERE author IN ('$ownerId','$memberId','$outsiderId','$mfaId'); DELETE FROM astatradon.chat_channel_members WHERE account IN ('$ownerId','$memberId','$outsiderId','$mfaId'); DELETE FROM astatradon.session_refresh_history WHERE $mfaFamilySql family IN (SELECT family FROM astatradon.sessions WHERE account IN ('$ownerId','$memberId','$outsiderId','$mfaId')); DELETE FROM astatradon.accounts WHERE id IN ('$ownerId','$memberId','$outsiderId','$mfaId')" | Out-Null
    } catch { Write-Warning 'Fixture cleanup ran against an ephemeral CI database that will be discarded.' }
    Remove-Item Env:OwnerBootstrap__AccountId -ErrorAction SilentlyContinue
}
