using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromDeflateStreamExtensions
    {
    public static XDocument DecompressXmlFromDeflateStream(this object source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XDocument source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XElement source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XNode source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XContainer source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XmlDocument source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XmlElement source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this XmlNode source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this string source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this StringBuilder source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this char[] source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this byte[] source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this Stream source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this MemoryStream source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this TextReader source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this FileInfo source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this DirectoryInfo source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this Uri source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this HttpContent source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this JsonDocument source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromDeflateStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromDeflateStreamPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.Decompress(XmlExtensionRuntime.ToBytes(source), "deflate"));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlFromDeflateStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromDeflateStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromDeflateStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromDeflateStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromDeflateStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromDeflateStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromDeflateStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromDeflateStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromDeflateStream could not complete the requested XML operation.", exception);
        }
    }
}