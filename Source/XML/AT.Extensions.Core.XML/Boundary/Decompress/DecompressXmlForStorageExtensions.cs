using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlForStorageExtensions
    {
    public static XDocument DecompressXmlForStorage(this object source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XDocument source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XElement source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XNode source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XContainer source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XmlDocument source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XmlElement source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this XmlNode source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this string source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this StringBuilder source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this char[] source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this byte[] source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this Stream source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this MemoryStream source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this TextReader source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this FileInfo source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this DirectoryInfo source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this Uri source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this HttpResponseMessage source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this HttpContent source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this JsonDocument source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    public static XDocument DecompressXmlForStorage(this IEnumerable<XElement> source)
        {
        return DecompressXmlForStoragePrivate(source);
    }

    private static XDocument DecompressXmlForStoragePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlForStorage was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlForStorage is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlForStorage.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlForStorage.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlForStorage.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlForStorage completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlForStorage.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlForStorage could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlForStorage could not complete the requested XML operation.", exception);
        }
    }
}