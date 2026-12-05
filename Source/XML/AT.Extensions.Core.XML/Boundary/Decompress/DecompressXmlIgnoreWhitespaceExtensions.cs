using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlIgnoreWhitespaceExtensions
    {
    public static XDocument DecompressXmlIgnoreWhitespace(this object source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XDocument source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XElement source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XNode source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XContainer source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XmlDocument source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XmlElement source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this XmlNode source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this string source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this StringBuilder source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this char[] source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this byte[] source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this Stream source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this MemoryStream source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this TextReader source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this FileInfo source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this DirectoryInfo source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this Uri source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this HttpResponseMessage source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this HttpContent source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this JsonDocument source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    public static XDocument DecompressXmlIgnoreWhitespace(this IEnumerable<XElement> source)
        {
        return DecompressXmlIgnoreWhitespacePrivate(source);
    }

    private static XDocument DecompressXmlIgnoreWhitespacePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.Normalize(XmlExtensionRuntime.ToDocument(source), removeWhitespace: true, removeComments: false);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlIgnoreWhitespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlIgnoreWhitespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlIgnoreWhitespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlIgnoreWhitespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlIgnoreWhitespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlIgnoreWhitespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlIgnoreWhitespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlIgnoreWhitespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlIgnoreWhitespace could not complete the requested XML operation.", exception);
        }
    }
}