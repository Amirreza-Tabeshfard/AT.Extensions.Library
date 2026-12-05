using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeBoolExtensions
    {
    public static bool? ParseAttributeBool(this XDocument source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XElement source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XNode source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XContainer source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XmlDocument source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XmlElement source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this XmlNode source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this string source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this StringBuilder source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this char[] source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this byte[] source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this Stream source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this MemoryStream source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this TextReader source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this FileInfo source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this Uri source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this HttpContent source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this JsonDocument source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    public static bool? ParseAttributeBool(this object source, string attributeName)
        {
        return ParseAttributeBoolPrivate(source, attributeName);
    }

    private static bool? ParseAttributeBoolPrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for ParseAttributeBool was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeBool is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeBool.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeBool.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeBool.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeBool completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeBool.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeBool could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeBool could not complete the requested XML operation.", exception);
        }
    }
}