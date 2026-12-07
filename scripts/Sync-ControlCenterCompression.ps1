param([string]$WwwRoot='')
$ErrorActionPreference='Stop'

$repoRoot=Split-Path $PSScriptRoot
$wwwRoot=if([string]::IsNullOrWhiteSpace($WwwRoot)){
    Join-Path $repoRoot 'src/AstatRadon.Server/wwwroot'
}else{
    [IO.Path]::GetFullPath($WwwRoot)
}
$controlRoot=[IO.Path]::GetFullPath((Join-Path $wwwRoot 'control'))
function Set-CompressedVariant([string]$SourcePath,[string]$Extension,[bool]$UseBrotli){
    $targetPath="$SourcePath.$Extension"
    $temporaryPath="$targetPath.$PID.tmp"
    $inputStream=$null
    $outputStream=$null
    $compressor=$null
    try{
        $inputStream=[IO.File]::OpenRead($SourcePath)
        $outputStream=[IO.File]::Create($temporaryPath)
        if($UseBrotli){
            $compressor=[IO.Compression.BrotliStream]::new($outputStream,[IO.Compression.CompressionLevel]::Optimal,$true)
        }else{
            $compressor=[IO.Compression.GZipStream]::new($outputStream,[IO.Compression.CompressionLevel]::Optimal,$true)
        }
        $inputStream.CopyTo($compressor)
        $compressor.Dispose();$compressor=$null
        $outputStream.Dispose();$outputStream=$null
        $inputStream.Dispose();$inputStream=$null
        Move-Item -LiteralPath $temporaryPath -Destination $targetPath -Force

        $compressed=[IO.File]::OpenRead($targetPath)
        $decoded=[IO.MemoryStream]::new()
        try{
            if($UseBrotli){$decoder=[IO.Compression.BrotliStream]::new($compressed,[IO.Compression.CompressionMode]::Decompress)}
            else{$decoder=[IO.Compression.GZipStream]::new($compressed,[IO.Compression.CompressionMode]::Decompress)}
            try{$decoder.CopyTo($decoded)}finally{$decoder.Dispose()}
            $sourceHash=(Get-FileHash -LiteralPath $SourcePath -Algorithm SHA256).Hash
            $decodedHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($decoded.ToArray()))
            if($sourceHash -ne $decodedHash){throw "Compressed $Extension file does not match $SourcePath"}
        }finally{$decoded.Dispose();$compressed.Dispose()}
        Write-Output "$Extension SHA-256 $((Get-FileHash -LiteralPath $targetPath -Algorithm SHA256).Hash)"
    }catch{
        if(Test-Path -LiteralPath $temporaryPath){Remove-Item -LiteralPath $temporaryPath -Force}
        throw
    }finally{
        if($compressor){$compressor.Dispose()}
        if($outputStream){$outputStream.Dispose()}
        if($inputStream){$inputStream.Dispose()}
    }
}

foreach($assetName in @('control.js','index.html')){
    $assetPath=[IO.Path]::GetFullPath((Join-Path $controlRoot $assetName))
    if(!$assetPath.StartsWith($controlRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
        throw "Refusing to compress a Control Center asset outside its wwwroot: $assetPath"
    }
    if(!(Test-Path -LiteralPath $assetPath -PathType Leaf)){
        throw "Control Center asset is missing: $assetPath"
    }
    Set-CompressedVariant -SourcePath $assetPath -Extension 'gz' -UseBrotli $false
    Set-CompressedVariant -SourcePath $assetPath -Extension 'br' -UseBrotli $true
}
