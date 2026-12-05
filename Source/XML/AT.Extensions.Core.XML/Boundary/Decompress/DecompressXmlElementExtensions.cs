using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlElementExtensions
    {
    public static XDocument DecompressXmlElement(this object source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XDocument source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XElement source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XNode source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XContainer source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XmlDocument source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XmlElement source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this XmlNode source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this string source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this StringBuilder source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this char[] source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this byte[] source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this Stream source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this MemoryStream source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this TextReader source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this FileInfo source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this DirectoryInfo source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this Uri source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this HttpResponseMessage source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this HttpContent source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this JsonDocument source)
        {
        return DecompressXmlElementPrivate(source);
    }

    public static XDocument DecompressXmlElement(this IEnumerable<XElement> source)
        {
        return DecompressXmlElementPrivate(source);
    }

    private static XDocument DecompressXmlElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecompressAuto(XmlExtensionRuntime.ToBytes(source)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlElement could not complete the requested XML operation.", exception);
        }
    }
}