$ErrorActionPreference = 'Stop'

$arguments = @(
    'list', 'AstatRadon.sln', 'package',
    '--vulnerable', '--include-transitive', '--no-restore',
    '--format', 'json', '--output-version', '1'
)

$output = & dotnet @arguments 2>&1
$exitCode = $LASTEXITCODE
if ($exitCode -ne 0) {
    throw "NuGet vulnerability audit failed with exit code $exitCode.`n$($output -join [Environment]::NewLine)"
}

try {
    $report = ($output -join [Environment]::NewLine) | ConvertFrom-Json -ErrorAction Stop
}
catch {
    throw "NuGet vulnerability audit returned invalid JSON: $($_.Exception.Message)"
}

if ($report.version -ne 1 -or $null -eq $report.projects) {
    throw 'NuGet vulnerability audit returned an unsupported or incomplete report.'
}

$findings = [System.Collections.Generic.List[string]]::new()
$pending = [System.Collections.Generic.Stack[object]]::new()
$pending.Push($report)

while ($pending.Count -gt 0) {
    $item = $pending.Pop()
    if ($null -eq $item) { continue }

    if ($item -is [System.Collections.IDictionary]) {
        foreach ($key in $item.Keys) {
            $value = $item[$key]
            if ([string]$key -eq 'vulnerabilities' -and $null -ne $value) {
                foreach ($finding in @($value)) {
                    if ($null -ne $finding) {
                        $findings.Add(($finding | ConvertTo-Json -Compress -Depth 20))
                    }
                }
            }
            if ($null -ne $value -and $value -isnot [string]) { $pending.Push($value) }
        }
    }
    elseif ($item -is [System.Management.Automation.PSCustomObject]) {
        foreach ($property in $item.PSObject.Properties) {
            $value = $property.Value
            if ($property.Name -eq 'vulnerabilities' -and $null -ne $value) {
                foreach ($finding in @($value)) {
                    if ($null -ne $finding) {
                        $findings.Add(($finding | ConvertTo-Json -Compress -Depth 20))
                    }
                }
            }
            if ($null -ne $value -and $value -isnot [string]) { $pending.Push($value) }
        }
    }
    elseif ($item -is [System.Collections.IEnumerable] -and $item -isnot [string]) {
        foreach ($value in $item) {
            if ($null -ne $value) { $pending.Push($value) }
        }
    }
}

if ($findings.Count -gt 0) {
    $details = $findings -join [Environment]::NewLine
    throw "NuGet vulnerabilities were found in direct or transitive dependencies:`n$details"
}

Write-Host "NuGet vulnerability audit passed across $($report.projects.Count) solution projects."
