using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeValueExtensions
    {
    public static string? ParseAttributeValue(this XDocument source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XElement source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XNode source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XContainer source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XmlDocument source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XmlElement source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this XmlNode source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this string source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this StringBuilder source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this char[] source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this byte[] source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this Stream source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this MemoryStream source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this TextReader source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this FileInfo source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this Uri source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this HttpContent source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this JsonDocument source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    public static string? ParseAttributeValue(this object source, string attributeName)
        {
        return ParseAttributeValuePrivate(source, attributeName);
    }

    private static string? ParseAttributeValuePrivate(object? __xmlSource, string attributeName)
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
            return source.Attribute(attributeName)?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}