using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlFromSignedDataExtensions
    {
    public static XDocument DecryptXmlFromSignedData(this object source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this string source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    public static XDocument DecryptXmlFromSignedData(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromSignedDataPrivate(source, key);
    }

    private static XDocument DecryptXmlFromSignedDataPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var signed = XmlExtensionRuntime.EncryptedBytes(source);
            if (signed.Length <= 32) throw new CryptographicException("The signed XML payload is incomplete.");
            var payload = signed[..^32];
            var signature = signed[^32..];
            if (!XmlExtensionRuntime.FixedTimeEquals(XmlExtensionRuntime.Hmac(payload, key), signature)) throw new CryptographicException("The XML signature is invalid.");
            return XmlExtensionRuntime.ToDocument(payload);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlFromSignedData was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlFromSignedData is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlFromSignedData.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlFromSignedData.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlFromSignedData.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlFromSignedData completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlFromSignedData.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlFromSignedData could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlFromSignedData could not complete the requested XML operation.", exception);
        }
    }
}