namespace AstatRadon.Core.Tools;

public static class CerberusSandboxAvailability
{
    public const string ExecutableName = "WindowsSandbox.exe";

    public static bool IsAvailable(string systemDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(systemDirectory);
        var executable = Path.Combine(systemDirectory, ExecutableName);
        if (!File.Exists(executable)) return false;
        return (File.GetAttributes(executable) & FileAttributes.ReparsePoint) == 0;
    }
}
