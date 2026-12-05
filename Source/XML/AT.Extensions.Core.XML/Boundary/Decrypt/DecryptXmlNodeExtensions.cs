using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlNodeExtensions
    {
    public static XDocument DecryptXmlNode(this object source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XDocument source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XElement source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XNode source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XContainer source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XmlDocument source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XmlElement source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this XmlNode source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this string source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this StringBuilder source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this char[] source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this byte[] source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this Stream source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this MemoryStream source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this TextReader source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this FileInfo source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this DirectoryInfo source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this Uri source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this HttpResponseMessage source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this HttpContent source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this JsonDocument source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    public static XDocument DecryptXmlNode(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlNodePrivate(source, key);
    }

    private static XDocument DecryptXmlNodePrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for DecryptXmlNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlNode could not complete the requested XML operation.", exception);
        }
    }
}