using System.Net.Security;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>
/// Shared fail-closed policy for TLS certificate validation callbacks.
/// </summary>
public static class TlsCertificatePolicy
{
    public static bool IsTrusted(SslPolicyErrors errors) => errors == SslPolicyErrors.None;
}
