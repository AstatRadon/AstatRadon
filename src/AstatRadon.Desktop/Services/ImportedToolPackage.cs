using System;

namespace AstatRadon.Desktop.Services;

public sealed record ImportedToolPackage(string Id, string Name, string Source, string FileName, int FileCount, DateTimeOffset AddedAt)
{
	public string? ArchiveSha256 { get; init; }
	public string IntegrityText => ArchiveSha256 is { Length: 64 } hash
		? $"SHA-256 · {hash}"
		: "SHA-256 отсутствует · требуется повторный импорт";
	public string FileCountText => $"Файлов: {FileCount}";
}
