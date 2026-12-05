using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlWithDeflateExtensions
    {
    public static XDocument DecompressXmlWithDeflate(this object source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XDocument source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XElement source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XNode source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XContainer source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XmlDocument source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XmlElement source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this XmlNode source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this string source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this StringBuilder source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this char[] source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this byte[] source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this Stream source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this MemoryStream source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this TextReader source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this FileInfo source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this DirectoryInfo source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this Uri source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this HttpResponseMessage source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this HttpContent source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this JsonDocument source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    public static XDocument DecompressXmlWithDeflate(this IEnumerable<XElement> source)
        {
        return DecompressXmlWithDeflatePrivate(source);
    }

    private static XDocument DecompressXmlWithDeflatePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlWithDeflate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlWithDeflate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlWithDeflate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlWithDeflate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlWithDeflate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlWithDeflate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlWithDeflate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlWithDeflate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlWithDeflate could not complete the requested XML operation.", exception);
        }
    }
}