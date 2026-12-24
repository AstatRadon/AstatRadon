using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Core.Diagnostics;

public static class ReportContentIntegrity
{
    public static bool Verify(string content, string? expectedSha256)
    {
        if (expectedSha256 is null || expectedSha256.Length != 64) return false;
        byte[] expected;
        try { expected = Convert.FromHexString(expectedSha256); }
        catch (FormatException) { return false; }
        var actual = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
