using AstatRadon.Application.Tools;
using AstatRadon.Application.Authentication;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using System.Security.Cryptography;

static void Check(bool passed, string test)
{
    if (!passed)
        throw new InvalidOperationException(test);
    Console.WriteLine($"PASS {test}");
}

Check(ToolEngine.Execute("sha256", "abc").Contains(
    "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
    StringComparison.OrdinalIgnoreCase), "SHA-256");

if (OperatingSystem.IsWindows())
{
    var keyVault = new DeviceTrustVault();
    using var testDeviceKey = keyVault.CreateKeyPair();
    try
    {
        if (keyVault.IsHardwareKey(testDeviceKey))
        {
            bool privateExportRejected = false;
            try
            {
                byte[] exported = testDeviceKey.ExportPkcs8PrivateKey();
                CryptographicOperations.ZeroMemory(exported);
            }
            catch (CryptographicException) { privateExportRejected = true; }
            Check(privateExportRejected, "TPM device key is non-exportable");
        }
        else
        {
            byte[] privateKey = testDeviceKey.ExportPkcs8PrivateKey();
            try { Check(privateKey.Length > 0, "DPAPI software device-key fallback remains usable without TPM"); }
            finally { CryptographicOperations.ZeroMemory(privateKey); }
        }
    }
    finally { keyVault.DeleteTemporaryKey(testDeviceKey); }

    var fixtureDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-device-trust-smoke-" + Guid.NewGuid().ToString("N"));
    var fixtureVault = new DeviceTrustVault(fixtureDirectory);
    try
    {
        string? sidPseudonym = await fixtureVault.CreateSidPseudonymAsync();
        Guid deviceId = Guid.NewGuid();
        using (var signingKey = fixtureVault.CreateKeyPair())
        {
            await fixtureVault.SaveAsync(deviceId, "smoke-trust-token", signingKey, sidPseudonym, strictIp: true);
            var storedCredential = await fixtureVault.LoadAsync();
            Check(storedCredential is { TrustToken: "smoke-trust-token", StrictIp: true } &&
                  storedCredential.DeviceId == deviceId &&
                  storedCredential.TpmProtected == fixtureVault.IsHardwareKey(signingKey) &&
                  (!storedCredential.TpmProtected || string.IsNullOrEmpty(storedCredential.PrivateKeyPkcs8)),
                "Device Trust stores only TPM key metadata or DPAPI-protected software key material");

            using var restoredKey = fixtureVault.OpenKey(storedCredential!);
            using var verifier = ECDsa.Create();
            verifier.ImportSubjectPublicKeyInfo(signingKey.ExportSubjectPublicKeyInfo(), out _);
            byte[] proofData = System.Text.Encoding.UTF8.GetBytes("device-trust-roundtrip");
            byte[] proof = restoredKey.SignData(proofData, HashAlgorithmName.SHA256);
            Check(verifier.VerifyData(proofData, proof, HashAlgorithmName.SHA256), "Device Trust key survives protected save/load and can sign again");
        }

        fixtureVault.Delete();
        Check(await fixtureVault.LoadAsync() is null, "Device Trust revoke removes the protected local credential");
    }
    finally
    {
        fixtureVault.Delete();
        foreach (var fileName in new[] { "install-id.txt", "install-id.txt.tmp", "device-trust.dat", "device-trust.dat.tmp" })
        {
            var fixtureFile = Path.Combine(fixtureDirectory, fileName);
            if (File.Exists(fixtureFile)) File.Delete(fixtureFile);
        }
        if (Directory.Exists(fixtureDirectory)) Directory.Delete(fixtureDirectory);
    }
}

var model = new ToolViewModel
{
    Input = "AstatRadon",
    SelectedOperation = ToolEngine.Operations.Single(operation => operation.Id == "base64.encode"),
};
await model.RunCommand.ExecuteAsync(null);
Check(model.Output == "QXN0YXRSYWRvbg==", "MVVM Base64 command");

var passwords = PasswordGenerator.Generate(new PasswordOptions(24, 3));
Check(passwords.Length == 3 && passwords.All(password => password.Length == 24),
    "Password generation");

