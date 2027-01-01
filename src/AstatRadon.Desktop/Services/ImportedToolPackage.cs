using System;

namespace AstatRadon.Desktop.Services;

public sealed record ImportedToolPackage(string Id, string Name, string Source, string FileName, int FileCount, DateTimeOffset AddedAt)
{
	public string? ArchiveSha256 { get; init; }
	public string FileCountText => $"Файлов: {FileCount}";
}
