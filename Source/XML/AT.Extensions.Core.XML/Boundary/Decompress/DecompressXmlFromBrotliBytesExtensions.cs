using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromBrotliBytesExtensions
    {
    public static XDocument DecompressXmlFromBrotliBytes(this object source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XDocument source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XElement source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XNode source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XContainer source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XmlDocument source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XmlElement source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this XmlNode source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this string source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this StringBuilder source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this char[] source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this byte[] source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this Stream source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this MemoryStream source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this TextReader source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this FileInfo source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this DirectoryInfo source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this Uri source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this HttpResponseMessage source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this HttpContent source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this JsonDocument source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliBytes(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromBrotliBytesPrivate(source);
    }

    private static XDocument DecompressXmlFromBrotliBytesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.Decompress(XmlExtensionRuntime.ToBytes(source), "brotli"));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlFromBrotliBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromBrotliBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromBrotliBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromBrotliBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromBrotliBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromBrotliBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromBrotliBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromBrotliBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromBrotliBytes could not complete the requested XML operation.", exception);
        }
    }
}