using System.Buffers.Binary;
using System.Text;

namespace AstatRadon.Core.Models;

public sealed record BinaryArtifactReport(
    string Format,
    string Architecture,
    IReadOnlyList<string> Sections,
    IReadOnlyList<string> Imports,
    IReadOnlyList<string> PrintableStrings,
    string SignatureInfo,
    string? ParseNote = null,
    IReadOnlyList<string>? Metadata = null);

/// <summary>Bounded, read-only header inspection for user-selected PE and ELF files.</summary>
public static class BinaryArtifactInspector
{
    private const int MaximumSections = 96;
    private const int MaximumImports = 128;
    private const int MaximumPrintableStrings = 40;
    private const int MaximumNameBytes = 256;

    public static BinaryArtifactReport? Inspect(ReadOnlySpan<byte> data)
    {
        if (data.StartsWith("MZ"u8)) return InspectPe(data);
        if (data.StartsWith(new byte[] { 0x7f, (byte)'E', (byte)'L', (byte)'F' })) return InspectElf(data);
        return null;
    }

    private static BinaryArtifactReport InspectPe(ReadOnlySpan<byte> data)
    {
        var strings = ExtractStrings(data);
        if (data.Length < 64) return Invalid("PE", "Не хватает данных для DOS-заголовка.", strings);
        var peOffset = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(0x3c, 4));
        if (!TryRange(data.Length, peOffset, 24, out var coffOffset) || !data.Slice(coffOffset, 4).SequenceEqual("PE\0\0"u8))
            return Invalid("PE", "Сигнатура PE или смещение заголовка некорректны.", strings);

