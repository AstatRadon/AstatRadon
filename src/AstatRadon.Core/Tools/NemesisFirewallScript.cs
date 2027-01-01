using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Core.Tools;

/// <summary>Produces a reviewable, reversible local outbound firewall rule.</summary>
public static class NemesisFirewallScript
{
    public static string Create(string input, Guid ruleId)
    {
        if (ruleId == Guid.Empty || string.IsNullOrWhiteSpace(input) ||
            !IPAddress.TryParse(input.Trim(), out var address) ||
            address.AddressFamily is not (AddressFamily.InterNetwork or AddressFamily.InterNetworkV6) ||
            !string.Equals(address.ToString(), input.Trim(), StringComparison.OrdinalIgnoreCase) ||
            address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) ||
            address.IsIPv6Multicast || (address.AddressFamily == AddressFamily.InterNetworkV6 && address.ScopeId != 0))
            throw new ArgumentException("Укажите один канонический IP без порта, диапазона или зоны.");
        var ip = address.ToString();
        var name = $"AstatRadon-NEMESIS-{ruleId:N}";
        return $$"""
        #Requires -RunAsAdministrator
        [CmdletBinding(SupportsShouldProcess=$true)]
        param([switch]$Rollback)
        $ErrorActionPreference = 'Stop'
        $name = '{{name}}'
        $address = '{{ip}}'
        $marker = 'AstatRadon NEMESIS outbound containment {{ruleId:N}}'
        $existing = @(Get-NetFirewallRule -PolicyStore PersistentStore -ErrorAction Stop | Where-Object Name -eq $name)
        if ($existing.Count -gt 1) { throw 'Ambiguous rule name.' }
        if ($existing.Count -eq 1 -and $existing[0].Description -ne $marker) { throw 'Rule ownership mismatch.' }
        if ($Rollback) {
            if ($existing.Count -eq 0) { Write-Output 'Rule absent.'; return }
            $rule = $existing[0]
            $addresses = @($rule | Get-NetFirewallAddressFilter -ErrorAction Stop)
            $remote = if ($addresses.Count -eq 1 -and @($addresses[0].RemoteAddress).Count -eq 1) {
                [string]$addresses[0].RemoteAddress[0]
            } else { '' }
            $hostPrefix = if ($address.Contains(':')) { '/128' } else { '/32' }
            if ($remote.EndsWith($hostPrefix)) { $remote = $remote.Substring(0, $remote.Length - $hostPrefix.Length) }
            $parsed = $null
            $validAddress = [System.Net.IPAddress]::TryParse($remote, [ref]$parsed)
            if ($rule.Direction -ne 'Outbound' -or $rule.Action -ne 'Block' -or
                $addresses.Count -ne 1 -or @($addresses[0].RemoteAddress).Count -ne 1 -or
                -not $validAddress -or $parsed.ToString() -ne $address) {
                throw 'Rule settings changed; inspect manually before removal.'
            }
            if ($PSCmdlet.ShouldProcess($name, 'Remove outbound firewall rule')) {
                $existing[0] | Remove-NetFirewallRule -ErrorAction Stop
            }
            return
        }
        if ($existing.Count -ne 0) { throw 'Rule already exists; inspect it before proceeding.' }
        if ($PSCmdlet.ShouldProcess($address, 'Block outbound traffic on this computer')) {
            New-NetFirewallRule -PolicyStore PersistentStore -Name $name -DisplayName $name -Description $marker -Direction Outbound -Action Block -RemoteAddress $address -Profile Any -ErrorAction Stop | Out-Null
        }
        """ + Environment.NewLine;
    }
}
