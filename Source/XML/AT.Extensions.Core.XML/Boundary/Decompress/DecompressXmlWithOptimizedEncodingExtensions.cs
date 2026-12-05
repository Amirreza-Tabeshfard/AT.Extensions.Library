using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlWithOptimizedEncodingExtensions
    {
    public static XDocument DecompressXmlWithOptimizedEncoding(this object source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XDocument source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XElement source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XNode source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XContainer source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XmlDocument source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XmlElement source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this XmlNode source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this string source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this StringBuilder source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this char[] source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this byte[] source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this Stream source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this MemoryStream source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this TextReader source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this FileInfo source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this DirectoryInfo source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this Uri source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this HttpResponseMessage source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this HttpContent source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this JsonDocument source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    public static XDocument DecompressXmlWithOptimizedEncoding(this IEnumerable<XElement> source)
        {
        return DecompressXmlWithOptimizedEncodingPrivate(source);
    }

    private static XDocument DecompressXmlWithOptimizedEncodingPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlWithOptimizedEncoding was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlWithOptimizedEncoding is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlWithOptimizedEncoding.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlWithOptimizedEncoding.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlWithOptimizedEncoding.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlWithOptimizedEncoding completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlWithOptimizedEncoding.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlWithOptimizedEncoding could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlWithOptimizedEncoding could not complete the requested XML operation.", exception);
        }
    }
}