        var machine = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(coffOffset + 4, 2));
        var sectionCount = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(coffOffset + 6, 2));
        var timestamp = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(coffOffset + 8, 4));
        var characteristics = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(coffOffset + 22, 2));
        var optionalSize = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(coffOffset + 20, 2));
        var optionalOffset = coffOffset + 24;
        if (sectionCount > MaximumSections || optionalSize < 2 || !TryRange(data.Length, (ulong)optionalOffset, optionalSize, out _))
            return Invalid("PE", "Размер заголовка или число секций вне поддерживаемых границ.", strings);

        var magic = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(optionalOffset, 2));
        var directoriesOffset = magic switch { 0x10b => optionalOffset + 96, 0x20b => optionalOffset + 112, _ => -1 };
        if (directoriesOffset < 0 || directoriesOffset > optionalOffset + optionalSize)
            return Invalid("PE", "Неизвестный формат optional header.", strings);
        var architecture = machine switch { 0x014c => "x86", 0x8664 => "x64", 0xaa64 => "ARM64", 0x01c4 => "ARM", _ => $"неизвестно (0x{machine:X4})" };
        var timestampLabel = timestamp == 0 ? "не задан" : DateTimeOffset.FromUnixTimeSeconds(timestamp).ToString("u");
        var imageKind = (characteristics & 0x2000) != 0 ? "DLL" : "исполняемый образ";
        var metadata = new List<string>
        {
            "COFF timestamp: " + timestampLabel,
            $"Тип файла: {imageKind} · характеристики 0x{characteristics:X4}"
        };
        if (optionalSize >= 70)
        {
            var subsystem = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(optionalOffset + 68, 2));
            metadata.Add("Subsystem: " + (subsystem switch { 1 => "Native", 2 => "Windows GUI", 3 => "Windows CUI", 7 => "POSIX CUI", 9 => "Windows CE GUI", 10 => "EFI application", 11 => "EFI boot service", 12 => "EFI runtime", 14 => "Xbox", _ => $"неизвестно ({subsystem})" }));
        }
        var entryRva = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(optionalOffset + 16, 4));
        metadata.Add($"Точка входа RVA: 0x{entryRva:X8}");
        var sectionTableOffset = optionalOffset + optionalSize;
        var sectionBytes = (ulong)sectionCount * 40;
        if (!TryRange(data.Length, (ulong)sectionTableOffset, sectionBytes, out _))
            return Invalid("PE", "Таблица секций выходит за границы файла.", strings);

        var sections = new List<string>(sectionCount);
        var sectionMap = new List<PeSection>(sectionCount);
        ulong entropyBytesRemaining = 32UL * 1024 * 1024;
        for (var index = 0; index < sectionCount; index++)
        {
            var offset = sectionTableOffset + index * 40;
            var name = ReadAsciiZ(data.Slice(offset, 8), 8);
            var virtualSize = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 8, 4));
            var virtualAddress = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 12, 4));
            var rawSize = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 16, 4));
            var rawOffset = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 20, 4));
            if (rawSize > 0 && !TryRange(data.Length, rawOffset, rawSize, out _))
                return Invalid("PE", $"Секция {name} указывает за границы файла.", strings);
            var characteristicsFlags = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 36, 4));
            double? entropy = null;
            if (rawSize > 0 && rawSize <= entropyBytesRemaining)
            {
                entropy = ShannonEntropy(data.Slice((int)rawOffset, (int)rawSize));
                entropyBytesRemaining -= rawSize;
            }
            var entropyLabel = entropy?.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) ?? "—";
            sections.Add($"{name} · raw {rawSize:N0} B · RVA 0x{virtualAddress:X8} · H {entropyLabel} · {Permissions((characteristicsFlags & 0x40000000) != 0, (characteristicsFlags & 0x80000000) != 0, (characteristicsFlags & 0x20000000) != 0)}");
            sectionMap.Add(new(virtualAddress, virtualSize, rawOffset, rawSize));
        }

        if (entryRva == 0) metadata.Add("Точка входа не задана.");
        else
        {
            var containing = sectionMap.Where(section => entryRva >= section.VirtualAddress &&
                (ulong)entryRva - section.VirtualAddress < Math.Max(section.VirtualSize, section.RawSize)).ToArray();
            if (containing.Length != 1) metadata.Add("Точка входа вне однозначно определяемой секции.");
            else
            {
                var section = containing[0];
                var fileBacked = (ulong)entryRva - section.VirtualAddress < section.RawSize;
                metadata.Add(fileBacked ? "Точка входа находится в файловых данных секции." : "Точка входа находится в виртуальной части секции.");
            }
        }

        var imports = new List<string>();
        var signatureInfo = "Таблица сертификата Authenticode не найдена; доверенность не проверялась.";
        var directoryCountOffset = magic == 0x10b ? optionalOffset + 92 : optionalOffset + 108;
        if (directoryCountOffset + 4 <= optionalOffset + optionalSize && directoriesOffset + 5 * 8 <= optionalOffset + optionalSize)
        {
            var directoryCount = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(directoryCountOffset, 4));
            if (directoryCount > 1)
            {
                var importRva = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(directoriesOffset + 8, 4));
                var importSize = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(directoriesOffset + 12, 4));
                if (importRva != 0 && importSize >= 20 && TryRvaToOffset(sectionMap, importRva, data.Length, out var importOffset))
                {
                    var descriptorLimit = (int)Math.Min(Math.Min(importSize / 20, MaximumImports), (uint)((data.Length - importOffset) / 20));
                    for (var descriptor = 0; descriptor < descriptorLimit; descriptor++)
                    {
                        var current = importOffset + descriptor * 20;
                        var nameRva = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(current + 12, 4));
                        if (nameRva == 0) break;
                        if (TryRvaToOffset(sectionMap, nameRva, data.Length, out var nameOffset))
                        {
                            var name = ReadAsciiZ(data[nameOffset..], MaximumNameBytes);
                            if (name.Length > 0) imports.Add(name);
                        }
                    }
                }
            }
            if (directoryCount > 4)
            {
                // PE certificate-table directory uses a file offset, not an RVA.
                var certificateOffset = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(directoriesOffset + 4 * 8, 4));
                var certificateSize = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(directoriesOffset + 4 * 8 + 4, 4));
                if (certificateOffset != 0 && certificateSize > 0)
                    signatureInfo = TryRange(data.Length, certificateOffset, certificateSize, out _)
                        ? "Таблица сертификата Authenticode присутствует; подпись и цепочка доверия не проверялись."
                        : "Обнаружено некорректное смещение таблицы сертификата; подпись не проверялась.";
            }
        }
        return new("PE", architecture, sections, imports, strings, signatureInfo, Metadata: metadata);
    }

    private static BinaryArtifactReport InspectElf(ReadOnlySpan<byte> data)
    {
        var strings = ExtractStrings(data);
        if (data.Length < 52) return Invalid("ELF", "Не хватает данных для ELF-заголовка.", strings);
        var is64 = data[4] switch { 1 => false, 2 => true, _ => (bool?)null };
        var littleEndian = data[5] == 1;
        if (is64 is null || (!littleEndian && data[5] != 2)) return Invalid("ELF", "Класс или порядок байтов ELF не поддерживается.", strings);
        var is64Bit = is64.Value;
        if (data.Length < (is64Bit ? 64 : 52)) return Invalid("ELF", "Не хватает данных для ELF-заголовка выбранного класса.", strings);
        var machine = ReadU16(data, 18, littleEndian);
        var objectType = ReadU16(data, 16, littleEndian);
        var entryPoint = is64.Value ? ReadU64(data, 24, littleEndian) : ReadU32(data, 24, littleEndian);
        var architecture = machine switch { 3 => "x86", 62 => "x64", 40 => "ARM", 183 => "ARM64", 8 => "MIPS", 243 => "RISC-V", _ => $"неизвестно ({machine})" };
        var metadata = new List<string> { $"Тип: {ElfType(objectType)}", $"Entry point: 0x{entryPoint:X}" };
        ulong programOffset = is64Bit ? ReadU64(data, 32, littleEndian) : ReadU32(data, 28, littleEndian);
        var programSize = ReadU16(data, is64Bit ? 54 : 42, littleEndian);
        var programCount = ReadU16(data, is64Bit ? 56 : 44, littleEndian);
        if (programCount > 128 || (programCount > 0 && (programSize < (is64Bit ? 56 : 32) ||
            !TryRange(data.Length, programOffset, (ulong)programSize * programCount, out _))))
            return Invalid("ELF", "Таблица программных заголовков некорректна или превышает лимит.", strings);
        int entryMatches = 0;
        for (int index = 0; index < programCount; index++)
        {
            int offset = checked((int)(programOffset + (ulong)index * programSize));
            if (ReadU32(data, offset, littleEndian) != 1) continue;
            uint flags = ReadU32(data, offset + (is64Bit ? 4 : 24), littleEndian);
            ulong fileOffset = is64Bit ? ReadU64(data, offset + 8, littleEndian) : ReadU32(data, offset + 4, littleEndian);
            ulong address = is64Bit ? ReadU64(data, offset + 16, littleEndian) : ReadU32(data, offset + 8, littleEndian);
            ulong fileSize = is64Bit ? ReadU64(data, offset + 32, littleEndian) : ReadU32(data, offset + 16, littleEndian);
            ulong memorySize = is64Bit ? ReadU64(data, offset + 40, littleEndian) : ReadU32(data, offset + 20, littleEndian);
            if (fileSize > memorySize || !TryRange(data.Length, fileOffset, fileSize, out _))
                return Invalid("ELF", "Загрузочный сегмент выходит за допустимые границы.", strings);
            metadata.Add($"LOAD {index} · VA 0x{address:X} · file {fileSize} B · memory {memorySize} B · {Permissions((flags & 4) != 0, (flags & 2) != 0, (flags & 1) != 0)}");
            if (entryPoint != 0 && entryPoint >= address && entryPoint - address < memorySize) entryMatches++;
        }
        if (programCount > 0 && entryPoint != 0)
            metadata.Add(entryMatches == 1 ? "Точка входа в одном LOAD-сегменте." : "Точка входа вне однозначно определяемого LOAD-сегмента.");
        ulong sectionTableOffset = is64Bit ? ReadU64(data, 40, littleEndian) : ReadU32(data, 32, littleEndian);
        var sectionEntrySize = ReadU16(data, is64Bit ? 58 : 46, littleEndian);
        var sectionCount = ReadU16(data, is64Bit ? 60 : 48, littleEndian);
        var namesIndex = ReadU16(data, is64Bit ? 62 : 50, littleEndian);
        var minimumEntrySize = is64Bit ? 64 : 40;
        if (sectionCount == 0)
            return new($"ELF {(is64Bit ? "64-bit" : "32-bit")} · {(littleEndian ? "little-endian" : "big-endian")}", architecture,
                Array.Empty<string>(), Array.Empty<string>(), strings, "Формат подписи не проверялся.", "Таблица секций отсутствует.",
                metadata);
        if (sectionCount > MaximumSections || sectionEntrySize < minimumEntrySize || namesIndex >= sectionCount ||
            !TryRange(data.Length, sectionTableOffset, (ulong)sectionEntrySize * (ulong)sectionCount, out _))
            return Invalid("ELF", "Таблица секций некорректна или превышает лимит.", strings);

        var entries = new List<ElfSection>(sectionCount);
        for (var index = 0; index < sectionCount; index++)
        {
            var offset = checked((int)(sectionTableOffset + (ulong)index * (ulong)sectionEntrySize));
            var nameOffset = ReadU32(data, offset, littleEndian);
            var type = ReadU32(data, offset + 4, littleEndian);
            ulong flags = is64Bit ? ReadU64(data, offset + 8, littleEndian) : ReadU32(data, offset + 8, littleEndian);
            ulong fileOffset = is64Bit ? ReadU64(data, offset + 24, littleEndian) : ReadU32(data, offset + 16, littleEndian);
            ulong size = is64Bit ? ReadU64(data, offset + 32, littleEndian) : ReadU32(data, offset + 20, littleEndian);
            uint link = ReadU32(data, offset + (is64Bit ? 40 : 24), littleEndian);
            ulong entrySize = is64Bit ? ReadU64(data, offset + 56, littleEndian) : ReadU32(data, offset + 36, littleEndian);
            if (type != 8 && size > 0 && !TryRange(data.Length, fileOffset, size, out _))
                return Invalid("ELF", "Секция указывает за границы файла.", strings);
            entries.Add(new(nameOffset, type, fileOffset, size, link, entrySize, flags));
        }
        var stringSection = entries[namesIndex];
        if (!TryRange(data.Length, stringSection.Offset, stringSection.Size, out var stringTableOffset))
            return Invalid("ELF", "Таблица имён секций повреждена.", strings);
        var stringTable = data.Slice(stringTableOffset, checked((int)stringSection.Size));
        var sections = new List<string>(sectionCount);
        ulong entropyBytesRemaining = 32UL * 1024 * 1024;
        foreach (var section in entries)
        {
            var name = ReadStringAt(stringTable, section.NameOffset, MaximumNameBytes);
            if (name.Length == 0) continue;
            name += " · " + "?" + ((section.Flags & 1) != 0 ? "W" : "-") + ((section.Flags & 4) != 0 ? "X" : "-");
            if (section.Type == 8 || section.Size == 0 || section.Size > entropyBytesRemaining ||
                !TryRange(data.Length, section.Offset, section.Size, out var sectionOffset))
            {
                sections.Add(name);
                continue;
            }
            var entropy = ShannonEntropy(data.Slice(sectionOffset, (int)section.Size));
            entropyBytesRemaining -= section.Size;
            sections.Add($"{name} · H {entropy.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}");
        }
        var imports = new List<string>();
        foreach (var section in entries.Where(x => x.Type == 6))
        {
            // Dynamic entries contain two native words. Validate before reading either.
            var dynamicEntrySize = is64Bit ? 16UL : 8UL;
            if (section.EntrySize < dynamicEntrySize || section.Size % section.EntrySize != 0 ||
                section.Link >= entries.Count || section.Size / section.EntrySize > MaximumImports)
                return Invalid("ELF", "Таблица динамических записей повреждена или превышает лимит.", strings);
            var linkedStrings = entries[(int)section.Link];
            if (!TryRange(data.Length, linkedStrings.Offset, linkedStrings.Size, out var linkedOffset)) continue;
            var dynamicStrings = data.Slice(linkedOffset, checked((int)linkedStrings.Size));
            var count = (int)(section.Size / section.EntrySize);
            for (var index = 0; index < count; index++)
            {
                var offset = checked((int)(section.Offset + (ulong)index * section.EntrySize));
                var tag = is64Bit ? ReadU64(data, offset, littleEndian) : ReadU32(data, offset, littleEndian);
                var value = is64Bit ? ReadU64(data, offset + 8, littleEndian) : ReadU32(data, offset + 4, littleEndian);
                if (tag == 0) break;
                if (tag == 1 && value <= int.MaxValue)
                {
                    var library = ReadStringAt(dynamicStrings, (uint)value, MaximumNameBytes);
                    if (library.Length > 0) imports.Add(library);
                }
            }
        }
        var endianLabel = littleEndian ? "little-endian" : "big-endian";
        return new($"ELF {(is64Bit ? "64-bit" : "32-bit")} · {endianLabel}", architecture, sections, imports, strings,
            "Формат подписи не проверялся.", Metadata: metadata);
    }

    /// <summary>Shannon entropy in bits per byte, from 0 to 8. This is not a malware verdict.</summary>
    public static double ShannonEntropy(ReadOnlySpan<byte> data)
    {
        if (data.IsEmpty) return 0;
        Span<int> counts = stackalloc int[256];
        counts.Clear();
        foreach (var value in data) counts[value]++;
        double entropy = 0;
        foreach (var count in counts)
        {
            if (count == 0) continue;
            var probability = (double)count / data.Length;
            entropy -= probability * Math.Log2(probability);
        }
        return entropy;
    }

    private static string Permissions(bool read, bool write, bool execute) =>
        $"{(read ? 'R' : '-')}{(write ? 'W' : '-')}{(execute ? 'X' : '-')}";

    private static string ElfType(ushort value) => value switch
    {
        0 => "None", 1 => "Relocatable", 2 => "Executable", 3 => "Shared object", 4 => "Core dump",
        _ => $"неизвестно ({value})"
    };

    private static BinaryArtifactReport Invalid(string format, string note, IReadOnlyList<string> strings) =>
        new(format, "не определено", Array.Empty<string>(), Array.Empty<string>(), strings, "не проверялась", note);

    private static bool TryRvaToOffset(IReadOnlyList<PeSection> sections, uint rva, int fileLength, out int offset)
    {
        foreach (var section in sections)
        {
            if (rva < section.VirtualAddress) continue;
            var delta = (ulong)rva - section.VirtualAddress;
            if (delta >= section.RawSize) continue;
            var rawOffset = (ulong)section.RawOffset + delta;
            if (rawOffset <= int.MaxValue && rawOffset < (ulong)fileLength) { offset = (int)rawOffset; return true; }
        }
        offset = 0;
        return false;
    }

    private static bool TryRange(int length, ulong offset, ulong size, out int intOffset)
    {
        if (offset <= (ulong)length && size <= (ulong)length - offset && offset <= int.MaxValue)
        { intOffset = (int)offset; return true; }
        intOffset = 0; return false;
    }

    private static string ReadAsciiZ(ReadOnlySpan<byte> data, int maxLength)
    {
        var length = 0;
        while (length < data.Length && length < maxLength && data[length] is >= 0x20 and <= 0x7e) length++;
        return length == 0 ? "" : Encoding.ASCII.GetString(data[..length]);
    }

    private static string ReadStringAt(ReadOnlySpan<byte> table, uint offset, int maxLength)
    {
        if (offset >= table.Length) return "";
        return ReadAsciiZ(table[(int)offset..], maxLength);
    }

    private static IReadOnlyList<string> ExtractStrings(ReadOnlySpan<byte> data)
    {
        var results = new List<string>(MaximumPrintableStrings);
        var start = -1;
        for (var index = 0; index <= data.Length && results.Count < MaximumPrintableStrings; index++)
        {
            var printable = index < data.Length && data[index] is >= 0x20 and <= 0x7e;
            if (printable && start < 0) start = index;
            if (printable) continue;
            if (start >= 0 && index - start >= 5) results.Add(Encoding.ASCII.GetString(data.Slice(start, Math.Min(index - start, 160))));
            start = -1;
        }
        return results;
    }

    private static ushort ReadU16(ReadOnlySpan<byte> data, int offset, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(offset, 2)) : BinaryPrimitives.ReadUInt16BigEndian(data.Slice(offset, 2));
    private static uint ReadU32(ReadOnlySpan<byte> data, int offset, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4)) : BinaryPrimitives.ReadUInt32BigEndian(data.Slice(offset, 4));
    private static ulong ReadU64(ReadOnlySpan<byte> data, int offset, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt64LittleEndian(data.Slice(offset, 8)) : BinaryPrimitives.ReadUInt64BigEndian(data.Slice(offset, 8));

    private sealed record PeSection(uint VirtualAddress, uint VirtualSize, uint RawOffset, uint RawSize);
    private sealed record ElfSection(uint NameOffset, uint Type, ulong Offset, ulong Size, uint Link, ulong EntrySize, ulong Flags);
}
