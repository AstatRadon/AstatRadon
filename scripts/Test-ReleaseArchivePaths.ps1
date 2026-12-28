$ErrorActionPreference = 'Stop'
$tokens = $null
$errors = $null
$ast = [System.Management.Automation.Language.Parser]::ParseFile(
    (Join-Path $PSScriptRoot '../tests/Test-ReleaseBundle.ps1'), [ref]$tokens, [ref]$errors)
if ($errors.Count) { throw 'Release verifier has syntax errors.' }
$function = $ast.Find({ param($node)
    $node -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq 'Assert-SafeZipEntries'
}, $true)
if (!$function) { throw 'Archive path validator missing.' }
. ([scriptblock]::Create($function.Extent.Text))
foreach ($names in @(
    @{ names = @('site/index.html', 'api/'); valid = $true },
    @{ names = @('../secret'); valid = $false },
    @{ names = @('api/a', 'API/A'); valid = $false },
    @{ names = @('C:/file'); valid = $false },
    @{ names = @('api\file'); valid = $false },
    @{ names = @('api/CON.txt'); valid = $false },
    @{ names = @('api/file.'); valid = $false },
    @{ names = @('api/file', 'api/file/'); valid = $false }
)) {
    $entries = @($names.names | ForEach-Object { [pscustomobject]@{ FullName = $_; ExternalAttributes = 0 } })
    $accepted = $true
    try { Assert-SafeZipEntries ([pscustomobject]@{ Entries = $entries }) }
    catch { $accepted = $false }
    if ($accepted -ne $names.valid) { throw 'Unexpected archive path validation result.' }
}
try {
    Assert-SafeZipEntries ([pscustomobject]@{ Entries = @([pscustomobject]@{ FullName = 'api/link'; ExternalAttributes = (0xA000 -shl 16) }) })
    throw 'Symbolic link accepted.'
} catch {
    if ($_.Exception.Message -eq 'Symbolic link accepted.') { throw }
}
Write-Output 'PASS release archive path validation'
