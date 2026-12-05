using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlBase64Extensions
    {
    public static XDocument DecompressXmlBase64(this string source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this StringBuilder source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this char[] source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this byte[] source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this XDocument source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this XElement source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this XmlDocument source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this XmlNode source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this Stream source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this MemoryStream source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this TextReader source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this FileInfo source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this Uri source)
        {
        return DecompressXmlBase64Private(source);
    }

    public static XDocument DecompressXmlBase64(this object source)
        {
        return DecompressXmlBase64Private(source);
    }

    private static XDocument DecompressXmlBase64Private(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as string;
            if (source is null) source = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrEmpty(source)) throw new ArgumentException("A non-empty Base64 XML payload is required.", nameof(source));
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecompressAuto(Convert.FromBase64String(source)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlBase64 could not complete the requested XML operation.", exception);
        }
    }
}