using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithRsaExtensions
    {
    public static XDocument EncryptXmlWithRsa(this object source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XDocument source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XElement source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XNode source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XContainer source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XmlDocument source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XmlElement source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this XmlNode source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this string source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this StringBuilder source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this char[] source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this byte[] source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this Stream source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this MemoryStream source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this TextReader source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this FileInfo source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this DirectoryInfo source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this Uri source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this HttpResponseMessage source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this HttpContent source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this JsonDocument source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    public static XDocument EncryptXmlWithRsa(this IEnumerable<XElement> source, string publicKeyPem)
        {
        return EncryptXmlWithRsaPrivate(source, publicKeyPem);
    }

    private static XDocument EncryptXmlWithRsaPrivate(object? __xmlSource, string publicKeyPem)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(publicKeyPem)) throw new ArgumentException("A public key is required.", nameof(publicKeyPem));
            using var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var cipher = rsa.Encrypt(plain, RSAEncryptionPadding.OaepSHA256);
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(cipher)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithRsa was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithRsa is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithRsa.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithRsa.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithRsa.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithRsa completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithRsa.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithRsa could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithRsa could not complete the requested XML operation.", exception);
        }
    }
}