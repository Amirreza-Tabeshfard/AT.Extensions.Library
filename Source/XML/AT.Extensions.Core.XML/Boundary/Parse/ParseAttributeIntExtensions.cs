using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAttributeIntExtensions
    {
    public static int? ParseAttributeInt(this XDocument source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XElement source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XNode source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XContainer source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XmlDocument source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XmlElement source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this XmlNode source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this string source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this StringBuilder source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this char[] source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this byte[] source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this Stream source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this MemoryStream source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this TextReader source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this FileInfo source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this Uri source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this HttpResponseMessage source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this HttpContent source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this DirectoryInfo source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this JsonDocument source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    public static int? ParseAttributeInt(this object source, string attributeName)
        {
        return ParseAttributeIntPrivate(source, attributeName);
    }

    private static int? ParseAttributeIntPrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for ParseAttributeInt was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAttributeInt is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAttributeInt.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAttributeInt.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAttributeInt.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAttributeInt completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAttributeInt.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAttributeInt could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAttributeInt could not complete the requested XML operation.", exception);
        }
    }
}