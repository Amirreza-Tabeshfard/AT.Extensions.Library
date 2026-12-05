using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlNamespaceExtensions
    {
    public static XDocument DecryptXmlNamespace(this object source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XDocument source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XElement source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XNode source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XContainer source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XmlDocument source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XmlElement source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this XmlNode source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this string source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this StringBuilder source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this char[] source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this byte[] source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this Stream source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this MemoryStream source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this TextReader source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this FileInfo source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this DirectoryInfo source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this Uri source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this HttpResponseMessage source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this HttpContent source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this JsonDocument source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    public static XDocument DecryptXmlNamespace(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlNamespacePrivate(source, key);
    }

    private static XDocument DecryptXmlNamespacePrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for DecryptXmlNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlNamespace could not complete the requested XML operation.", exception);
        }
    }
}