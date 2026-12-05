using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlFromBase64Extensions
    {
    public static string DecryptXmlFromBase64(this object source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XElement source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XNode source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XContainer source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XmlDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XmlElement source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this XmlNode source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this string source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this StringBuilder source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this char[] source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this byte[] source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this Stream source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this MemoryStream source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this TextReader source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this FileInfo source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this DirectoryInfo source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this Uri source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this HttpResponseMessage source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this HttpContent source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this JsonDocument source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    public static string DecryptXmlFromBase64(this IEnumerable<XElement> source, string key = "AT.Extensions.Core.XML")
        {
        return DecryptXmlFromBase64Private(source, key);
    }

    private static string DecryptXmlFromBase64Private(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return Encoding.UTF8.GetString(XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlFromBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlFromBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlFromBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlFromBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlFromBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlFromBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlFromBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlFromBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlFromBase64 could not complete the requested XML operation.", exception);
        }
    }
}