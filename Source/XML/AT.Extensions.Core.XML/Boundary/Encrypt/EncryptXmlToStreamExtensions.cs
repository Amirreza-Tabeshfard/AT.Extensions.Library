using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToStreamExtensions
    {
    public static MemoryStream EncryptXmlToStream(this object source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XDocument source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XElement source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XNode source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XContainer source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XmlDocument source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XmlElement source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this XmlNode source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this string source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this StringBuilder source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this char[] source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this byte[] source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this Stream source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this MemoryStream source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this TextReader source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this FileInfo source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this DirectoryInfo source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this Uri source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this HttpResponseMessage source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this HttpContent source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this JsonDocument source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    public static MemoryStream EncryptXmlToStream(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlToStreamPrivate(source, key);
    }

    private static MemoryStream EncryptXmlToStreamPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var cipher = XmlExtensionRuntime.EncryptAes(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), key);
            return new MemoryStream(cipher, writable: false);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToStream could not complete the requested XML operation.", exception);
        }
    }
}