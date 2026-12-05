using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlWithSaltExtensions
    {
    public static XDocument DecryptXmlWithSalt(this object source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XDocument source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XElement source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XNode source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XContainer source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XmlDocument source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XmlElement source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this XmlNode source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this string source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this StringBuilder source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this char[] source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this byte[] source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this Stream source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this MemoryStream source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this TextReader source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this FileInfo source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this DirectoryInfo source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this Uri source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this HttpResponseMessage source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this HttpContent source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this JsonDocument source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    public static XDocument DecryptXmlWithSalt(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlWithSaltPrivate(source, key);
    }

    private static XDocument DecryptXmlWithSaltPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var payload = XmlExtensionRuntime.EncryptedBytes(source);
            if (payload.Length <= 16) throw new CryptographicException("The salted XML payload is incomplete.");
            var salt = payload[..16];
            var cipher = payload[16..];
            var derived = Rfc2898DeriveBytes.Pbkdf2(key, salt, 100_000, HashAlgorithmName.SHA256, 32);
            var plain = XmlExtensionRuntime.DecryptAes(cipher, Convert.ToBase64String(derived));
            return XmlExtensionRuntime.ToDocument(plain);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlWithSalt was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlWithSalt is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlWithSalt.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlWithSalt.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlWithSalt.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlWithSalt completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlWithSalt.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlWithSalt could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlWithSalt could not complete the requested XML operation.", exception);
        }
    }
}