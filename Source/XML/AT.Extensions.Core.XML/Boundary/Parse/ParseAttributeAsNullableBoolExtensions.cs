using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeAsNullableBoolExtensions
    {
    public static bool? ParseAttributeAsNullableBool(this XDocument source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XElement source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XNode source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XContainer source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XmlDocument source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XmlElement source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this XmlNode source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this string source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this StringBuilder source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this char[] source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this byte[] source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this Stream source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this MemoryStream source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this TextReader source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this FileInfo source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this Uri source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this HttpContent source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this JsonDocument source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeAsNullableBool(this object source, string attributeName)
        {
        return ParseAttributeAsNullableBoolPrivate(source, attributeName);
    }

    private static bool? ParseAttributeAsNullableBoolPrivate(object? __xmlSource, string attributeName)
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
            return bool.TryParse(source.Attribute(attributeName)?.Value, out var parsed) ? parsed : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAttributeAsNullableBool was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeAsNullableBool is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeAsNullableBool.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeAsNullableBool.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeAsNullableBool.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeAsNullableBool completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeAsNullableBool.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeAsNullableBool could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeAsNullableBool could not complete the requested XML operation.", exception);
        }
    }
}