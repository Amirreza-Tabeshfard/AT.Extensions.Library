using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlDocumentExtensions
    {
    public static XDocument DecompressXmlDocument(this object source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XDocument source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XElement source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XNode source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XContainer source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XmlDocument source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XmlElement source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this XmlNode source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this string source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this StringBuilder source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this char[] source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this byte[] source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this Stream source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this MemoryStream source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this TextReader source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this FileInfo source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this DirectoryInfo source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this Uri source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this HttpResponseMessage source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this HttpContent source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this JsonDocument source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    public static XDocument DecompressXmlDocument(this IEnumerable<XElement> source)
        {
        return DecompressXmlDocumentPrivate(source);
    }

    private static XDocument DecompressXmlDocumentPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlDocument was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlDocument is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlDocument.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlDocument.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlDocument.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlDocument completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlDocument.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlDocument could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlDocument could not complete the requested XML operation.", exception);
        }
    }
}