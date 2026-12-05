using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseBooleanValueExtensions
    {
    public static bool? ParseBooleanValue(this XDocument source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XElement source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XNode source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XContainer source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XmlDocument source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XmlElement source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this XmlNode source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this string source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this StringBuilder source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this char[] source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this byte[] source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this Stream source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this MemoryStream source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this TextReader source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this FileInfo source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this Uri source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this HttpResponseMessage source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this HttpContent source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this DirectoryInfo source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this JsonDocument source)
        {
        return ParseBooleanValuePrivate(source);
    }

    public static bool? ParseBooleanValue(this object source)
        {
        return ParseBooleanValuePrivate(source);
    }

    private static bool? ParseBooleanValuePrivate(object? __xmlSource)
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
            return bool.TryParse(source?.Value, out var parsed) ? parsed : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseBooleanValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseBooleanValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseBooleanValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseBooleanValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseBooleanValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseBooleanValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseBooleanValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseBooleanValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseBooleanValue could not complete the requested XML operation.", exception);
        }
    }
}