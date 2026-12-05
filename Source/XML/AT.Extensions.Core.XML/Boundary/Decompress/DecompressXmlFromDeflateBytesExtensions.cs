using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromDeflateBytesExtensions
    {
    public static XDocument DecompressXmlFromDeflateBytes(this object source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XDocument source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XElement source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XNode source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XContainer source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XmlDocument source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XmlElement source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this XmlNode source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this string source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this StringBuilder source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this char[] source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this byte[] source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this Stream source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this MemoryStream source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this TextReader source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this FileInfo source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this DirectoryInfo source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this Uri source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this HttpResponseMessage source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this HttpContent source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this JsonDocument source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromDeflateBytes(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromDeflateBytesPrivate(source);
    }

    private static XDocument DecompressXmlFromDeflateBytesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromDeflateBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromDeflateBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromDeflateBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromDeflateBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromDeflateBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromDeflateBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromDeflateBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromDeflateBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromDeflateBytes could not complete the requested XML operation.", exception);
        }
    }
}