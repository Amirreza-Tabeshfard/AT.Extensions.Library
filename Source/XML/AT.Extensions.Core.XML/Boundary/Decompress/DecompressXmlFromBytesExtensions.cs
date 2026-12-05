using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromBytesExtensions
    {
    public static XDocument DecompressXmlFromBytes(this object source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XDocument source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XElement source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XNode source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XContainer source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XmlDocument source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XmlElement source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this XmlNode source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this string source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this StringBuilder source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this char[] source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this byte[] source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this Stream source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this MemoryStream source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this TextReader source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this FileInfo source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this DirectoryInfo source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this Uri source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this HttpResponseMessage source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this HttpContent source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this JsonDocument source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    public static XDocument DecompressXmlFromBytes(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromBytesPrivate(source);
    }

    private static XDocument DecompressXmlFromBytesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromBytes could not complete the requested XML operation.", exception);
        }
    }
}