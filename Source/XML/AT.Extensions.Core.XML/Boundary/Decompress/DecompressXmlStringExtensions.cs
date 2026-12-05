using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlStringExtensions
    {
    public static XDocument DecompressXmlString(this object source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XDocument source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XElement source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XNode source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XContainer source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XmlDocument source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XmlElement source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this XmlNode source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this string source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this StringBuilder source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this char[] source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this byte[] source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this Stream source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this MemoryStream source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this TextReader source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this FileInfo source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this DirectoryInfo source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this Uri source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this HttpResponseMessage source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this HttpContent source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this JsonDocument source)
        {
        return DecompressXmlStringPrivate(source);
    }

    public static XDocument DecompressXmlString(this IEnumerable<XElement> source)
        {
        return DecompressXmlStringPrivate(source);
    }

    private static XDocument DecompressXmlStringPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlString could not complete the requested XML operation.", exception);
        }
    }
}