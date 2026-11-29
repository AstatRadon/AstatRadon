param([string]$Version='0.4.4',[string]$Archive="artifacts/AstatRadon-$Version-win-x64.zip",[int]$ChunkSize=12582912)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$archivePath=Join-Path $root $Archive
if(!(Test-Path -LiteralPath $archivePath)){throw "Portable archive not found: $archivePath"}
$site=Join-Path $root 'sites/astatradon'
$source=Join-Path $site 'src'
$existing=Join-Path $site 'dist'
$candidate=Join-Path $root "artifacts/site-release-candidate-$Version"
if(Test-Path -LiteralPath $candidate){throw "Candidate already exists: $candidate"}
New-Item -ItemType Directory -Path $candidate -Force|Out-Null
# Preserve existing Control Center, Community, download assets, and other locally maintained static files.
Get-ChildItem -LiteralPath $existing -Force|Copy-Item -Destination $candidate -Recurse -Force
# Overlay the version-controlled site source without deleting preserved local routes.
Get-ChildItem -LiteralPath $source -Force|Copy-Item -Destination $candidate -Recurse -Force
$sourceIndex=Join-Path $source 'index.html'
$html=Get-Content -LiteralPath $sourceIndex -Raw
$html=$html.Replace('Windows x64 · 0.1.7','Windows x64 · '+$Version+' · Beta').Replace('WINDOWS x64 · 0.1.7 · STABLE','WINDOWS x64 · '+$Version+' · BETA')
$html=$html.Replace('Доступная для загрузки stable-версия указана в release manifest. Новый локальный draft 0.2.2 ещё не опубликован и не предлагается как проверенный релиз.','Beta-сборка '+$Version+' для раннего ознакомления. Перед установкой сохраните данные и сверяйте SHA-256 скачанного архива.')
Set-Content -LiteralPath $sourceIndex -Value $html -NoNewline -Encoding utf8
Set-Content -LiteralPath (Join-Path $candidate 'index.html') -Value $html -NoNewline -Encoding utf8
$download=Join-Path $candidate 'download'
New-Item -ItemType Directory -Path $download -Force|Out-Null
Get-ChildItem -LiteralPath $download -File -Filter 'part-*.bin'|Remove-Item -Force
$file=Get-Item -LiteralPath $archivePath
$hash=(Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant()
$parts=[System.Collections.Generic.List[string]]::new()
$input=[IO.File]::OpenRead($archivePath)
try{$i=0;while($input.Position -lt $input.Length){$name="part-$i.bin";$parts.Add($name);$output=[IO.File]::Create((Join-Path $download $name));try{$buffer=New-Object byte[] 1048576;$remaining=[Math]::Min([long]$ChunkSize,$input.Length-$input.Position);while($remaining -gt 0){$read=$input.Read($buffer,0,[int][Math]::Min($buffer.Length,$remaining));if($read -le 0){throw 'Archive ended unexpectedly.'};$output.Write($buffer,0,$read);$remaining-=$read}}finally{$output.Dispose()};$i++}}finally{$input.Dispose()}
$manifest=[ordered]@{version=$Version;channel='Beta';name=$file.Name;size=$file.Length;sha256=$hash;parts=$parts}|ConvertTo-Json -Depth 4
Set-Content -LiteralPath (Join-Path $source 'download/release.json') -Value $manifest -Encoding utf8
Set-Content -LiteralPath (Join-Path $download 'release.json') -Value $manifest -Encoding utf8
$candidateArchive=Join-Path $root "artifacts/AstatRadon-Website-$Version-candidate.zip"
Compress-Archive -Path (Join-Path $candidate '*') -DestinationPath $candidateArchive -CompressionLevel Optimal -Force
Get-FileHash -LiteralPath $candidateArchive -Algorithm SHA256|Select-Object Algorithm,Hash,Path
Write-Output "App archive: $($file.FullName) ($($file.Length) bytes, SHA-256 $hash)"
Write-Output "Site candidate: $candidate"
Write-Output "Chunks: $($parts.Count)"
