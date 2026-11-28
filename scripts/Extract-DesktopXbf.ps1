param(
    [string] $Pri = "$PSScriptRoot/../original/portable/AstatRadon.Desktop.pri",
    [string] $Output = "$PSScriptRoot/../recovery/extracted-resources"
)
$ErrorActionPreference = 'Stop'
$data = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Pri).Path)
if ((Get-FileHash -LiteralPath $Pri).Hash -ne 'D8DEF2E85F682C79F3C6B2A6BD0701BE105C043F83BFC19DA2812AE620454AD6') {
    throw 'These offsets apply to the verified x64 AstatRadon 0.1.5 PRI only.'
}
New-Item -ItemType Directory -Force $Output | Out-Null
$resources = @{ 'App.xbf' = 209372; 'MainWindow.xbf' = 210708 }
foreach ($name in $resources.Keys) {
    $offset = $resources[$name]
    if ([Convert]::ToHexString($data[$offset..($offset + 3)]) -ne '58424600') {
        throw "Invalid XBF header for $name"
    }
    $length = 12 + [BitConverter]::ToInt32($data, $offset + 4) +
        [BitConverter]::ToInt32($data, $offset + 8)
    [IO.File]::WriteAllBytes((Join-Path (Resolve-Path $Output).Path $name), $data[$offset..($offset + $length - 1)])
}
