using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlUtf16Extensions
    {
    public static XDocument DecompressXmlUtf16(this object source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XDocument source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XElement source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XNode source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XContainer source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XmlDocument source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XmlElement source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this XmlNode source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this string source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this StringBuilder source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this char[] source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this byte[] source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this Stream source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this MemoryStream source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this TextReader source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this FileInfo source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this DirectoryInfo source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this Uri source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this HttpResponseMessage source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this HttpContent source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this JsonDocument source)
        {
        return DecompressXmlUtf16Private(source);
    }

    public static XDocument DecompressXmlUtf16(this IEnumerable<XElement> source)
        {
        return DecompressXmlUtf16Private(source);
    }

    private static XDocument DecompressXmlUtf16Private(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(Encoding.Unicode.GetString(XmlExtensionRuntime.ToBytes(source)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlUtf16 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlUtf16 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlUtf16.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlUtf16.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlUtf16.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlUtf16 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlUtf16.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlUtf16 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlUtf16 could not complete the requested XML operation.", exception);
        }
    }
}