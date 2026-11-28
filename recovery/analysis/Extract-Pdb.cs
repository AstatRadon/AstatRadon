#:property PublishAot=false
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Security.Cryptography;

var embeddedSource = new Guid("0E8A571B-6926-466E-B4AD-8AB04611F5FE");
var sha256 = new Guid("8829D00F-11B8-4213-878B-770E8597AC16");
var sha1 = new Guid("FF1816EC-AA5E-4D10-87F7-6F4963833460");
var root = Path.GetFullPath(args[0]) + Path.DirectorySeparatorChar;
foreach (var path in args.Skip(1))
{
    using var file = File.OpenRead(path);
    using var provider = MetadataReaderProvider.FromPortablePdbStream(file);
    var reader = provider.GetMetadataReader();
    foreach (var handle in reader.Documents)
    {
        var doc = reader.GetDocument(handle);
        var name = reader.GetString(doc.Name);
        var marker = name.IndexOf(@"\outputs\AstatRadon\src\", StringComparison.OrdinalIgnoreCase);
        if (marker < 0)
            continue;
        var relative = name[(marker + @"\outputs\AstatRadon\".Length)..];
        var target = Path.GetFullPath(Path.Combine(root, relative));
        if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(relative);
        var found = false;
        foreach (var custom in reader.GetCustomDebugInformation(handle))
        {
            var record = reader.GetCustomDebugInformation(custom);
            if (reader.GetGuid(record.Kind) != embeddedSource)
                continue;

            var payload = reader.GetBlobBytes(record.Value);
            var length = BinaryPrimitives.ReadInt32LittleEndian(payload);
            var data = payload[4..];
            if (length != 0)
            {
                using var compressed = new MemoryStream(data);
                using var inflater = new DeflateStream(compressed, CompressionMode.Decompress);
                using var output = new MemoryStream();
                inflater.CopyTo(output);
                data = output.ToArray();
                if (data.Length != length)
                    throw new InvalidDataException(relative);
            }

            var algorithm = reader.GetGuid(doc.HashAlgorithm);
            var digest = algorithm == sha256 ? SHA256.HashData(data) :
                algorithm == sha1 ? SHA1.HashData(data) : throw new InvalidDataException(relative);
            if (!digest.AsSpan().SequenceEqual(reader.GetBlobBytes(doc.Hash)))
                throw new InvalidDataException($"Checksum mismatch: {relative}");
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var destination = File.Open(target, FileMode.CreateNew);
            destination.Write(data);
            Console.WriteLine($"Recovered {relative}");
            found = true;
        }
        if (!found)
            Console.WriteLine($"Missing {relative}");
    }
}

