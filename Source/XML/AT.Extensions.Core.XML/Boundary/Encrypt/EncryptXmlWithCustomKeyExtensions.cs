using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithCustomKeyExtensions
    {
    public static XDocument EncryptXmlWithCustomKey(this object source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XDocument source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XElement source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XNode source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XContainer source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XmlDocument source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XmlElement source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this XmlNode source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this string source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this StringBuilder source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this char[] source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this byte[] source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this Stream source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this MemoryStream source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this TextReader source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this FileInfo source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this DirectoryInfo source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this Uri source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this HttpResponseMessage source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this HttpContent source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this JsonDocument source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    public static XDocument EncryptXmlWithCustomKey(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlWithCustomKeyPrivate(source, key);
    }

    private static XDocument EncryptXmlWithCustomKeyPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var cipher = XmlExtensionRuntime.EncryptAes(plain, key);
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(cipher)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithCustomKey was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithCustomKey is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithCustomKey.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithCustomKey.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithCustomKey.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithCustomKey completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithCustomKey.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithCustomKey could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithCustomKey could not complete the requested XML operation.", exception);
        }
    }
}