using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromGzipStreamExtensions
    {
    public static XDocument DecompressXmlFromGzipStream(this object source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XDocument source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XElement source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XNode source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XContainer source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XmlDocument source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XmlElement source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this XmlNode source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this string source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this StringBuilder source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this char[] source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this byte[] source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this Stream source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this MemoryStream source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this TextReader source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this FileInfo source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this DirectoryInfo source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this Uri source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this HttpContent source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this JsonDocument source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromGzipStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromGzipStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromGzipStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromGzipStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromGzipStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromGzipStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromGzipStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromGzipStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromGzipStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromGzipStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromGzipStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromGzipStream could not complete the requested XML operation.", exception);
        }
    }
}