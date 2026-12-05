using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromZipArchiveExtensions
    {
    public static XDocument DecompressXmlFromZipArchive(this object source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XDocument source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XElement source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XNode source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XContainer source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XmlDocument source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XmlElement source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this XmlNode source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this string source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this StringBuilder source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this char[] source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this byte[] source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this Stream source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this MemoryStream source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this TextReader source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this FileInfo source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this DirectoryInfo source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this Uri source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this HttpResponseMessage source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this HttpContent source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this JsonDocument source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    public static XDocument DecompressXmlFromZipArchive(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromZipArchivePrivate(source);
    }

    private static XDocument DecompressXmlFromZipArchivePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            using var input = new MemoryStream(XmlExtensionRuntime.ToBytes(source), writable: false);
            using var archive = new ZipArchive(input, ZipArchiveMode.Read);
            var entry = archive.Entries.FirstOrDefault(__LocalFunction0) ?? throw new InvalidDataException("The ZIP archive has no file entry.");
            using var content = entry.Open();
            return XmlExtensionRuntime.ToDocument(content);

            Boolean __LocalFunction0(XElement e)
                {
            return !string.IsNullOrEmpty(e.Name);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlFromZipArchive was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromZipArchive is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromZipArchive.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromZipArchive.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromZipArchive.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromZipArchive completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromZipArchive.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromZipArchive could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromZipArchive could not complete the requested XML operation.", exception);
        }
    }
}