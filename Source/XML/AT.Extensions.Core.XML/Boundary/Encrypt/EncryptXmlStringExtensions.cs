using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlStringExtensions
    {
    public static string EncryptXmlString(this object source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this string source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    public static string EncryptXmlString(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return EncryptXmlStringPrivate(source, key);
    }

    private static string EncryptXmlStringPrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for EncryptXmlString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlString could not complete the requested XML operation.", exception);
        }
    }
}