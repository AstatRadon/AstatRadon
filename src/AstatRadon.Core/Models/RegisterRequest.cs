namespace AstatRadon.Core.Models;

public static class LegalDocumentVersions
{
    public const string Terms = "2026-12-14-draft-1";
    public const string Privacy = "2026-12-14-draft-1";
}

public sealed record RegisterRequest(
    string UserName,
    string Email,
    string Password,
    bool AcceptedTerms,
    bool AcceptedPrivacy,
    string TermsVersion,
    string PrivacyVersion);
