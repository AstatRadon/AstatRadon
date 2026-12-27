param([string]$Domain='astatradon.online',[string]$DkimSelector='')
$ErrorActionPreference='Stop'
if ($Domain -notmatch '^(?=.{1,253}$)[a-zA-Z0-9](?:[a-zA-Z0-9.-]*[a-zA-Z0-9])?$') { throw 'Invalid domain.' }
if ($DkimSelector -and $DkimSelector -notmatch '^[a-zA-Z0-9_-]+$') { throw 'Invalid DKIM selector.' }
$queries=@(
    @{Name=$Domain;Type='MX'},
    @{Name=$Domain;Type='TXT'},
    @{Name="_dmarc.$Domain";Type='TXT'}
)
if ($DkimSelector) { $queries+=@{Name="$DkimSelector._domainkey.$Domain";Type='TXT'} }
$results=foreach ($query in $queries) {
    try {
        $records=@(Resolve-DnsName -Name $query.Name -Type $query.Type -DnsOnly -ErrorAction Stop |
            Where-Object { $_.Type -eq $query.Type } | ForEach-Object {
                if ($query.Type -eq 'TXT') { $_.Strings -join '' }
                else { "$($_.Preference) $($_.NameExchange)" }
            })
        @{name=$query.Name;type=$query.Type;status=if($records.Count){'observed'}else{'no-answer'};records=$records}
    } catch {
        @{name=$query.Name;type=$query.Type;status='unavailable';records=@();error=$_.Exception.Message}
    }
}
@{checkedAt=[DateTime]::UtcNow.ToString('o');domain=$Domain;dkimSelectorProvided=[bool]$DkimSelector;results=@($results)} | ConvertTo-Json -Depth 6
