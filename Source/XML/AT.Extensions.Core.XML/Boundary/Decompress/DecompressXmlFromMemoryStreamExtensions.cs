using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromMemoryStreamExtensions
    {
    public static XDocument DecompressXmlFromMemoryStream(this object source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XDocument source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XElement source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XNode source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XContainer source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XmlDocument source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XmlElement source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this XmlNode source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this string source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this StringBuilder source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this char[] source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this byte[] source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this Stream source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this MemoryStream source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this TextReader source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this FileInfo source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this DirectoryInfo source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this Uri source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this HttpContent source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this JsonDocument source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromMemoryStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromMemoryStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromMemoryStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromMemoryStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromMemoryStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromMemoryStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromMemoryStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromMemoryStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromMemoryStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromMemoryStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromMemoryStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromMemoryStream could not complete the requested XML operation.", exception);
        }
    }
}