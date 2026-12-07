using System.IO.Compression;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.Decompress;
public static class DecompressXmlFromGzipBytesExtensions
{
    public static XDocument DecompressXmlFromGzipBytes(this byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DecompressXmlFromGzipBytesPrivate(source);
    }
    public static XDocument DecompressXmlFromGzipBytes(this Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.CanRead)
            throw new ArgumentException("The source stream must be readable.", nameof(source));

        using var compressed = new MemoryStream();
        source.CopyTo(compressed);
        return DecompressXmlFromGzipBytesPrivate(compressed.ToArray());
    }
    public static XDocument DecompressXmlFromGzipBytes(this MemoryStream source)
    {
        return DecompressXmlFromGzipBytes((Stream)source);
    }
    public static XDocument DecompressXmlFromGzipBytes(this FileInfo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.Exists)
            throw new FileNotFoundException("The GZip-compressed XML file was not found.", source.FullName);

        return DecompressXmlFromGzipBytesPrivate(File.ReadAllBytes(source.FullName));
    }

    private static XDocument DecompressXmlFromGzipBytesPrivate(byte[] source)
    {
        using var input = new MemoryStream(source, writable: false);
        using var decompressionStream = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        decompressionStream.CopyTo(output);
        output.Position = 0;
        return XDocument.Load(output, LoadOptions.PreserveWhitespace);
    }
}
