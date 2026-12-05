param([string]$Root=(Split-Path $PSScriptRoot))
$ErrorActionPreference='Stop'
$rows=foreach($part in 'desktop','server'){
    $base=Join-Path $Root "artifacts/owner-profile/$part"
    if(!(Test-Path -LiteralPath $base -PathType Container)){
        if($part -eq 'desktop'){throw "Required startup component directory is missing: $base"}
        continue
    }
    foreach($f in Get-ChildItem -LiteralPath $base -File -Recurse){
        if ($f.Extension -in '.pdb','.md','.txt') {continue}
        $rel=$f.FullName.Substring($base.Length+1)
        $group=switch -Regex ($rel) {
            '^AstatRadon\.(Desktop|Core|Application|Infrastructure|Server)\.' {"AstatRadon.$($Matches[1])";break}
            'Sqlite|sqlite3' {'SQLite';break}
            'CommunityToolkit' {'CommunityToolkit.Mvvm';break}
            '^Microsoft.Extensions\.' {$f.BaseName;break}
            '^Assets\\|\.pri$|\.xbf$' {'Ресурсы интерфейса';break}
            'WinUI|Microsoft\.UI|WinRT|Microsoft\.Windows|\.winmd|\.mui$' {'Windows App SDK / WinUI';break}
            '^System\.|^Microsoft\.NET|coreclr|hostfxr|hostpolicy|clrjit|^mscor|^netstandard' {'.NET Runtime';break}
            'MailKit|MimeKit|Npgsql|BouncyCastle' {$f.BaseName;break}
            'WebView2' {'WebView2 Loader';break}
            default {'Компоненты поставки';break}
        }
        "$part`t$group`t$rel`t$((Get-FileHash -LiteralPath $f.FullName).Hash)"
    }
}
$rows | Set-Content -Encoding UTF8 (Join-Path $Root 'artifacts/startup/files.tsv')
