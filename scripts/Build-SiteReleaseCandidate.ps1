param([ValidatePattern('^\d+\.\d+\.\d+(?:-[A-Za-z0-9.-]+)?$')][string]$Version='0.4.6',[string]$Archive="artifacts/AstatRadon-$Version-win-x64.zip",[ValidateRange(1,52428800)][int]$ChunkSize=12582912,[ValidatePattern('^[A-Za-z0-9-]+$')][string]$CandidateLabel='',[string]$CandidateRoot='artifacts',[switch]$Force)
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'PublicLegalGate.psm1') -Force
$root=Split-Path $PSScriptRoot
$artifacts=Join-Path $root 'artifacts'
$artifactsRoot=(Resolve-Path -LiteralPath $artifacts).Path
$archivePath=if([IO.Path]::IsPathRooted($Archive)){[IO.Path]::GetFullPath($Archive)}else{[IO.Path]::GetFullPath((Join-Path $root $Archive))}
if(!(Test-Path -LiteralPath $archivePath)){throw "Portable archive not found: $archivePath"}
$site=Join-Path $root 'sites/astatradon'
$source=Join-Path $site 'src'
$existing=Join-Path $site 'dist'
$legalVersionSource=Get-Content -LiteralPath (Join-Path $root 'src/AstatRadon.Core/Models/RegisterRequest.cs') -Raw
$legalVersionMatches=[regex]::Matches($legalVersionSource,'public const string (Terms|Privacy) = "([^"]+)";')
$legalVersions=@{}
foreach($match in $legalVersionMatches){$legalVersions[$match.Groups[1].Value]=$match.Groups[2].Value}
Assert-LegalApprovalRecord -RecordPath (Join-Path $root 'docs/legal-approval.json') -SourceRoot $source -Versions $legalVersions
foreach($legalPage in @(@{Name='terms';Key='Terms'},@{Name='privacy';Key='Privacy'})){
    $legalPath=Join-Path $source "$($legalPage.Name)/index.html"
    if(!$legalVersions.ContainsKey($legalPage.Key) -or !(Test-Path -LiteralPath $legalPath -PathType Leaf)){throw "Approved $($legalPage.Name) page and registration version are required before building a public candidate."}
    $legalHtml=Get-Content -LiteralPath $legalPath -Raw
    try { $null=Assert-ApprovedPublicLegalHtml -Document $legalPage.Key -Html $legalHtml -ExpectedVersion ([string]$legalVersions[$legalPage.Key]) }
    catch { throw "A public release candidate was not created. $($_.Exception.Message)" }
}
foreach($legalPage in @(@{Name='terms';Key='Terms'},@{Name='privacy';Key='Privacy'})){
    $legalPath=Join-Path $source "$($legalPage.Name)/en/index.html"
    if(!(Test-Path -LiteralPath $legalPath -PathType Leaf)){throw "Approved English legal page is required."}
    $legalHtml=Get-Content -LiteralPath $legalPath -Raw
    $null=Assert-ApprovedPublicLegalHtml -Document $legalPage.Key -Html $legalHtml -ExpectedVersion ([string]$legalVersions[$legalPage.Key]) -Language en
}
$candidateSuffix=if([string]::IsNullOrWhiteSpace($CandidateLabel)){''}else{"-$CandidateLabel"}
$candidateParent=if([IO.Path]::IsPathRooted($CandidateRoot)){[IO.Path]::GetFullPath($CandidateRoot)}else{[IO.Path]::GetFullPath((Join-Path $root $CandidateRoot))}
New-Item -ItemType Directory -Path $candidateParent -Force|Out-Null
$candidateParent=(Resolve-Path -LiteralPath $candidateParent).Path
$candidate=Join-Path $candidateParent "site-release-candidate-$Version$candidateSuffix"
$candidateFull=[IO.Path]::GetFullPath($candidate)
if(!$candidateFull.StartsWith($candidateParent+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Refusing to build a candidate outside CandidateRoot.'}
if(Test-Path -LiteralPath $candidateFull){if(!$Force){throw "Candidate already exists: $candidateFull. Pass -Force to replace this generated candidate."};$resolved=(Resolve-Path -LiteralPath $candidateFull).Path;if(!$resolved.StartsWith($candidateParent+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Refusing to remove a path outside CandidateRoot.'};Remove-Item -LiteralPath $resolved -Recurse -Force}
New-Item -ItemType Directory -Path $candidateFull -Force|Out-Null
# Preserve existing Control Center, Community, download assets, and other locally maintained static files.
Get-ChildItem -LiteralPath $existing -Force|Copy-Item -Destination $candidateFull -Recurse -Force
# Overlay the version-controlled site source without deleting preserved local routes.
Get-ChildItem -LiteralPath $source -Force|Copy-Item -Destination $candidateFull -Recurse -Force
& (Join-Path $PSScriptRoot 'Sync-ControlCenterCompression.ps1') -WwwRoot $candidateFull
$sourceIndex=Join-Path $candidateFull 'index.html'
$html=Get-Content -LiteralPath $sourceIndex -Raw
$html=[regex]::Replace($html,'Windows x64 · [0-9.]+ · Beta','Windows x64 · '+$Version+' · Beta')
$html=[regex]::Replace($html,'WINDOWS x64 · [0-9.]+ · BETA','WINDOWS x64 · '+$Version+' · BETA')
$html=[regex]::Replace($html,'Beta-сборка [0-9.]+ для раннего ознакомления\. Перед установкой сохраните данные и сверяйте SHA-256 скачанного архива\.',('Beta-сборка '+$Version+' для раннего ознакомления. Перед установкой сохраните данные и сверяйте SHA-256 скачанного архива.'))
Set-Content -LiteralPath (Join-Path $candidateFull 'index.html') -Value $html -NoNewline -Encoding utf8
$download=Join-Path $candidateFull 'download'
New-Item -ItemType Directory -Path $download -Force|Out-Null
Get-ChildItem -LiteralPath $download -File -Filter 'part-*.bin'|Remove-Item -Force
$file=Get-Item -LiteralPath $archivePath
$hash=(Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant()
$parts=[System.Collections.Generic.List[string]]::new()
$input=[IO.File]::OpenRead($archivePath)
try{$i=0;while($input.Position -lt $input.Length){$name="part-$i.bin";$parts.Add($name);$output=[IO.File]::Create((Join-Path $download $name));try{$buffer=New-Object byte[] 1048576;$remaining=[Math]::Min([long]$ChunkSize,$input.Length-$input.Position);while($remaining -gt 0){$read=$input.Read($buffer,0,[int][Math]::Min($buffer.Length,$remaining));if($read -le 0){throw 'Archive ended unexpectedly.'};$output.Write($buffer,0,$read);$remaining-=$read}}finally{$output.Dispose()};$i++}}finally{$input.Dispose()}
$sbomHash=& (Join-Path $PSScriptRoot 'Export-ReleaseSbom.ps1') -Archive $archivePath -OutputDirectory $download
$manifest=[ordered]@{sbom='dependency-sbom.spdx.json';sbomSha256=$sbomHash;version=$Version;channel='Beta';name="AstatRadon-$Version-Beta-win-x64.zip";size=$file.Length;sha256=$hash;parts=$parts}|ConvertTo-Json -Depth 4
Set-Content -LiteralPath (Join-Path $download 'release.json') -Value $manifest -Encoding utf8
& (Join-Path $PSScriptRoot 'Test-ReleaseSbomManifest.ps1') -DownloadDirectory $download
& (Join-Path $PSScriptRoot 'Test-ReleaseChunks.ps1') -DownloadDirectory $download
$candidateArchive=Join-Path $candidateParent "AstatRadon-Website-$Version$candidateSuffix-candidate.zip"
Compress-Archive -Path (Join-Path $candidateFull '*') -DestinationPath $candidateArchive -CompressionLevel Optimal -Force
Get-FileHash -LiteralPath $candidateArchive -Algorithm SHA256|Select-Object Algorithm,Hash,Path
Write-Output "App archive: $($file.FullName) ($($file.Length) bytes, SHA-256 $hash)"
Write-Output "Site candidate: $candidateFull"
Write-Output "Chunks: $($parts.Count)"


