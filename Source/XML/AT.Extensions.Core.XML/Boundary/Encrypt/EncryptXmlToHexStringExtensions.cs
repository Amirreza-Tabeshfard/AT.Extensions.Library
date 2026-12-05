using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlToHexStringExtensions
    {
    public static string EncryptXmlToHexString(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    public static string EncryptXmlToHexString(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlToHexStringPrivate(source, key);
    }

    private static string EncryptXmlToHexStringPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            return Convert.ToHexString(XmlExtensionRuntime.EncryptAes(plain, key));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlToHexString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlToHexString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlToHexString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlToHexString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlToHexString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlToHexString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlToHexString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlToHexString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlToHexString could not complete the requested XML operation.", exception);
        }
    }
}