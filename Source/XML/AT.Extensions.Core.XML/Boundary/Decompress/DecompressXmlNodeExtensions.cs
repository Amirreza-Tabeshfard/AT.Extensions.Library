using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlNodeExtensions
    {
    public static XDocument DecompressXmlNode(this object source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XDocument source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XElement source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XNode source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XContainer source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XmlDocument source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XmlElement source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this XmlNode source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this string source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this StringBuilder source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this char[] source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this byte[] source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this Stream source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this MemoryStream source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this TextReader source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this FileInfo source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this DirectoryInfo source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this Uri source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this HttpResponseMessage source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this HttpContent source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this JsonDocument source)
        {
        return DecompressXmlNodePrivate(source);
    }

    public static XDocument DecompressXmlNode(this IEnumerable<XElement> source)
        {
        return DecompressXmlNodePrivate(source);
    }

    private static XDocument DecompressXmlNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlNode could not complete the requested XML operation.", exception);
        }
    }
}