param([string]$Version='0.4.6',[string]$Archive="artifacts/AstatRadon-$Version-win-x64.zip",[int]$ChunkSize=12582912,[string]$ArtifactsRoot='artifacts',[switch]$Force)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$archivePath=if([IO.Path]::IsPathRooted($Archive)){$Archive}else{Join-Path $root $Archive}
if(!(Test-Path -LiteralPath $archivePath)){throw "Portable archive not found: $archivePath"}
$artifactPath=if([IO.Path]::IsPathRooted($ArtifactsRoot)){$ArtifactsRoot}else{Join-Path $root $ArtifactsRoot}
New-Item -ItemType Directory -Path $artifactPath -Force|Out-Null
$artifactPath=(Resolve-Path -LiteralPath $artifactPath).Path
$site=Join-Path $root 'sites/astatradon'
$source=Join-Path $root 'website'
$existing=Join-Path $site 'dist'
$candidate=Join-Path $artifactPath "site-release-candidate-$Version"
if(Test-Path -LiteralPath $candidate){if(!$Force){throw "Candidate already exists: $candidate. Pass -Force to replace this generated candidate."};$resolved=(Resolve-Path -LiteralPath $candidate).Path;if(!$resolved.StartsWith($artifactPath+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Refusing to remove a path outside the artifacts root.'};Remove-Item -LiteralPath $resolved -Recurse -Force}
New-Item -ItemType Directory -Path $candidate -Force|Out-Null
# Preserve locally maintained routes and generated content when a deployment snapshot is present.
if(Test-Path -LiteralPath $existing){Get-ChildItem -LiteralPath $existing -Force|Copy-Item -Destination $candidate -Recurse -Force}
# Overlay the version-controlled website source without deleting preserved local routes.
Get-ChildItem -LiteralPath $source -Force|Copy-Item -Destination $candidate -Recurse -Force
# Repository guidance is not a public website asset.
$readme=Join-Path $candidate 'README.md'
if(Test-Path -LiteralPath $readme){Remove-Item -LiteralPath $readme -Force}
$sourceIndex=Join-Path $source 'index.html'
$html=Get-Content -LiteralPath $sourceIndex -Raw
$html=[regex]::Replace($html,'Windows x64 · [0-9.]+ · Beta','Windows x64 · '+$Version+' · Beta')
$html=[regex]::Replace($html,'WINDOWS x64 · [0-9.]+ · BETA','WINDOWS x64 · '+$Version+' · BETA')
$html=[regex]::Replace($html,'Beta-сборка [0-9.]+ для раннего ознакомления\. Перед установкой сохраните данные и сверяйте SHA-256 скачанного архива\.',('Beta-сборка '+$Version+' для раннего ознакомления. Перед установкой сохраните данные и сверяйте SHA-256 скачанного архива.'))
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
Set-Content -LiteralPath (Join-Path $download 'release.json') -Value $manifest -Encoding utf8
$candidateArchive=Join-Path $artifactPath "AstatRadon-Website-$Version-candidate.zip"
Compress-Archive -Path (Join-Path $candidate '*') -DestinationPath $candidateArchive -CompressionLevel Optimal -Force
Get-FileHash -LiteralPath $candidateArchive -Algorithm SHA256|Select-Object Algorithm,Hash,Path
Write-Output "App archive: $($file.FullName) ($($file.Length) bytes, SHA-256 $hash)"
Write-Output "Site candidate: $candidate"
Write-Output "Chunks: $($parts.Count)"


