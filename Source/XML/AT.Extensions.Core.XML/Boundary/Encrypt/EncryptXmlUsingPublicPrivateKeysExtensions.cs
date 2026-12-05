using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlUsingPublicPrivateKeysExtensions
    {
    public static byte[] EncryptXmlUsingPublicPrivateKeys(this object source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XDocument source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XElement source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XNode source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XContainer source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XmlDocument source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XmlElement source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this XmlNode source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this string source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this StringBuilder source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this char[] source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this byte[] source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this Stream source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this MemoryStream source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this TextReader source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this FileInfo source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this DirectoryInfo source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this Uri source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this HttpResponseMessage source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this HttpContent source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this JsonDocument source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    public static byte[] EncryptXmlUsingPublicPrivateKeys(this IEnumerable<XElement> source, string publicKeyPem)
        {
        return EncryptXmlUsingPublicPrivateKeysPrivate(source, publicKeyPem);
    }

    private static byte[] EncryptXmlUsingPublicPrivateKeysPrivate(object? __xmlSource, string publicKeyPem)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(publicKeyPem)) throw new ArgumentException("A public key is required.", nameof(publicKeyPem));
            using var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);
            var data = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            return rsa.Encrypt(data, RSAEncryptionPadding.OaepSHA256);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlUsingPublicPrivateKeys was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlUsingPublicPrivateKeys is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlUsingPublicPrivateKeys.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlUsingPublicPrivateKeys completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlUsingPublicPrivateKeys could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlUsingPublicPrivateKeys could not complete the requested XML operation.", exception);
        }
    }
}