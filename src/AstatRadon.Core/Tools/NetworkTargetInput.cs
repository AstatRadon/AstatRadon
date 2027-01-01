using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Core.Tools;

/// <summary>Parses one literal host and an explicit, bounded list of TCP ports.</summary>
public static class NetworkTargetInput
{
    public static (string Host, int[] Ports) Parse(string input, int maximumPorts)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (maximumPorts is < 1 or > 32) throw new ArgumentOutOfRangeException(nameof(maximumPorts));
        var lines = input.Split('\n', StringSplitOptions.TrimEntries);
        if (lines.Length != 2) throw new ArgumentException("Укажите адрес цели и список TCP-портов на двух строках.");
        string host = lines[0];
        if (host.Length is < 1 or > 253 || host.Any(char.IsWhiteSpace) ||
            host.Any(char.IsControl) || host.Contains('%') ||
            Uri.CheckHostName(host) is not (UriHostNameType.Dns or UriHostNameType.IPv4 or UriHostNameType.IPv6))
            throw new ArgumentException("Укажите одно доменное имя или IP-адрес без URL и пути.");
        if (IPAddress.TryParse(host, out var address) && address.AddressFamily == AddressFamily.InterNetwork &&
            host != address.ToString())
            throw new ArgumentException("IPv4 должен быть записан четырьмя десятичными октетами.");
        var tokens = lines[1].Split(',', StringSplitOptions.TrimEntries);
        if (tokens.Length is < 1 || tokens.Length > maximumPorts)
            throw new ArgumentException($"Укажите не более {maximumPorts} явных TCP-портов.");
        var ports = new List<int>();
        foreach (var token in tokens)
        {
            if (token.Length is < 1 or > 5 || token.Any(c => c is < '0' or > '9') ||
                !int.TryParse(token, out var port) || port is < 1 or > 65535)
                throw new ArgumentException("TCP-порты должны быть числами от 1 до 65535.");
            if (!ports.Contains(port)) ports.Add(port);
        }
        return (host, ports.Order().ToArray());
    }
}