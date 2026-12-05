using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlMetadataExtensions
    {
    public static XDocument DecryptXmlMetadata(this object source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XDocument source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XElement source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XNode source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XContainer source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XmlDocument source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XmlElement source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this XmlNode source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this string source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this StringBuilder source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this char[] source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this byte[] source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this Stream source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this MemoryStream source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this TextReader source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this FileInfo source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this DirectoryInfo source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this Uri source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this HttpResponseMessage source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this HttpContent source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this JsonDocument source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    public static XDocument DecryptXmlMetadata(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlMetadataPrivate(source, key);
    }

    private static XDocument DecryptXmlMetadataPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key);
            return XmlExtensionRuntime.ToDocument(plain);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlMetadata could not complete the requested XML operation.", exception);
        }
    }
}