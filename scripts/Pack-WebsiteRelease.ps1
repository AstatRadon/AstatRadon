param([string]$Archive='artifacts/AstatRadon-0.1.7-win-x64.zip',[int]$ChunkSize=12582912)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$zip=Join-Path $root $Archive
if(!(Test-Path -LiteralPath $zip)){throw "Portable archive not found: $zip"}
$dist=Join-Path $root 'sites/astatradon/dist'
$download=Join-Path $dist 'download'
New-Item -ItemType Directory -Path $download -Force | Out-Null
$info=Get-Item -LiteralPath $zip
$hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
$parts=[System.Collections.Generic.List[string]]::new()
$source=[IO.File]::OpenRead($zip)
try {
    $index=0
    while($source.Position -lt $source.Length){
        $name="part-$index.bin"; $parts.Add($name)
        $target=[IO.File]::Create((Join-Path $download $name))
        try {
            $buffer=New-Object byte[] 1048576; $remaining=[Math]::Min([long]$ChunkSize,$source.Length-$source.Position)
            while($remaining -gt 0){$read=$source.Read($buffer,0,[int][Math]::Min($buffer.Length,$remaining));if($read -le 0){throw 'Portable archive ended unexpectedly.'};$target.Write($buffer,0,$read);$remaining-=$read}
        } finally {$target.Dispose()}
        $index++
    }
} finally {$source.Dispose()}
Get-ChildItem -LiteralPath $download -File -Filter 'part-*.bin' | Where-Object {$_.Name -notin $parts} | Remove-Item -Force
$manifest=[ordered]@{parts=$parts;size=$info.Length;sha256=$hash;name=$info.Name} | ConvertTo-Json -Depth 4
Set-Content -LiteralPath (Join-Path $download 'release.json') -Value $manifest -Encoding utf8
Set-Content -LiteralPath (Join-Path $root 'sites/astatradon/src/download/release.json') -Value $manifest -Encoding utf8
foreach($page in @((Join-Path $root 'sites/astatradon/src/index.html'),(Join-Path $dist 'index.html'))){
    $html=Get-Content -LiteralPath $page -Raw
    $html=$html.Replace('Версия 0.1.6','Версия 0.1.7').Replace('WINDOWS x64 · 0.1.6','WINDOWS x64 · 0.1.7')
    $html=$html.Replace('Распакуйте ZIP и откройте <code>AstatRadon.Desktop.exe</code>. В архиве — клиент с локальными инструментами. Для входа в аккаунт нужен отдельно настроенный HTTPS-сервер.','Распакуйте ZIP в отдельную папку и откройте <code>AstatRadon.exe</code>. Запускатель покажет ASTAT Gateway; после входа откроется настольный клиент. Community, новости, профили и Arsenal доступны в веб-разделе.')
    Set-Content -LiteralPath $page -Value $html -NoNewline -Encoding utf8
}
Get-Item -LiteralPath $zip | Select-Object FullName,Length
Write-Output "SHA256 $hash"
Write-Output "Parts $($parts.Count)"
