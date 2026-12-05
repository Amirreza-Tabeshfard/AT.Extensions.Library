using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlWithCompressionExtensions
    {
    public static XDocument DecryptXmlWithCompression(this object source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XDocument source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XElement source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XNode source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XContainer source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XmlDocument source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XmlElement source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this XmlNode source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this string source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this StringBuilder source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this char[] source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this byte[] source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this Stream source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this MemoryStream source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this TextReader source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this FileInfo source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this DirectoryInfo source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this Uri source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this HttpResponseMessage source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this HttpContent source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this JsonDocument source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    public static XDocument DecryptXmlWithCompression(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlWithCompressionPrivate(source, key);
    }

    private static XDocument DecryptXmlWithCompressionPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var compressed = XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecompressAuto(compressed));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlWithCompression was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlWithCompression is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlWithCompression.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlWithCompression.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlWithCompression.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlWithCompression completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlWithCompression.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlWithCompression could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlWithCompression could not complete the requested XML operation.", exception);
        }
    }
}