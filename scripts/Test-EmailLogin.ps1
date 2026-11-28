param([Parameter(Mandatory)][string] $Certificate)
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
$name='qa_'+[guid]::NewGuid().ToString('N').Substring(0,12)
$email="$name@example.test"
$password=[guid]::NewGuid().ToString()
Request 'auth/register' @{userName=$name;email=$email;password=$password;acceptedTerms=$true} 202
Request 'auth/login' @{email=$email;password=$password} 401
foreach ($attempt in 1..20) {
    $list=Invoke-RestMethod 'http://127.0.0.1:18025/api/v1/messages'
    $msg=$list.messages | Where-Object {$_.To[0].Address -eq $email} | Select-Object -First 1
    if ($msg) {break}
    Start-Sleep -Milliseconds 200
}
if (!$msg) { throw 'Mailpit did not receive verification mail' }
$mail=Invoke-RestMethod "http://127.0.0.1:18025/api/v1/message/$($msg.ID)"
$code=[regex]::Match($mail.Text,'код: (\d{6})').Groups[1].Value
$token=[regex]::Match($mail.Text,'confirm#([\w-]+)').Groups[1].Value
if($token.Length -ne 43 -or $code.Length -ne 6){throw 'Mail code missing'}
Request 'auth/confirm' @{token=$token;code='invalid'} 400
Request 'auth/confirm' @{token=$token;code=$code} 204
Request 'auth/confirm' @{token=$token;code=$code} 400
$session=Request 'auth/login' @{email=$email;password=$password} 200
$session=Request 'auth/refresh' @{token=$session.refreshToken} 200
Request 'auth/logout' @{token=$session.refreshToken} 204
Request 'auth/refresh' @{token=$session.refreshToken} 401

