using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlUsingHmacExtensions
    {
    public static bool DecryptXmlUsingHmac(this object source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XDocument source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XElement source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XNode source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XContainer source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XmlDocument source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XmlElement source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this XmlNode source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this string source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this StringBuilder source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this char[] source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this byte[] source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this Stream source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this MemoryStream source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this TextReader source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this FileInfo source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this DirectoryInfo source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this Uri source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this HttpResponseMessage source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this HttpContent source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this JsonDocument source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    public static bool DecryptXmlUsingHmac(this IEnumerable<XElement> source, string key, byte[] expectedSignature)
        {
        return DecryptXmlUsingHmacPrivate(source, key, expectedSignature);
    }

    private static bool DecryptXmlUsingHmacPrivate(object? __xmlSource, string key, byte[] expectedSignature)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(expectedSignature);
            var actual = XmlExtensionRuntime.Hmac(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), key);
            return XmlExtensionRuntime.FixedTimeEquals(actual, expectedSignature);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlUsingHmac was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlUsingHmac is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlUsingHmac.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlUsingHmac.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlUsingHmac.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlUsingHmac completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlUsingHmac.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlUsingHmac could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlUsingHmac could not complete the requested XML operation.", exception);
        }
    }
}