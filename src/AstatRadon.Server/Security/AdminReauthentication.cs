using System.Security.Cryptography;
using System.Text;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.Identity;
using Npgsql;

namespace AstatRadon.Server;

internal enum AdminReauthenticationOutcome
{
    Verified,
    InvalidCredentials,
    TotpRequired,
    Unavailable
}

internal static class AdminReauthentication
{
    public static IResult? FailureResult(AdminReauthenticationOutcome outcome) => outcome switch
    {
        AdminReauthenticationOutcome.Verified => null,
        AdminReauthenticationOutcome.TotpRequired => Results.Json(new { code = "totp_required", message = "Введите код двухфакторной аутентификации для подтверждения критического изменения." }, statusCode: StatusCodes.Status401Unauthorized),
        AdminReauthenticationOutcome.Unavailable => Results.StatusCode(StatusCodes.Status503ServiceUnavailable),
        _ => Results.Unauthorized()
    };

    public static async Task<AdminReauthenticationOutcome> VerifyAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        Guid accountId,
        string? password,
        string? totpCode,
        IPasswordHasher<string> passwordHasher,
        string? totpEncryptionKey,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length > 256)
            return AdminReauthenticationOutcome.InvalidCredentials;

        string email;
        string passwordHash;
        await using (var account = new NpgsqlCommand("SELECT email,password_hash FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL FOR UPDATE", connection, transaction))
        {
            account.Parameters.AddWithValue(accountId);
            await using var reader = await account.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return AdminReauthenticationOutcome.InvalidCredentials;
            email = reader.GetString(0);
            passwordHash = reader.GetString(1);
        }

        if (passwordHasher.VerifyHashedPassword(email, passwordHash, password) == PasswordVerificationResult.Failed)
            return AdminReauthenticationOutcome.InvalidCredentials;

        byte[]? protectedSecret;
        await using (var mfa = new NpgsqlCommand("SELECT secret FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL FOR UPDATE", connection, transaction))
        {
            mfa.Parameters.AddWithValue(accountId);
            var value = await mfa.ExecuteScalarAsync(ct);
            protectedSecret = value as byte[];
        }

        if (protectedSecret is null) return AdminReauthenticationOutcome.Verified;
        if (string.IsNullOrWhiteSpace(totpCode)) return AdminReauthenticationOutcome.TotpRequired;
        if (totpCode.Length > 64) return AdminReauthenticationOutcome.InvalidCredentials;
        if (string.IsNullOrWhiteSpace(totpEncryptionKey)) return AdminReauthenticationOutcome.Unavailable;

        byte[] secret;
        try { secret = TotpService.Unprotect(protectedSecret, totpEncryptionKey); }
        catch (Exception ex) when (ex is InvalidOperationException or CryptographicException)
        { return AdminReauthenticationOutcome.Unavailable; }

        var step = TotpService.FindMatchingStep(secret, totpCode, DateTimeOffset.UtcNow);
        if (step is long validStep)
        {
            await using var consume = new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND (last_totp_step IS NULL OR last_totp_step<$1)", connection, transaction);
            consume.Parameters.AddWithValue(validStep);
            consume.Parameters.AddWithValue(accountId);
            return await consume.ExecuteNonQueryAsync(ct) == 1
                ? AdminReauthenticationOutcome.Verified
                : AdminReauthenticationOutcome.InvalidCredentials;
        }

        var recovery = NormalizeRecoveryCode(totpCode);
        if (recovery is null) return AdminReauthenticationOutcome.InvalidCredentials;
        await using var consumeRecovery = new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2", connection, transaction);
        consumeRecovery.Parameters.AddWithValue(accountId);
        consumeRecovery.Parameters.AddWithValue(SHA256.HashData(Encoding.UTF8.GetBytes(recovery)));
        return await consumeRecovery.ExecuteNonQueryAsync(ct) == 1
            ? AdminReauthenticationOutcome.Verified
            : AdminReauthenticationOutcome.InvalidCredentials;
    }

    private static string? NormalizeRecoveryCode(string? code)
    {
        if (code is null) return null;
        var normalized = code.Trim().Replace("-", "", StringComparison.Ordinal).Replace(" ", "", StringComparison.Ordinal).ToUpperInvariant();
        return normalized.Length == 32 && normalized.All(Uri.IsHexDigit) ? normalized : null;
    }
}
