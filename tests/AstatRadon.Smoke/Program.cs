using AstatRadon.Application.Tools;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Persistence;

static void Check(bool passed, string test)
{
    if (!passed)
        throw new InvalidOperationException(test);
    Console.WriteLine($"PASS {test}");
}

var desktopSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
Check(desktopSource.Contains("Prompt(\"Официальный email поддержки\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"Официальный URL GitHub\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"URL официального сайта\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"Название платформы\"", StringComparison.Ordinal) &&
      !desktopSource.Contains("Prompt(\"Support email\"", StringComparison.Ordinal),
    "Owner platform-contact prompts are Russian");

Check(ToolEngine.Execute("sha256", "abc").Contains(
    "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
    StringComparison.OrdinalIgnoreCase), "SHA-256");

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

var directory = Directory.CreateTempSubdirectory("astatradon-smoke-");
try
{
    var path = Path.Combine(directory.FullName, "test.sqlite");
    var store = new LocalStore(path);
    await store.InitializeAsync();
    await store.SetSettingAsync("smoke", "saved");
    await store.SaveNoteAsync(new Note("smoke", "Test title", "Test note", false, false, DateTimeOffset.UtcNow));
    var reopened = new LocalStore(path);
    Check(await reopened.GetSettingAsync("smoke") == "saved", "SQLite setting persistence");
    Check((await reopened.SearchNotesAsync()).Single().Content == "Test note", "SQLite note persistence");
}
finally
{
    Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    directory.Delete(recursive: true);
}
