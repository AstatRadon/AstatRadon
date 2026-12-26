namespace AstatRadon.Core.Tools;

/// <summary>Bounded, guest-only monitoring script mapped read-only into a network-disabled Windows Sandbox.</summary>
public static class CerberusSandboxMonitorScript
{
    public const string FileName = "monitor.ps1";

    public const string Content = """
$ErrorActionPreference = 'SilentlyContinue'
$report = Join-Path ([Environment]::GetFolderPath('Desktop')) 'CERBERUS-observations.jsonl'
$limit = 5 * 60
$maxEvents = 10000
$eventCount = 0

function Write-Observation([string]$Kind, [object]$Data) {
    # Reserve the final record for the monitor termination marker.
    if ($script:eventCount -ge $script:maxEvents -or
        ($Kind -ne 'monitor ended' -and $script:eventCount -ge ($script:maxEvents - 1))) { return $false }
    $item = [ordered]@{ atUtc = [DateTimeOffset]::UtcNow.ToString('O'); kind = $Kind; data = $Data }
    Add-Content -LiteralPath $script:report -Value (ConvertTo-Json -InputObject $item -Compress -Depth 4) -Encoding UTF8
    $script:eventCount++
    return $true
}

function Get-ProcessState {
    $state = @{}
    foreach ($process in (Get-Process | Select-Object -First 512)) {
        try { $state[[string]$process.Id] = "$($process.ProcessName)|$($process.Path)" } catch { }
    }
    return $state
}

function Get-FileState {
    $state = @{}
    $roots = @($env:TEMP, $env:LOCALAPPDATA, $env:APPDATA, $env:ProgramData) |
        Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Container) } | Select-Object -Unique
    foreach ($root in $roots) {
        Get-ChildItem -LiteralPath $root -File -Force -ErrorAction SilentlyContinue |
            Select-Object -First 256 | ForEach-Object {
                $state[$_.FullName] = "$($_.Length)|$($_.LastWriteTimeUtc.Ticks)"
            }
    }
    return $state
}

function Get-RegistryState {
    $state = @{}
    $keys = @(
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run',
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\RunOnce',
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\Run',
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\RunOnce'
    )
    foreach ($key in $keys) {
        $values = Get-ItemProperty -LiteralPath $key -ErrorAction SilentlyContinue
        if ($null -eq $values) { continue }
        foreach ($property in $values.PSObject.Properties | Where-Object Name -NotIn @('PSPath','PSParentPath','PSChildName','PSDrive','PSProvider')) {
            $state["$key\$($property.Name)"] = [string]$property.Value
        }
    }
    return $state
}

function Write-StateChanges([string]$Kind, [hashtable]$Before, [hashtable]$After) {
    foreach ($key in $After.Keys) {
        if (!$Before.ContainsKey($key)) { if (!(Write-Observation "$Kind added" @{ name = $key; value = $After[$key] })) { return } }
        elseif ($Before[$key] -ne $After[$key]) { if (!(Write-Observation "$Kind changed" @{ name = $key; value = $After[$key] })) { return } }
    }
    foreach ($key in $Before.Keys) {
        if (!$After.ContainsKey($key)) { if (!(Write-Observation "$Kind removed" @{ name = $key; previous = $Before[$key] })) { return } }
    }
}

Set-Content -LiteralPath $report -Value '' -Encoding UTF8
$processState = Get-ProcessState
$fileState = Get-FileState
$registryState = Get-RegistryState
Write-Observation 'monitor started' @{ seconds = $limit; scope = 'process samples; top-level files in Temp/LocalAppData/AppData/ProgramData; four Run/RunOnce keys' } | Out-Null
Write-Host 'Сеть отключена; образец доступен только из read-only папки C:\Samples.'
Write-Host 'Чтобы запустить копию ТОЛЬКО внутри этой Windows Sandbox и начать наблюдение, введите RUN. Иначе введите любое другое значение.'
$answer = Read-Host 'Команда запуска'
if ($answer -cne 'RUN') { Write-Observation 'sample not started' @{} | Out-Null; exit 0 }

try {
    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = 'C:\Samples\sample.bin'
    $startInfo.UseShellExecute = $false
    $sample = [System.Diagnostics.Process]::Start($startInfo)
    if ($null -eq $sample) { throw 'Windows did not return a process.' }
    Write-Observation 'sample process started in sandbox' @{ processId = $sample.Id; name = $sample.ProcessName } | Out-Null
} catch {
    Write-Observation 'sample start failed in sandbox' @{ errorType = $_.Exception.GetType().Name } | Out-Null
    exit 1
}

$deadline = [DateTimeOffset]::UtcNow.AddSeconds($limit)
while ([DateTimeOffset]::UtcNow -lt $deadline -and $eventCount -lt ($maxEvents - 1)) {
    Start-Sleep -Seconds 2
    $nextProcesses = Get-ProcessState
    Write-StateChanges 'process' $processState $nextProcesses
    $processState = $nextProcesses
    $nextFiles = Get-FileState
    Write-StateChanges 'file' $fileState $nextFiles
    $fileState = $nextFiles
    $nextRegistry = Get-RegistryState
    Write-StateChanges 'registry' $registryState $nextRegistry
    $registryState = $nextRegistry
}
Write-Observation 'monitor ended' @{ reason = if ($eventCount -ge ($maxEvents - 1)) { 'event limit' } else { 'five-minute limit' } } | Out-Null
Write-Host "Наблюдения сохранены только внутри гостевой Windows Sandbox: $report"
Write-Host 'До закрытия Sandbox скопируйте только нужный отчёт вручную. Закрытие Sandbox уничтожит гостевое состояние.'
""";
}
