using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeIntWithDefaultExtensions
    {
    public static int? ParseAttributeIntWithDefault(this XDocument source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XElement source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XNode source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XContainer source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XmlDocument source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XmlElement source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this XmlNode source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this string source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this StringBuilder source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this char[] source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this byte[] source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this Stream source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this MemoryStream source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this TextReader source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this FileInfo source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this Uri source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this HttpContent source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this JsonDocument source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    public static int? ParseAttributeIntWithDefault(this object source, string attributeName)
        {
        return ParseAttributeIntWithDefaultPrivate(source, attributeName);
    }

    private static int? ParseAttributeIntWithDefaultPrivate(object? __xmlSource, string attributeName)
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
            return int.TryParse(source.Attribute(attributeName)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAttributeIntWithDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeIntWithDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeIntWithDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeIntWithDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeIntWithDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeIntWithDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeIntWithDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeIntWithDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeIntWithDefault could not complete the requested XML operation.", exception);
        }
    }
}