using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeValueExtensions
    {
    public static string? GetAttributeValue(this XDocument source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XElement source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XNode source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XContainer source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XmlDocument source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XmlElement source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this XmlNode source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this string source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this StringBuilder source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this char[] source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this byte[] source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this Stream source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this MemoryStream source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this TextReader source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this FileInfo source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this Uri source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this HttpResponseMessage source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this HttpContent source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this DirectoryInfo source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this JsonDocument source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    public static string? GetAttributeValue(this object source, string attributeName)
        {
        return GetAttributeValuePrivate(source, attributeName);
    }

    private static string? GetAttributeValuePrivate(object? __xmlSource, string attributeName)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return source.Attribute(attributeName)?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}