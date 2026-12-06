using System.Security.Cryptography;

namespace AstatRadon.Server.Security;

/// <summary>Verifies device trust proofs using the P-256 keys produced by supported clients.</summary>
public static class DeviceTrustSignatureVerifier
{
    private const string P256CurveOid = "1.2.840.10045.3.1.7";

    public static bool VerifyP256(ReadOnlySpan<byte> subjectPublicKeyInfo, ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature)
    {
        try
        {
            using var ecdsa = ECDsa.Create();
            ecdsa.ImportSubjectPublicKeyInfo(subjectPublicKeyInfo, out var bytesRead);
            return bytesRead == subjectPublicKeyInfo.Length &&
                   ecdsa.ExportParameters(false).Curve.Oid.Value == P256CurveOid &&
                   ecdsa.VerifyData(data, signature, HashAlgorithmName.SHA256);
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}
