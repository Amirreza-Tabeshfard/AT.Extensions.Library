using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementAttributeAsDoubleExtensions
    {
    public static double? ParseElementAttributeAsDouble(this XDocument source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XElement source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XNode source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XContainer source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XmlDocument source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XmlElement source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this XmlNode source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this string source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this StringBuilder source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this char[] source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this byte[] source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this Stream source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this MemoryStream source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this TextReader source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this FileInfo source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this Uri source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this HttpResponseMessage source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this HttpContent source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this DirectoryInfo source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this JsonDocument source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    public static double? ParseElementAttributeAsDouble(this object source, string attributeName)
        {
        return ParseElementAttributeAsDoublePrivate(source, attributeName);
    }

    private static double? ParseElementAttributeAsDoublePrivate(object? __xmlSource, string attributeName)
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
            return double.TryParse(source.Attribute(attributeName)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseElementAttributeAsDouble was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementAttributeAsDouble is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementAttributeAsDouble.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementAttributeAsDouble.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementAttributeAsDouble.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementAttributeAsDouble completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementAttributeAsDouble.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementAttributeAsDouble could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementAttributeAsDouble could not complete the requested XML operation.", exception);
        }
    }
}