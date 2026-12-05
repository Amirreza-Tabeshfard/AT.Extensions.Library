using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromGzipBytesExtensions
    {
    public static XDocument DecompressXmlFromGzipBytes(this object source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XDocument source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XElement source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XNode source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XContainer source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XmlDocument source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XmlElement source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this XmlNode source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this string source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this StringBuilder source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this char[] source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this byte[] source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this Stream source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this MemoryStream source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this TextReader source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this FileInfo source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this DirectoryInfo source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this Uri source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this HttpResponseMessage source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this HttpContent source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this JsonDocument source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipBytes(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromGzipBytesPrivate(source);
    }

    private static XDocument DecompressXmlFromGzipBytesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromGzipBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromGzipBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromGzipBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromGzipBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromGzipBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromGzipBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromGzipBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromGzipBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromGzipBytes could not complete the requested XML operation.", exception);
        }
    }
}