param([Parameter(Mandatory)][string]$AssetsFile,[Parameter(Mandatory)][string]$OutputFile)
$ErrorActionPreference='Stop'
$assets=Get-Content -Raw -LiteralPath $AssetsFile | ConvertFrom-Json
$packages=@(foreach($entry in $assets.libraries.PSObject.Properties){
    if($entry.Value.type -ne 'package'){continue}
    $name,$version=$entry.Name -split '/',2
    $encodedVersion=[uri]::EscapeDataString($version)
    [ordered]@{
        name=$name
        versionInfo=$version
        SPDXID=('SPDXRef-'+($entry.Name -replace '[^a-zA-Z0-9.-]','-'))
        downloadLocation='NOASSERTION'
        filesAnalyzed=$false
        licenseConcluded='NOASSERTION'
        licenseDeclared='NOASSERTION'
        copyrightText='NOASSERTION'
        externalRefs=@(@{referenceCategory='PACKAGE-MANAGER';referenceType='purl';referenceLocator="pkg:nuget/$name@$encodedVersion"})
    }
})
$ids=@($packages | ForEach-Object {$_.SPDXID})
if(@($ids | Select-Object -Unique).Count -ne $ids.Count){throw 'Duplicate SPDX package identifiers.'}
$document=[ordered]@{
    spdxVersion='SPDX-2.3'
    dataLicense='CC0-1.0'
    SPDXID='SPDXRef-DOCUMENT'
    name='AstatRadon NuGet dependency inventory'
    documentNamespace="https://astatradon.online/sbom/$([guid]::NewGuid())"
    creationInfo=@{created=[DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ');creators=@('Tool: AstatRadon dependency inventory')}
    packages=$packages
    documentDescribes=$ids
}
$document | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $OutputFile -Encoding utf8
