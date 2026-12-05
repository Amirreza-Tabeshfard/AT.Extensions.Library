using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeDateTimeExtensions
    {
    public static DateTime? ParseAttributeDateTime(this XDocument source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XElement source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XNode source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XContainer source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XmlDocument source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XmlElement source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this XmlNode source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this string source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this StringBuilder source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this char[] source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this byte[] source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this Stream source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this MemoryStream source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this TextReader source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this FileInfo source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this Uri source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this HttpContent source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this JsonDocument source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    public static DateTime? ParseAttributeDateTime(this object source, string attributeName)
        {
        return ParseAttributeDateTimePrivate(source, attributeName);
    }

    private static DateTime? ParseAttributeDateTimePrivate(object? __xmlSource, string attributeName)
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
            return DateTime.TryParse(source.Attribute(attributeName)?.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed) ? parsed : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAttributeDateTime was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeDateTime is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeDateTime.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeDateTime.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeDateTime.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeDateTime completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeDateTime.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeDateTime could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeDateTime could not complete the requested XML operation.", exception);
        }
    }
}