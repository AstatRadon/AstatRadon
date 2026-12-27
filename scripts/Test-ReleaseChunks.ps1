param([Parameter(Mandatory)][string]$DownloadDirectory)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $DownloadDirectory).Path
$m=Get-Content -Raw -LiteralPath (Join-Path $root 'release.json') | ConvertFrom-Json
if ($m.sha256 -notmatch '^[a-fA-F0-9]{64}$' -or $m.size -le 0 -or @($m.parts).Count -lt 1 -or @($m.parts).Count -gt 10000) { throw 'Invalid release manifest.' }
$hash=[Security.Cryptography.IncrementalHash]::CreateHash([Security.Cryptography.HashAlgorithmName]::SHA256)
$buffer=[byte[]]::new(1048576)
[long]$total=0
try {
    for ($i=0; $i -lt $m.parts.Count; $i++) {
        $name="part-$i.bin"
        if ($m.parts[$i] -cne $name) { throw 'Invalid part name or order.' }
        $file=Get-Item -LiteralPath (Join-Path $root $name)
        if ($file.PSIsContainer -or ($file.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $file.Length -le 0 -or $file.Length -gt 52428800) { throw 'Invalid part file.' }
        $stream=[IO.File]::OpenRead($file.FullName)
        try {
            while (($read=$stream.Read($buffer,0,$buffer.Length)) -gt 0) {
                $total+=$read
                if ($total -gt $m.size) { throw 'Release size exceeded.' }
                $hash.AppendData($buffer,0,$read)
            }
        } finally { $stream.Dispose() }
    }
    $actual=[Convert]::ToHexString($hash.GetHashAndReset()).ToLowerInvariant()
    if ($total -ne $m.size -or $actual -ne $m.sha256) { throw 'Release size or SHA-256 mismatch.' }
    Write-Output "Verified release chunks: $total bytes, SHA-256 $actual"
} finally { $hash.Dispose() }
