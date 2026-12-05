using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToBase64Extensions
    {
    public static string EncryptXmlToBase64(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    public static string EncryptXmlToBase64(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToBase64Private(source, key);
    }

    private static string EncryptXmlToBase64Private(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var cipher = XmlExtensionRuntime.EncryptAes(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), key);
            return Convert.ToBase64String(cipher);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToBase64 could not complete the requested XML operation.", exception);
        }
    }
}