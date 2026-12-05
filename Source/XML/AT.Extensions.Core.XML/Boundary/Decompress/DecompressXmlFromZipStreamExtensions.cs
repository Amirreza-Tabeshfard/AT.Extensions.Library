using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromZipStreamExtensions
    {
    public static XDocument DecompressXmlFromZipStream(this object source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XDocument source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XElement source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XNode source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XContainer source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XmlDocument source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XmlElement source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this XmlNode source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this string source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this StringBuilder source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this char[] source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this byte[] source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this Stream source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this MemoryStream source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this TextReader source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this FileInfo source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this DirectoryInfo source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this Uri source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this HttpContent source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this JsonDocument source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromZipStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromZipStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromZipStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromZipStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromZipStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromZipStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromZipStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromZipStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromZipStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromZipStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromZipStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromZipStream could not complete the requested XML operation.", exception);
        }
    }
}