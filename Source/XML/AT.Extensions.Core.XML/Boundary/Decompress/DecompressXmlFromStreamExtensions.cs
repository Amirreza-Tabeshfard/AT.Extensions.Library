using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromStreamExtensions
    {
    public static XDocument DecompressXmlFromStream(this object source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XDocument source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XElement source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XNode source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XContainer source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XmlDocument source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XmlElement source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this XmlNode source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this string source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this StringBuilder source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this char[] source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this byte[] source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this Stream source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this MemoryStream source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this TextReader source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this FileInfo source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this DirectoryInfo source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this Uri source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this HttpResponseMessage source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this HttpContent source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this JsonDocument source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    public static XDocument DecompressXmlFromStream(this IEnumerable<XElement> source)
        {
        return DecompressXmlFromStreamPrivate(source);
    }

    private static XDocument DecompressXmlFromStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlFromStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromStream could not complete the requested XML operation.", exception);
        }
    }
}