using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlAttributeExtensions
    {
    public static XDocument EncryptXmlAttribute(this object source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XDocument source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XElement source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XNode source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XContainer source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XmlDocument source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XmlElement source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this XmlNode source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this string source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this StringBuilder source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this char[] source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this byte[] source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this Stream source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this MemoryStream source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this TextReader source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this FileInfo source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this DirectoryInfo source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this Uri source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this HttpResponseMessage source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this HttpContent source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this JsonDocument source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlAttribute(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlAttributePrivate(source, key);
    }

    private static XDocument EncryptXmlAttributePrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var cipher = XmlExtensionRuntime.EncryptAes(plain, key);
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(cipher)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlAttribute could not complete the requested XML operation.", exception);
        }
    }
}