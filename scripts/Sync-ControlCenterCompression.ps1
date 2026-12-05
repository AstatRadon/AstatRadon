param([string]$WwwRoot='')
$ErrorActionPreference='Stop'

$repoRoot=Split-Path $PSScriptRoot
$wwwRoot=if([string]::IsNullOrWhiteSpace($WwwRoot)){
    Join-Path $repoRoot 'src/AstatRadon.Server/wwwroot'
}else{
    [IO.Path]::GetFullPath($WwwRoot)
}
$controlRoot=[IO.Path]::GetFullPath((Join-Path $wwwRoot 'control'))
$controlScript=[IO.Path]::GetFullPath((Join-Path $controlRoot 'control.js'))
if(!$controlScript.StartsWith($controlRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw 'Refusing to compress a Control Center asset outside its wwwroot.'
}
if(!(Test-Path -LiteralPath $controlScript -PathType Leaf)){
    throw "Control Center script is missing: $controlScript"
}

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

Set-CompressedVariant -SourcePath $controlScript -Extension 'gz' -UseBrotli $false
Set-CompressedVariant -SourcePath $controlScript -Extension 'br' -UseBrotli $true
