using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithChecksumExtensions
    {
    public static XDocument EncryptXmlWithChecksum(this object source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XDocument source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XElement source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XNode source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XContainer source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XmlDocument source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XmlElement source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this XmlNode source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this string source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this StringBuilder source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this char[] source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this byte[] source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this Stream source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this MemoryStream source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this TextReader source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this FileInfo source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this DirectoryInfo source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this Uri source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this HttpResponseMessage source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this HttpContent source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this JsonDocument source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument EncryptXmlWithChecksum(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlWithChecksumPrivate(source, key);
    }

    private static XDocument EncryptXmlWithChecksumPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var cipher = XmlExtensionRuntime.EncryptAes(plain, key);
            var checksum = XmlExtensionRuntime.Hmac(cipher, key);
            var payload = cipher.Concat(checksum).ToArray();
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(payload)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithChecksum was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithChecksum is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithChecksum.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithChecksum.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithChecksum.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithChecksum completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithChecksum.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithChecksum could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithChecksum could not complete the requested XML operation.", exception);
        }
    }
}