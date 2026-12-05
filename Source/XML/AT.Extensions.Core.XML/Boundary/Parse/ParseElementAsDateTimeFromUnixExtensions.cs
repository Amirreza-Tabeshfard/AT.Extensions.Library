using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementAsDateTimeFromUnixExtensions
    {
    public static DateTime? ParseElementAsDateTimeFromUnix(this XDocument source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XElement source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XNode source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XContainer source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XmlDocument source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XmlElement source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this XmlNode source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this string source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this StringBuilder source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this char[] source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this byte[] source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this Stream source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this MemoryStream source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this TextReader source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this FileInfo source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this Uri source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this HttpResponseMessage source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this HttpContent source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this DirectoryInfo source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this JsonDocument source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    public static DateTime? ParseElementAsDateTimeFromUnix(this object source, string elementName)
        {
        return ParseElementAsDateTimeFromUnixPrivate(source, elementName);
    }

    private static DateTime? ParseElementAsDateTimeFromUnixPrivate(object? __xmlSource, string elementName)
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
            return long.TryParse(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds) ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime : null;

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseElementAsDateTimeFromUnix was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementAsDateTimeFromUnix is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementAsDateTimeFromUnix.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementAsDateTimeFromUnix.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementAsDateTimeFromUnix.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementAsDateTimeFromUnix completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementAsDateTimeFromUnix.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementAsDateTimeFromUnix could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementAsDateTimeFromUnix could not complete the requested XML operation.", exception);
        }
    }
}