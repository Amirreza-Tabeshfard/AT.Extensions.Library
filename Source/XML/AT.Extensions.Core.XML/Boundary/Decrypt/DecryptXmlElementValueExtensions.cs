using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlElementValueExtensions
    {
    public static XDocument DecryptXmlElementValue(this object source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XDocument source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XElement source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XNode source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XContainer source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XmlDocument source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XmlElement source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this XmlNode source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this string source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this StringBuilder source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this char[] source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this byte[] source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this Stream source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this MemoryStream source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this TextReader source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this FileInfo source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this DirectoryInfo source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this Uri source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this HttpResponseMessage source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this HttpContent source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this JsonDocument source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    public static XDocument DecryptXmlElementValue(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlElementValuePrivate(source, key);
    }

    private static XDocument DecryptXmlElementValuePrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key);
            return XmlExtensionRuntime.ToDocument(plain);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlElementValue could not complete the requested XML operation.", exception);
        }
    }
}