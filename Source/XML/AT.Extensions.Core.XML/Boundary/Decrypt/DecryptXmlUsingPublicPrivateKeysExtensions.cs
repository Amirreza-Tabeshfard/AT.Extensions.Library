using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlUsingPublicPrivateKeysExtensions
    {
    public static byte[] DecryptXmlUsingPublicPrivateKeys(this object source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XDocument source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XElement source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XNode source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XContainer source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XmlDocument source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XmlElement source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this XmlNode source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this string source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this StringBuilder source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this char[] source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this byte[] source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this Stream source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this MemoryStream source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this TextReader source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this FileInfo source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this DirectoryInfo source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this Uri source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this HttpResponseMessage source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this HttpContent source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this JsonDocument source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    public static byte[] DecryptXmlUsingPublicPrivateKeys(this IEnumerable<XElement> source, string privateKeyPem)
        {
        return DecryptXmlUsingPublicPrivateKeysPrivate(source, privateKeyPem);
    }

    private static byte[] DecryptXmlUsingPublicPrivateKeysPrivate(object? __xmlSource, string privateKeyPem)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(privateKeyPem)) throw new ArgumentException("A private key is required.", nameof(privateKeyPem));
            using var rsa = RSA.Create();
            rsa.ImportFromPem(privateKeyPem);
            return rsa.Decrypt(XmlExtensionRuntime.EncryptedBytes(source), RSAEncryptionPadding.OaepSHA256);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlUsingPublicPrivateKeys was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlUsingPublicPrivateKeys is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlUsingPublicPrivateKeys.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlUsingPublicPrivateKeys completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlUsingPublicPrivateKeys.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlUsingPublicPrivateKeys could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlUsingPublicPrivateKeys could not complete the requested XML operation.", exception);
        }
    }
}