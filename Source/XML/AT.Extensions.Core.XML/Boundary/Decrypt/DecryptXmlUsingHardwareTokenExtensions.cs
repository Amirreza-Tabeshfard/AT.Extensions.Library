using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlUsingHardwareTokenExtensions
    {
    public static byte[] DecryptXmlUsingHardwareToken(this object source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XElement source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XNode source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XContainer source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XmlDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XmlElement source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this XmlNode source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this string source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this StringBuilder source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this char[] source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this byte[] source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this Stream source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this MemoryStream source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this TextReader source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this FileInfo source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this DirectoryInfo source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this Uri source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this HttpResponseMessage source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this HttpContent source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this JsonDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] DecryptXmlUsingHardwareToken(this IEnumerable<XElement> source, Func<byte[], byte[]> cryptographicProvider)
        {
        return DecryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    private static byte[] DecryptXmlUsingHardwareTokenPrivate(object? __xmlSource, Func<byte[], byte[]> cryptographicProvider)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(cryptographicProvider);
            return cryptographicProvider(XmlExtensionRuntime.EncryptedBytes(source));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlUsingHardwareToken was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlUsingHardwareToken is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlUsingHardwareToken.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlUsingHardwareToken.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlUsingHardwareToken.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlUsingHardwareToken completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlUsingHardwareToken.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlUsingHardwareToken could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlUsingHardwareToken could not complete the requested XML operation.", exception);
        }
    }
}