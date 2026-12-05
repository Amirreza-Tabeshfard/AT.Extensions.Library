using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToSignedDataExtensions
    {
    public static byte[] EncryptXmlToSignedData(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    public static byte[] EncryptXmlToSignedData(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToSignedDataPrivate(source, key);
    }

    private static byte[] EncryptXmlToSignedDataPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var payload = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var signature = XmlExtensionRuntime.Hmac(payload, key);
            return payload.Concat(signature).ToArray();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToSignedData was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToSignedData is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToSignedData.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToSignedData.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToSignedData.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToSignedData completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToSignedData.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToSignedData could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToSignedData could not complete the requested XML operation.", exception);
        }
    }
}