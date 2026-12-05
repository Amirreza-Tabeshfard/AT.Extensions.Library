using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlWithGzipExtensions
    {
    public static XDocument DecompressXmlWithGzip(this object source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XDocument source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XElement source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XNode source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XContainer source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XmlDocument source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XmlElement source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this XmlNode source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this string source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this StringBuilder source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this char[] source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this byte[] source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this Stream source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this MemoryStream source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this TextReader source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this FileInfo source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this DirectoryInfo source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this Uri source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this HttpResponseMessage source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this HttpContent source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this JsonDocument source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    public static XDocument DecompressXmlWithGzip(this IEnumerable<XElement> source)
        {
        return DecompressXmlWithGzipPrivate(source);
    }

    private static XDocument DecompressXmlWithGzipPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlWithGzip was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlWithGzip is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlWithGzip.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlWithGzip.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlWithGzip.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlWithGzip completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlWithGzip.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlWithGzip could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlWithGzip could not complete the requested XML operation.", exception);
        }
    }
}