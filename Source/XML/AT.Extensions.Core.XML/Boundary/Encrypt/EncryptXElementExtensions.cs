using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXElementExtensions
    {
    public static XDocument EncryptXElement(this object source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XDocument source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XElement source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XNode source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XContainer source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XmlDocument source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XmlElement source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this XmlNode source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this string source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this StringBuilder source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this char[] source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this byte[] source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this Stream source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this MemoryStream source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this TextReader source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this FileInfo source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this DirectoryInfo source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this Uri source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this HttpResponseMessage source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this HttpContent source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this JsonDocument source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    public static XDocument EncryptXElement(this IEnumerable<XElement> source, string key)
        {
        return EncryptXElementPrivate(source, key);
    }

    private static XDocument EncryptXElementPrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for EncryptXElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXElement could not complete the requested XML operation.", exception);
        }
    }
}