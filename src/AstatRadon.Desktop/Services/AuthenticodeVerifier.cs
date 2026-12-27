using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace AstatRadon.Desktop.Services;

internal sealed record AuthenticodeVerificationResult(bool Trusted, int StatusCode, string Summary);

/// <summary>Verifies Windows Authenticode using the Windows trust provider without UI or network retrieval.</summary>
internal static class AuthenticodeVerifier
{
    private static readonly Guid GenericVerifyV2 = new("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
    private const uint UiNone = 2;
    private const uint ChoiceFile = 1;
    private const uint StateVerify = 1;
    private const uint StateClose = 2;
    private const uint CacheOnlyUrlRetrieval = 0x00001000;
    private const uint DisableMd2Md4 = 0x00002000;
    private const int NoSignature = unchecked((int)0x800B0100);
    private const int SubjectFormUnknown = unchecked((int)0x800B0003);
    private const int BadDigest = unchecked((int)0x80096010);
    private const int UntrustedRoot = unchecked((int)0x800B0109);
    private const int CertificateExpired = unchecked((int)0x800B0101);
    private const int ExplicitDistrust = unchecked((int)0x800B0111);

    public static AuthenticodeVerificationResult Verify(string path, SafeFileHandle fileHandle)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(fileHandle);
        if (fileHandle.IsInvalid || fileHandle.IsClosed)
            throw new ArgumentException("The selected file handle is unavailable.", nameof(fileHandle));

        var pathPointer = Marshal.StringToHGlobalUni(Path.GetFullPath(path));
        var fileInfoPointer = IntPtr.Zero;
        try
        {
            var fileInfo = new WinTrustFileInfo
            {
                Size = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
                FilePath = pathPointer,
                FileHandle = fileHandle.DangerousGetHandle()
            };
            fileInfoPointer = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
            Marshal.StructureToPtr(fileInfo, fileInfoPointer, false);

            var trustData = new WinTrustData
            {
                Size = (uint)Marshal.SizeOf<WinTrustData>(),
                UiChoice = UiNone,
                RevocationChecks = 0,
                UnionChoice = ChoiceFile,
                FileInfo = fileInfoPointer,
                StateAction = StateVerify,
                ProviderFlags = CacheOnlyUrlRetrieval | DisableMd2Md4
            };

            int status;
            var action = GenericVerifyV2;
            try
            {
                status = WinVerifyTrust(IntPtr.Zero, ref action, ref trustData);
            }
            finally
            {
                trustData.StateAction = StateClose;
                _ = WinVerifyTrust(IntPtr.Zero, ref action, ref trustData);
            }

            return status switch
            {
                0 => new(true, status, "Authenticode: подпись подтверждена политикой Windows и локально доступной цепочкой доверия. Статус отзыва сертификата не проверялся."),
                NoSignature => new(false, status, "Authenticode: встроенная подпись не обнаружена. Проверка не выполняла сетевой поиск сертификатов."),
                SubjectFormUnknown => new(false, status, "Authenticode: Windows не распознала выбранный файл как поддерживаемый подписываемый объект."),
                BadDigest => new(false, status, "Authenticode: хеш подписанного файла не совпадает; содержимое могло измениться."),
                UntrustedRoot => new(false, status, "Authenticode: цепочка сертификата не ведёт к доверенному корню Windows."),
                CertificateExpired => new(false, status, "Authenticode: сертификат подписи истёк или ещё не действителен."),
                ExplicitDistrust => new(false, status, "Authenticode: подпись явно отклонена политикой Windows."),
                _ => new(false, status, $"Authenticode: проверка не подтверждена Windows (0x{unchecked((uint)status):X8}).")
            };
        }
        finally
        {
            if (fileInfoPointer != IntPtr.Zero) Marshal.FreeHGlobal(fileInfoPointer);
            Marshal.FreeHGlobal(pathPointer);
        }
    }

    [DllImport("wintrust.dll", ExactSpelling = true, SetLastError = false)]
    private static extern int WinVerifyTrust(IntPtr window, ref Guid action, ref WinTrustData trustData);

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustFileInfo
    {
        public uint Size;
        public IntPtr FilePath;
        public IntPtr FileHandle;
        public IntPtr KnownSubject;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustData
    {
        public uint Size;
        public IntPtr PolicyCallbackData;
        public IntPtr SipClientData;
        public uint UiChoice;
        public uint RevocationChecks;
        public uint UnionChoice;
        public IntPtr FileInfo;
        public uint StateAction;
        public IntPtr StateData;
        public IntPtr UrlReference;
        public uint ProviderFlags;
        public uint UiContext;
        public IntPtr SignatureSettings;
    }
}
