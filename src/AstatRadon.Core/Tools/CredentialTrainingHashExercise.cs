using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Tools;

public static class CredentialTrainingHashExercise
{
    private const int Iterations = 120_000;
    private static readonly byte[] Salt = Convert.FromHexString("8F2A7140B9D36C05E177A42B90C1F63D");
    private static readonly byte[] Expected = Convert.FromHexString("BD85B56A50426BF777ED348FE4A814BB3B6392B6F36099E4D7D93A9DE49B4764");

    /// <summary>Checks one candidate against a fixed synthetic fixture; accepts no hash or salt input.</summary>
    public static bool VerifyBuiltInTrainingPhrase(string? candidate)
    {
        if (string.IsNullOrEmpty(candidate) || candidate.Length > 256) return false;

        byte[] candidateBytes = Encoding.UTF8.GetBytes(candidate);
        byte[] derived = Array.Empty<byte>();
        try
        {
            derived = Rfc2898DeriveBytes.Pbkdf2(candidateBytes, Salt, Iterations, HashAlgorithmName.SHA256, Expected.Length);
            return CryptographicOperations.FixedTimeEquals(derived, Expected);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(candidateBytes);
            if (derived.Length > 0) CryptographicOperations.ZeroMemory(derived);
        }
    }
}
