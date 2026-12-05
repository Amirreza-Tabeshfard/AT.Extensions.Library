using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlElementAttributeExtensions
    {
    public static XDocument EncryptXmlElementAttribute(this object source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XDocument source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XElement source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XNode source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XContainer source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XmlDocument source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XmlElement source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this XmlNode source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this string source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this StringBuilder source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this char[] source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this byte[] source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this Stream source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this MemoryStream source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this TextReader source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this FileInfo source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this DirectoryInfo source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this Uri source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this HttpResponseMessage source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this HttpContent source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this JsonDocument source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    public static XDocument EncryptXmlElementAttribute(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlElementAttributePrivate(source, key);
    }

    private static XDocument EncryptXmlElementAttributePrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for EncryptXmlElementAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlElementAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlElementAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlElementAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlElementAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlElementAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlElementAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlElementAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlElementAttribute could not complete the requested XML operation.", exception);
        }
    }
}