using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlUsingHardwareTokenExtensions
    {
    public static byte[] EncryptXmlUsingHardwareToken(this object source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XElement source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XNode source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XContainer source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XmlDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XmlElement source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this XmlNode source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this string source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this StringBuilder source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this char[] source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this byte[] source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this Stream source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this MemoryStream source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this TextReader source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this FileInfo source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this DirectoryInfo source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this Uri source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this HttpResponseMessage source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this HttpContent source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this JsonDocument source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    public static byte[] EncryptXmlUsingHardwareToken(this IEnumerable<XElement> source, Func<byte[], byte[]> cryptographicProvider)
        {
        return EncryptXmlUsingHardwareTokenPrivate(source, cryptographicProvider);
    }

    private static byte[] EncryptXmlUsingHardwareTokenPrivate(object? __xmlSource, Func<byte[], byte[]> cryptographicProvider)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(cryptographicProvider);
            return cryptographicProvider(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlUsingHardwareToken was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlUsingHardwareToken is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlUsingHardwareToken.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlUsingHardwareToken.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlUsingHardwareToken.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlUsingHardwareToken completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlUsingHardwareToken.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlUsingHardwareToken could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlUsingHardwareToken could not complete the requested XML operation.", exception);
        }
    }
}