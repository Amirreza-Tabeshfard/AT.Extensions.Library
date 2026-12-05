using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeElementFromJsonExtensions
    {
    public static string? ParseAttributeElementFromJson(this XDocument source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XElement source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XNode source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XContainer source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XmlDocument source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XmlElement source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this XmlNode source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this string source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this StringBuilder source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this char[] source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this byte[] source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this Stream source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this MemoryStream source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this TextReader source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this FileInfo source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this Uri source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this HttpContent source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this JsonDocument source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    public static string? ParseAttributeElementFromJson(this object source, string attributeName)
        {
        return ParseAttributeElementFromJsonPrivate(source, attributeName);
    }

    private static string? ParseAttributeElementFromJsonPrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for ParseAttributeElementFromJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeElementFromJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeElementFromJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeElementFromJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeElementFromJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeElementFromJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeElementFromJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeElementFromJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeElementFromJson could not complete the requested XML operation.", exception);
        }
    }
}