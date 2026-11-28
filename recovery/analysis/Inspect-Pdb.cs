#:property PublishAot=false
using System.Reflection.Metadata;
using System.Text;

var sourceLink = new Guid("CC110556-A091-4D38-9FEC-25AB9A351A6A");
var embeddedSource = new Guid("0E8A571B-6926-466E-B4AD-8AB04611F5FE");
foreach (var path in args)
{
    using var file = File.OpenRead(path);
    using var provider = MetadataReaderProvider.FromPortablePdbStream(file);
    var reader = provider.GetMetadataReader();
    var embeddedCount = 0;
    Console.WriteLine(Path.GetFileName(path));
    foreach (var handle in reader.Documents)
        Console.WriteLine(reader.GetString(reader.GetDocument(handle).Name));
    foreach (var handle in reader.CustomDebugInformation)
    {
        var info = reader.GetCustomDebugInformation(handle);
        var kind = reader.GetGuid(info.Kind);
        if (kind == sourceLink)
            Console.WriteLine("Source Link: " + Encoding.UTF8.GetString(reader.GetBlobBytes(info.Value)));
        if (kind == embeddedSource)
            embeddedCount++;
    }
    Console.WriteLine($"Embedded source records: {embeddedCount}");
}

