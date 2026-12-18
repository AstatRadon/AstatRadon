param(
    [Parameter(Mandatory)][string] $Certificate,
    [string] $UserName
)
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:17043'
function Request($route,$body,$expected) {
    $out = New-TemporaryFile
    try {
        $status = $body | ConvertTo-Json -Compress | curl.exe --noproxy '*' -sS --max-time 5 --cacert $Certificate -H 'Content-Type: application/json' --data-binary '@-' -o $out.FullName -w '%{http_code}' "$base/$route"
        if ($status -ne $expected) { throw "$route returned $status (expected $expected)" }
        Write-Host "$route $status"
        if ((Get-Item $out).Length) { Get-Content $out -Raw | ConvertFrom-Json }
    } finally { Remove-Item -LiteralPath $out.FullName }
}
if ([string]::IsNullOrWhiteSpace($UserName)) { $UserName='qa_'+[guid]::NewGuid().ToString('N').Substring(0,12) }
if ($UserName -notmatch '^qa_[a-f0-9]{12}$') { throw 'UserName must be a generated qa_<12 lowercase hex> fixture name.' }
$name=$UserName
$email="$name@example.test"
$password=[guid]::NewGuid().ToString()
Request 'auth/register' @{userName=$name;email=$email;password=$password;acceptedTerms=$true} 202
Request 'auth/login' @{email=$email;password=$password} 401
function Wait-ForMail($subject) {
    foreach ($attempt in 1..30) {
        $list=Invoke-RestMethod 'http://127.0.0.1:18025/api/v1/messages'
        $message=$list.messages | Where-Object { $_.To[0].Address -eq $email -and $_.Subject -eq $subject } | Sort-Object Created -Descending | Select-Object -First 1
        if ($message) { return Invoke-RestMethod "http://127.0.0.1:18025/api/v1/message/$($message.ID)" }
        Start-Sleep -Milliseconds 200
    }
    throw "Mailpit did not receive '$subject' for the generated fixture."
}
$mail=Wait-ForMail 'Подтвердите почту AstatRadon'
$code=[regex]::Match($mail.Text,'код: (\d{6})').Groups[1].Value
$token=[regex]::Match($mail.Text,'confirm#([\w-]+)').Groups[1].Value
if($token.Length -ne 43 -or $code.Length -ne 6){throw 'Mail code missing'}
Request 'auth/confirm' @{token=$token;code='invalid'} 400
Request 'auth/confirm' @{token=$token;code=$code} 204
Request 'auth/confirm' @{token=$token;code=$code} 400
$session=Request 'auth/login' @{email=$email;password=$password} 200
Request 'auth/logout' @{token=$session.refreshToken} 204
Request 'auth/refresh' @{token=$session.refreshToken} 401

# Exercise the real password-reset email path using only the ephemeral QA account.
$preResetSession=Request 'auth/login' @{email=$email;password=$password} 200
Request 'auth/forgot' @{email=$email} 202
$resetMail=Wait-ForMail 'Сброс пароля AstatRadon'
$resetToken=[regex]::Match($resetMail.Text,'/reset#([\w-]+)').Groups[1].Value
$resetCode=[regex]::Match($resetMail.Text,'Код действует 10 минут: (\d{6})').Groups[1].Value
if($resetToken.Length -ne 43 -or $resetCode.Length -ne 6){throw 'Password reset token or code missing from Mailpit message.'}
$newPassword=[guid]::NewGuid().ToString()+'Aa1!'
$wrongCode=[string](([int]$resetCode.Substring(0,1)+1)%10)+$resetCode.Substring(1)
Request 'auth/reset' @{token=$resetToken;code=$wrongCode;password=$newPassword} 400
Request 'auth/reset' @{token=$resetToken;code=$resetCode;password=$newPassword} 204
Request 'auth/reset' @{token=$resetToken;code=$resetCode;password=$password} 400
Request 'auth/refresh' @{token=$preResetSession.refreshToken} 401
Request 'auth/login' @{email=$email;password=$password} 401
$afterReset=Request 'auth/login' @{email=$email;password=$newPassword} 200
Request 'auth/logout' @{token=$afterReset.refreshToken} 204
Request 'auth/refresh' @{token=$afterReset.refreshToken} 401

