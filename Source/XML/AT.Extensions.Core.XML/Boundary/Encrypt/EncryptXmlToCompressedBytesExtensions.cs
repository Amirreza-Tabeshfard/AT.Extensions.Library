using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToCompressedBytesExtensions
    {
    public static byte[] EncryptXmlToCompressedBytes(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    public static byte[] EncryptXmlToCompressedBytes(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToCompressedBytesPrivate(source, key);
    }

    private static byte[] EncryptXmlToCompressedBytesPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.EncryptAes(XmlExtensionRuntime.Compress(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), "gzip"), key);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToCompressedBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToCompressedBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToCompressedBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToCompressedBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToCompressedBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToCompressedBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToCompressedBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToCompressedBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToCompressedBytes could not complete the requested XML operation.", exception);
        }
    }
}