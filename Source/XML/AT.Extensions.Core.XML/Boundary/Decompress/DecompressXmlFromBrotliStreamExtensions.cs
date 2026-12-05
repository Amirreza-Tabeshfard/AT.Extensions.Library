using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromBrotliStreamExtensions
    {
    public static XDocument DecompressXmlFromBrotliStream(this object source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XDocument source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XElement source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XNode source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XContainer source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XmlDocument source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XmlElement source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this XmlNode source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this string source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this StringBuilder source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this char[] source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this byte[] source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this Stream source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this MemoryStream source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this TextReader source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this FileInfo source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this DirectoryInfo source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this Uri source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this HttpContent source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this JsonDocument source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromBrotliStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromBrotliStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromBrotliStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromBrotliStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromBrotliStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromBrotliStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromBrotliStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromBrotliStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromBrotliStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromBrotliStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromBrotliStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromBrotliStream could not complete the requested XML operation.", exception);
        }
    }
}