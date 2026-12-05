using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToBytesExtensions
    {
    public static byte[] EncryptXmlToBytes(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToBytes(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBytesPrivate(source, key);
    }

    private static byte[] EncryptXmlToBytesPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.EncryptAes(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), key);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToBytes could not complete the requested XML operation.", exception);
        }
    }
}