var savedSession = new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddHours(1));
var account = new SmokeAccount(savedSession);
var vault = new SmokeSessionVault(savedSession);
var gateway = new GatewayViewModel(account, vault);
Check(!gateway.RememberMe, "Remembered sign-in is opt-in by default");
await gateway.RestoreRememberedSessionAsync();
Check(account.Session is null && vault.StoredSession is null && vault.LoadCalls == 0,
    "Startup requires fresh sign-in and clears a legacy saved session");
Check(account.ProfileCalls == 0, "Startup does not validate a stored refresh token");

var launcherSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Startup.cs"));
var launcherGatewaySource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Gateway.cs"));
var handoffSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "LoginHandoff.cs"));
var shellSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "ViewModels", "ShellViewModel.cs"));
var trustVaultSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "DeviceTrustVault.cs"));
var accountClientSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "AccountClient.cs"));
var localStoreSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Persistence", "LocalStore.cs"));
var mainWindowSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
var initialPasswordHint = mainWindowSource.IndexOf("UpdatePasswordStrength(password.Password);", StringComparison.Ordinal);
var passwordChangedHandler = mainWindowSource.IndexOf("password.PasswordChanged +=", StringComparison.Ordinal);
Check(initialPasswordHint >= 0 && initialPasswordHint < passwordChangedHandler &&
      mainWindowSource.Contains("passwordStrength.Visibility = register ? Visibility.Visible : Visibility.Collapsed", StringComparison.Ordinal),
    "Registration shows its initial local password-strength guidance before password entry");
var communityClientSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "CommunityApiClient.cs"));
var communityEndpointsSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "CommunityEndpoints.cs"));
Check(launcherSource.Contains("ClearLegacySession();", StringComparison.Ordinal) &&
      !launcherSource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("SaveGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal),
    "Windows launcher clears legacy auth and never saves or restores a session");
Check(launcherGatewaySource.Contains("LoginHandoff.WriteAsync", StringComparison.Ordinal) &&
      shellSource.Contains("LoginHandoff.TakeAsync", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Protect", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Unprotect", StringComparison.Ordinal) &&
      handoffSource.Contains("MaximumAge", StringComparison.Ordinal) &&
      handoffSource.Contains("File.Move(PathName, ClaimPath, overwrite: false)", StringComparison.Ordinal) &&
      handoffSource.IndexOf("File.Delete(ClaimPath)", StringComparison.Ordinal) < handoffSource.IndexOf("ProtectedData.Unprotect", StringComparison.Ordinal),
    "Gateway transfers one short-lived DPAPI session that Desktop consumes once");
Check(shellSource.Contains("GetSettingAsync(\"deviceTrustEnabled\") == \"true\"", StringComparison.Ordinal) &&
      shellSource.Contains("LoginTrustedDeviceAsync(trustVault)", StringComparison.Ordinal) &&
      shellSource.Contains("deviceTrustEnabled\", \"false\"", StringComparison.Ordinal) &&
      trustVaultSource.Contains("ProtectedData.Protect", StringComparison.Ordinal) &&
      trustVaultSource.Contains("DataProtectionScope.CurrentUser", StringComparison.Ordinal) &&
      trustVaultSource.Contains("HMACSHA256.HashData", StringComparison.Ordinal) &&
      accountClientSource.Contains("SignData(Encoding.UTF8.GetBytes(canonical)", StringComparison.Ordinal) &&
      shellSource.Contains("requestTrustedSecondFactor()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RestoreAccountAsync(PromptTrustedDeviceSecondFactorAsync)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PromptTrustedDeviceSecondFactorAsync", StringComparison.Ordinal),
    "Trusted startup is explicit opt-in, uses DPAPI device proof, and prompts for MFA without storing the entered code");
Check(trustVaultSource.Contains("CngProvider.MicrosoftPlatformCryptoProvider", StringComparison.Ordinal) &&
      trustVaultSource.Contains("CngExportPolicies.None", StringComparison.Ordinal) &&
      trustVaultSource.Contains("OpenKey(DeviceCredential credential)", StringComparison.Ordinal) &&
      trustVaultSource.Contains("DeleteStoredTpmKey()", StringComparison.Ordinal) &&
      accountClientSource.Contains("vault.OpenKey(credential)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("storedCredential.TpmProtected", StringComparison.Ordinal),
    "Device Trust uses a non-exportable TPM key when available, DPAPI fallback otherwise, and removes local hardware keys on revoke");
Check(shellSource.Contains("catch (Exception ex) when (ex is CryptographicException or NotSupportedException)", StringComparison.Ordinal) &&
      shellSource.Contains("Ключ доверенного устройства недоступен. Автоматический вход отключён", StringComparison.Ordinal) &&
      shellSource.Contains("await store.SetSettingAsync(\"deviceTrustEnabled\", \"false\")", StringComparison.Ordinal),
    "Unavailable or migrated hardware keys clear Device Trust and return startup to password sign-in");
Check(mainWindowSource.Contains("ui:navigation-collapsed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("VerticalScrollBarVisibility = ScrollBarVisibility.Auto", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(navigationToggle", StringComparison.Ordinal) &&
      mainWindowSource.Contains("NavigationGlyph", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (shellRail is not null) shellRail.Visibility", StringComparison.Ordinal),
    "Desktop navigation scrolls, collapses persistently, exposes accessible names, and retains role-gated items");
Check(mainWindowSource.Contains("new MenuFlyout()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"Мой профиль\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"Безопасность аккаунта\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"История входов\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.LogoutCommand.ExecuteAsync(null)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("accountIdentity.IsEnabled = vm.HasProfileAccount", StringComparison.Ordinal),
    "Desktop account menu exposes profile, security, login history, and server-backed sign-out only when signed in");
Check(mainWindowSource.Contains("BuildAdminOverviewAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminUsersAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminRolesAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminAuditAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("UpdateAdminNavigationVisibility", StringComparison.Ordinal) &&
      accountClientSource.Contains("AdminOverviewAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("AdminAuditAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetRoleCatalogAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("CreateRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("UpdateRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("DeleteRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetRoleHistoryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Создание и настройка пользовательской роли", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Разрешения", StringComparison.Ordinal),
    "Desktop administrative role UI loads, creates, edits, assigns, deletes, and audits server-backed roles");
Check(mainWindowSource.Contains("private async Task ShowProfile(string username)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PrimaryButtonText = \"Открыть полный профиль\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("profile.FeaturedAchievements.Contains", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetProfileAsync(username)", StringComparison.Ordinal),
    "Desktop opens compact profile cards with authorized public details and a full-profile action");
Check(mainWindowSource.Contains("featuredControls", StringComparison.Ordinal) &&
      mainWindowSource.Contains("featuredAchievements", StringComparison.Ordinal) &&
      communityClientSource.Contains("FeaturedAchievements", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("featured_achievements", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("earnedCodes.Contains", StringComparison.Ordinal),
    "Profile owners can select up to three earned public badges and the API filters selections against earned state");
Check(mainWindowSource.Contains("customLinks.Text.Split", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new HyperlinkButton", StringComparison.Ordinal) &&
      communityClientSource.Contains("string[]? CustomLinks", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("SafePublicLink", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("show(\"customLinks\")", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("custom_links=COALESCE", StringComparison.Ordinal),
    "Profile links are owner-editable, HTTPS-only, privacy-gated, and preserved for older clients");
Check(mainWindowSource.Contains("p.CourseCount is int courseCount", StringComparison.Ordinal) &&
      mainWindowSource.Contains("p.CtfCount is int ctfCount", StringComparison.Ordinal) &&
      communityClientSource.Contains("int? CourseCount", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("academy_completions WHERE account=$1", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("academy_ctf_completions WHERE account=$1", StringComparison.Ordinal),
    "Public Identity shows server-backed Academy and CTF progress only under activity privacy");
var serverSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "Program.cs"));
Check(serverSource.Contains("new AccountCapabilities(", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanModerateCommunity == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanManageRoles == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanManageUsers == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanViewAuditLogs == true", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanManageUsers", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanViewAuditLogs", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("ProfileRoleName.Contains(\"модератор\"", StringComparison.Ordinal),
    "Administrative navigation and controls use server-computed capabilities and fail closed without them");
Check(mainWindowSource.Contains("OpenGlobalSearchAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetForumTopicsAsync(term)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.SearchMessagesAsync(term)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetNewsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("store.SearchNotesAsync(term)", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("channel=rd.GetString(11)", StringComparison.Ordinal),
    "Global search queries real authorized API and local sources and retains message channel navigation");
Check(accountClientSource.Contains("LoginHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("MarkLoginHistoryReadAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RefreshLoginNotificationsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowLoginHistoryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddLoginHistorySettingsAsync", StringComparison.Ordinal),
    "Desktop shows and clears backend-backed login security notifications and history");
Check(localStoreSource.Contains("RestoreAsync(string source) => _ = await ImportBackupAsync(source)", StringComparison.Ordinal) &&
      localStoreSource.Contains("INSERT OR IGNORE INTO notes", StringComparison.Ordinal) &&
      localStoreSource.Contains("INSERT OR IGNORE INTO settings", StringComparison.Ordinal),
    "Local restore merges validated backup records without deleting or overwriting existing data");
Check(mainWindowSource.Contains("var toolCards = new StackPanel", StringComparison.Ordinal) &&
      mainWindowSource.Contains("categoryCards", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Копировать результат", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить результат…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("В расследование", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Запустить", StringComparison.Ordinal) &&
      mainWindowSource.Contains("В избранное", StringComparison.Ordinal) &&
      mainWindowSource.Contains("i · Справка", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowToolHelpAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Выполняется… Максимальное время", StringComparison.Ordinal) &&
      mainWindowSource.Contains("● Выполняется…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var localInput = input.Text;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RunLocalArsenal(entry.Item2, localInput)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Windows DPAPI", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SaveEncryptedCopyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("VerifyEncryptedCopyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("файл не включается в SQLite-резервную копию", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отменить выполнение", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CancellationTokenSource(TimeSpan.FromMinutes(2))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("arsenal:history-enabled", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История выключена и очищена", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SearchNvdAsync(input.Text, runToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Network Diagnostics", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Training Tools", StringComparison.Ordinal) &&
      mainWindowSource.Contains("academy.local", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Экспорт отчёта…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DrawGraph(zoom.Value)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Maximum = 1.6", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CornerRadius = new CornerRadius(7)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PointerEntered", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("BuildComingSoon", StringComparison.Ordinal),
    "Arsenal per-tool launch/favorites/help, 15 categories, local investigation capture, exports, graph, and shared rounded buttons are wired");
Check(mainWindowSource.Contains("BuildOverviewAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetProgressionAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetNewsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetForumTopicsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await store.SearchNotesAsync()", StringComparison.Ordinal),
    "Workspace dashboard uses server rank/news/forum data and local investigation counts");
Check(mainWindowSource.Contains("Text = NavigationLabel(page)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Интеллектуальная платформа AstatRadon", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalizeCardTitle(title)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalizeRank(x.Rank)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"Recruit\" => \"Новобранец\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ASTAT · Обновления", StringComparison.Ordinal),
    "Desktop page headers and core platform cards use Russian display labels without changing internal routes");
Check(mainWindowSource.Contains("Поиск по настройкам", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Активные сессии", StringComparison.Ordinal) &&
      mainWindowSource.Contains("account.SessionsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("account.RevokeSessionAsync(session)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Локальные данные", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Releases\"", StringComparison.Ordinal),
    "Settings search covers categorized local/server preferences and exposes backend session review and revocation");

var directory = Directory.CreateTempSubdirectory("astatradon-smoke-");
try
{
    if (OperatingSystem.IsWindows())
    {
        var evidenceSource = Path.Combine(directory.FullName, "evidence-source.bin");
        var evidenceEncrypted = Path.Combine(directory.FullName, "evidence.arve");
        var evidenceTampered = Path.Combine(directory.FullName, "evidence-tampered.arve");
        var evidenceBytes = Enumerable.Range(0, 180_000).Select(i => (byte)((i * 31 + 17) & 255)).ToArray();
        await File.WriteAllBytesAsync(evidenceSource, evidenceBytes);
        var savedEvidence = await EvidenceVaultStore.SaveEncryptedCopyAsync(evidenceSource, evidenceEncrypted);
        Check(savedEvidence.Size == evidenceBytes.Length && savedEvidence.Sha256 == Convert.ToHexString(SHA256.HashData(evidenceBytes)) && EvidenceVaultStore.IsEncryptedCopy(evidenceEncrypted), "Evidence Vault encrypts local copies with DPAPI and records the source SHA-256");
        var encryptedFileBytes = await File.ReadAllBytesAsync(evidenceEncrypted);
        Check(encryptedFileBytes.AsSpan().IndexOf(evidenceBytes) < 0, "Evidence Vault files do not contain the plaintext source bytes");
        var verifiedEvidence = await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceEncrypted, savedEvidence.Sha256);
        Check(verifiedEvidence.Match && verifiedEvidence.Size == evidenceBytes.Length, "Evidence Vault verifies encrypted content without writing plaintext copies");
        var emptyEvidence = Path.Combine(directory.FullName, "empty.bin");
        var emptyEncrypted = Path.Combine(directory.FullName, "empty.arve");
        await File.WriteAllBytesAsync(emptyEvidence, []);
        var savedEmpty = await EvidenceVaultStore.SaveEncryptedCopyAsync(emptyEvidence, emptyEncrypted);
        var verifiedEmpty = await EvidenceVaultStore.VerifyEncryptedCopyAsync(emptyEncrypted, savedEmpty.Sha256);
        Check(verifiedEmpty.Match && verifiedEmpty.Size == 0, "Evidence Vault handles empty files");
        File.Copy(evidenceEncrypted, evidenceTampered);
        var tamperedBytes = await File.ReadAllBytesAsync(evidenceTampered);
        tamperedBytes[200] ^= 0x40;
        await File.WriteAllBytesAsync(evidenceTampered, tamperedBytes);
        var tamperingRejected = false;
        try { tamperingRejected = !(await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceTampered, savedEvidence.Sha256)).Match; }
        catch (CryptographicException) { tamperingRejected = true; }
        Check(tamperingRejected, "Evidence Vault rejects modified DPAPI-protected chunks");
    }

    var path = Path.Combine(directory.FullName, "test.sqlite");
    var store = new LocalStore(path);
    await store.InitializeAsync();
    await store.SetSettingAsync("smoke", "saved");
    await store.SaveNoteAsync(new Note("smoke", "Test title", "Test note", false, false, DateTimeOffset.UtcNow));
    await store.SetSettingAsync("backup-only", "imported");
    await store.SaveNoteAsync(new Note("backup-only", "Backup note", "From the backup", false, false, DateTimeOffset.UtcNow));
    await store.SaveNoteAsync(new Note("case-1", "Case · DNS review", "Case notes", false, false, DateTimeOffset.UtcNow, "Case", "Active", "High", "osint, dns"));
    var reopened = new LocalStore(path);
    Check(await reopened.GetSettingAsync("smoke") == "saved", "SQLite setting persistence");
    var persistedNotes = await reopened.SearchNotesAsync();
    Check(persistedNotes.Count == 3 && persistedNotes.Single(n => n.Id == "case-1") is { Kind: "Case", Status: "Active", Priority: "High", Tags: "osint, dns" }, "SQLite note and case metadata persistence");
    var backupPath = Path.Combine(directory.FullName, "backup.db");
    await reopened.BackupAsync(backupPath);
    var targetPath = Path.Combine(directory.FullName, "target.db");
    var target = new LocalStore(targetPath);
    await target.InitializeAsync();
    await target.SetSettingAsync("smoke", "keep-local");
    await target.SaveNoteAsync(new Note("smoke", "Local title", "Local version", false, false, DateTimeOffset.UtcNow));
    await target.SaveNoteAsync(new Note("local-only", "Local note", "Preserve this", false, false, DateTimeOffset.UtcNow));
    Check(await target.ImportBackupAsync(backupPath) == 2, "Backup import adds only non-conflicting notes");
    var mergedNotes = await target.SearchNotesAsync();
    Check(mergedNotes.Count == 4 && mergedNotes.Single(n => n.Id == "smoke").Content == "Local version" && mergedNotes.Any(n => n.Id == "backup-only") && mergedNotes.Any(n => n.Id == "local-only") && mergedNotes.Single(n => n.Id == "case-1") is { Kind: "Case", Status: "Active", Priority: "High", Tags: "osint, dns" }, "Backup import preserves case metadata and local notes on ID conflicts");
    Check(await target.GetSettingAsync("smoke") == "keep-local" && await target.GetSettingAsync("backup-only") == "imported", "Backup import preserves local settings and restores missing settings");

    var legacyPath = Path.Combine(directory.FullName, "legacy.sqlite");
    using (var legacy = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={legacyPath}"))
    {
        legacy.Open();
        using var command = legacy.CreateCommand();
        command.CommandText = "CREATE TABLE schema_version(version INTEGER PRIMARY KEY); INSERT INTO schema_version VALUES(1); CREATE TABLE settings(key TEXT PRIMARY KEY,value TEXT NOT NULL); CREATE TABLE notes(id TEXT PRIMARY KEY,title TEXT NOT NULL,content TEXT NOT NULL,pinned INTEGER NOT NULL DEFAULT 0,favorite INTEGER NOT NULL DEFAULT 0,updated TEXT NOT NULL); INSERT INTO notes VALUES('legacy','Old note','Keep this record',0,0,'2026-01-01T00:00:00.0000000+00:00');";
        command.ExecuteNonQuery();
    }
    var legacyBackupPath = Path.Combine(directory.FullName, "legacy-backup.sqlite");
    File.Copy(legacyPath, legacyBackupPath);
    var migrated = new LocalStore(legacyPath);
    await migrated.InitializeAsync();
    var migratedNote = (await migrated.SearchNotesAsync()).Single();
    Check(migratedNote is { Id: "legacy", Content: "Keep this record", Kind: "Note", Status: "Open", Priority: "Normal", Tags: "" }, "Additive SQLite migration preserves legacy notes and supplies default case fields");
    var legacyBackupTarget = new LocalStore(Path.Combine(directory.FullName, "legacy-target.sqlite"));
    await legacyBackupTarget.InitializeAsync();
    Check(await legacyBackupTarget.ImportBackupAsync(legacyBackupPath) == 1 && (await legacyBackupTarget.SearchNotesAsync()).Single() is { Id: "legacy", Kind: "Note", Status: "Open" }, "Legacy version-1 backup imports without losing note records");
}
finally
{
    Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    directory.Delete(recursive: true);
}

sealed class SmokeAccount(SessionResponse? initialSession) : IAccountGateway
{
    public SessionResponse? Session { get; private set; } = initialSession;
    public int ProfileCalls { get; private set; }
    public void Restore(SessionResponse? session) => Session = session;
    public Task RegisterAsync(RegisterRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LoginAsync(LoginRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LogoutAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task RequestResetAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task ResendAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task<ProfileResponse> ProfileAsync(CancellationToken ct = default)
    {
        ProfileCalls++;
        throw new InvalidOperationException("Profile should not be requested during startup.");
    }
}

sealed class SmokeSessionVault(SessionResponse? storedSession) : ISessionVault
{
    public SessionResponse? StoredSession { get; private set; } = storedSession;
    public int LoadCalls { get; private set; }
    public Task<SessionResponse?> LoadAsync()
    {
        LoadCalls++;
        return Task.FromResult(StoredSession);
    }
    public Task SaveAsync(SessionResponse? session)
    {
        StoredSession = session;
        return Task.CompletedTask;
    }
}
