using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlWithChecksumExtensions
    {
    public static XDocument DecryptXmlWithChecksum(this object source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XDocument source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XElement source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XNode source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XContainer source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XmlDocument source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XmlElement source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this XmlNode source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this string source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this StringBuilder source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this char[] source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this byte[] source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this Stream source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this MemoryStream source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this TextReader source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this FileInfo source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this DirectoryInfo source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this Uri source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this HttpResponseMessage source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this HttpContent source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this JsonDocument source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    public static XDocument DecryptXmlWithChecksum(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlWithChecksumPrivate(source, key);
    }

    private static XDocument DecryptXmlWithChecksumPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var payload = XmlExtensionRuntime.EncryptedBytes(source);
            if (payload.Length <= 32) throw new CryptographicException("The encrypted XML checksum is missing.");
            var cipher = payload[..^32];
            var checksum = payload[^32..];
            if (!XmlExtensionRuntime.FixedTimeEquals(XmlExtensionRuntime.Hmac(cipher, key), checksum)) throw new CryptographicException("The encrypted XML checksum is invalid.");
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecryptAes(cipher, key));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlWithChecksum was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlWithChecksum is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlWithChecksum.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlWithChecksum.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlWithChecksum.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlWithChecksum completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlWithChecksum.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlWithChecksum could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlWithChecksum could not complete the requested XML operation.", exception);
        }
    }
}