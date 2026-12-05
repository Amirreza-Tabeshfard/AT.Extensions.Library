using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlToBytesExtensions
    {
    public static byte[] DecryptXmlToBytes(this object source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XDocument source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XElement source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XNode source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XContainer source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XmlDocument source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XmlElement source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this XmlNode source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this string source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this StringBuilder source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this char[] source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this byte[] source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this Stream source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this MemoryStream source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this TextReader source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this FileInfo source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this DirectoryInfo source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this Uri source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this HttpResponseMessage source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this HttpContent source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this JsonDocument source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    public static byte[] DecryptXmlToBytes(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlToBytesPrivate(source, key);
    }

    private static byte[] DecryptXmlToBytesPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlToBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlToBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlToBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlToBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlToBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlToBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlToBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlToBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlToBytes could not complete the requested XML operation.", exception);
        }
    }
}