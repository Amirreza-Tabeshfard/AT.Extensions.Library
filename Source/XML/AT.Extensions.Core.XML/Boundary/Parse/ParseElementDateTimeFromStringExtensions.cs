using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementDateTimeFromStringExtensions
    {
    public static DateTime? ParseElementDateTimeFromString(this XDocument source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XElement source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XNode source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XContainer source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XmlDocument source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XmlElement source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this XmlNode source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this string source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this StringBuilder source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this char[] source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this byte[] source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this Stream source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this MemoryStream source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this TextReader source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this FileInfo source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this Uri source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this HttpResponseMessage source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this HttpContent source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this DirectoryInfo source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this JsonDocument source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    public static DateTime? ParseElementDateTimeFromString(this object source, string elementName)
        {
        return ParseElementDateTimeFromStringPrivate(source, elementName);
    }

    private static DateTime? ParseElementDateTimeFromStringPrivate(object? __xmlSource, string elementName)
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
            return DateTime.TryParse(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed) ? parsed : null;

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
            throw new InvalidOperationException("A required argument for ParseElementDateTimeFromString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementDateTimeFromString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementDateTimeFromString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementDateTimeFromString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementDateTimeFromString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementDateTimeFromString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementDateTimeFromString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementDateTimeFromString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementDateTimeFromString could not complete the requested XML operation.", exception);
        }
    }
}