namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Resolves the per-user storage root, with an explicit QA-only profile override.</summary>
public static class AppDataDirectory
{
    private const string QaProfileSwitch = "--qa-profile";
    private const string QaProfileFolder = "QAProfiles";

    public static string Resolve(IEnumerable<string>? arguments = null)
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");
        var profile = GetQaProfileName(arguments);
        return profile is null ? root : Path.Combine(root, QaProfileFolder, profile);
    }

    public static string? GetQaProfileName(IEnumerable<string>? arguments = null)
    {
        var values = (arguments ?? Environment.GetCommandLineArgs().Skip(1)).ToArray();
        string? profile = null;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            if (value.StartsWith(QaProfileSwitch + "=", StringComparison.Ordinal))
            {
                if (profile is not null) throw new ArgumentException("Specify --qa-profile only once.", nameof(arguments));
                profile = value[(QaProfileSwitch.Length + 1)..];
            }
            else if (string.Equals(value, QaProfileSwitch, StringComparison.Ordinal))
            {
                if (profile is not null) throw new ArgumentException("Specify --qa-profile only once.", nameof(arguments));
                if (++index >= values.Length || values[index].StartsWith("--", StringComparison.Ordinal))
                    throw new ArgumentException("--qa-profile requires a profile name.", nameof(arguments));
                profile = values[index];
            }
        }

        if (profile is null) return null;
        if (profile.Length is < 1 or > 64 || !IsAsciiAlphaNumeric(profile[0]) ||
            profile.Any(character => !IsAsciiAlphaNumeric(character) && character is not '-' and not '_' and not '.'))
            throw new ArgumentException("QA profile names must start with an ASCII letter or digit and contain only letters, digits, '.', '_' or '-'.", nameof(arguments));
        return profile;
    }

    private static bool IsAsciiAlphaNumeric(char value) =>
        value is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9';
}
