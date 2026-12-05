using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeAsBase64Extensions
    {
    public static byte[] ParseAttributeAsBase64(this XDocument source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XElement source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XNode source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XContainer source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XmlDocument source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XmlElement source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this XmlNode source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this string source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this StringBuilder source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this char[] source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this byte[] source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this Stream source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this MemoryStream source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this TextReader source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this FileInfo source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this Uri source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this HttpContent source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this JsonDocument source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    public static byte[] ParseAttributeAsBase64(this object source, string attributeName)
        {
        return ParseAttributeAsBase64Private(source, attributeName);
    }

    private static byte[] ParseAttributeAsBase64Private(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            return Convert.FromBase64String(source.Attribute(attributeName)?.Value ?? string.Empty);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAttributeAsBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeAsBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeAsBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeAsBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeAsBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeAsBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeAsBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeAsBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeAsBase64 could not complete the requested XML operation.", exception);
        }
    }
}