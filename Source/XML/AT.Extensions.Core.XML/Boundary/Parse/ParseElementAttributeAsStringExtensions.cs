using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementAttributeAsStringExtensions
    {
    public static string? ParseElementAttributeAsString(this XDocument source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XElement source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XNode source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XContainer source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XmlDocument source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XmlElement source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this XmlNode source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this string source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this StringBuilder source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this char[] source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this byte[] source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this Stream source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this MemoryStream source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this TextReader source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this FileInfo source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this Uri source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this HttpResponseMessage source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this HttpContent source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this DirectoryInfo source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this JsonDocument source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    public static string? ParseElementAttributeAsString(this object source, string attributeName)
        {
        return ParseElementAttributeAsStringPrivate(source, attributeName);
    }

    private static string? ParseElementAttributeAsStringPrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for ParseElementAttributeAsString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementAttributeAsString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementAttributeAsString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementAttributeAsString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementAttributeAsString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementAttributeAsString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementAttributeAsString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementAttributeAsString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementAttributeAsString could not complete the requested XML operation.", exception);
        }
    }
}