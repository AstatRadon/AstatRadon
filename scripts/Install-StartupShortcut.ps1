$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$desktop=[Environment]::GetFolderPath('DesktopDirectory')
$exe=(Resolve-Path (Join-Path $root 'artifacts/startup/AstatRadon.exe')).Path
$w=New-Object -ComObject WScript.Shell
$destination=Join-Path $desktop 'AstatRadon.lnk'
$link=$w.CreateShortcut($destination)
$link.TargetPath=$exe
$link.Arguments=''
$link.IconLocation="$exe,0"
$link.WorkingDirectory=Split-Path $exe
$link.Save()
if ($w.CreateShortcut($destination).TargetPath -ne $exe) { throw 'Shortcut verification failed' }
$scriptPath=Join-Path $root 'scripts/Start-AstatRadon.ps1'
$known=@($exe,(Join-Path $desktop 'AstatRadon/AstatRadon.Desktop.exe'),(Join-Path $root 'artifacts/owner-profile/desktop/AstatRadon.Desktop.exe'))
foreach ($file in Get-ChildItem -LiteralPath $desktop -File -Filter 'AstatRadon*.lnk') {
    if ($file.FullName -eq $destination) {continue}
    $old=$w.CreateShortcut($file.FullName)
    $oldScript=[IO.Path]::GetFileName($old.TargetPath) -in 'powershell.exe','pwsh.exe' -and $old.Arguments -match ('(?i)-File\s+"'+[regex]::Escape($scriptPath)+'"\s*$')
    if ($old.TargetPath -in $known -or $oldScript) {Remove-Item -LiteralPath $file.FullName}
}
$item=(New-Object -ComObject Shell.Application).Namespace($desktop).ParseName('AstatRadon.lnk')
$verb=$item.Verbs() | Where-Object {$_.Name.Replace('&','') -in 'Pin to taskbar','Закрепить на панели задач'} | Select-Object -First 1
if ($verb) {$verb.DoIt()} else {'Manual taskbar pin required'}
