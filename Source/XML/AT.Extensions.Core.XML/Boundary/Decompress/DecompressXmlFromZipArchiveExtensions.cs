using System.IO.Compression;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.Decompress;
public static class DecompressXmlFromZipArchiveExtensions
{
    public static XDocument DecompressXmlFromZipArchive(this byte[] source, string? entryName = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var input = new MemoryStream(source, writable: false);
        return DecompressXmlFromZipArchive((Stream)input, entryName);
    }
    public static XDocument DecompressXmlFromZipArchive(this Stream source, string? entryName = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.CanRead)
            throw new ArgumentException("The source stream must be readable.", nameof(source));

        using var archive = new ZipArchive(source, ZipArchiveMode.Read, leaveOpen: true);
        return DecompressXmlFromZipArchive(archive, entryName);
    }
    public static XDocument DecompressXmlFromZipArchive(this MemoryStream source, string? entryName = null)
    {
        return DecompressXmlFromZipArchive((Stream)source, entryName);
    }
    public static XDocument DecompressXmlFromZipArchive(this FileInfo source, string? entryName = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.Exists)
            throw new FileNotFoundException("The ZIP archive file was not found.", source.FullName);

        using var input = source.OpenRead();
        return DecompressXmlFromZipArchive((Stream)input, entryName);
    }
    public static XDocument DecompressXmlFromZipArchive(this ZipArchive source, string? entryName = null)
    {
        ArgumentNullException.ThrowIfNull(source);

        ZipArchiveEntry? entry;
        if (String.IsNullOrWhiteSpace(entryName))
        {
            entry = source.Entries.FirstOrDefault(candidate =>
                !String.IsNullOrEmpty(candidate.Name) &&
                String.Equals(Path.GetExtension(candidate.Name), ".xml", StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            entry = source.GetEntry(entryName);
        }

        if (entry is null)
        {
            var requestedEntry = String.IsNullOrWhiteSpace(entryName)
                ? "an XML entry"
                : $"the entry '{entryName}'";
            throw new InvalidDataException($"The ZIP archive does not contain {requestedEntry}.");
        }

        return DecompressXmlFromZipArchive(entry);
    }
    public static XDocument DecompressXmlFromZipArchive(this ZipArchiveEntry source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var entryStream = source.Open();
        return XDocument.Load(entryStream, LoadOptions.PreserveWhitespace);
    }
}
