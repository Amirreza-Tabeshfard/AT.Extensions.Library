using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseXmlToStringExtensions
    {
    public static string? ParseXmlToString(this XDocument source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XElement source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XNode source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XContainer source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XmlDocument source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XmlElement source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this XmlNode source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this string source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this StringBuilder source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this char[] source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this byte[] source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this Stream source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this MemoryStream source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this TextReader source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this FileInfo source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this Uri source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this HttpResponseMessage source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this HttpContent source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this DirectoryInfo source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this JsonDocument source)
        {
        return ParseXmlToStringPrivate(source);
    }

    public static string? ParseXmlToString(this object source)
        {
        return ParseXmlToStringPrivate(source);
    }

    private static string? ParseXmlToStringPrivate(object? __xmlSource)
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
            return source?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseXmlToString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseXmlToString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseXmlToString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseXmlToString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseXmlToString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseXmlToString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseXmlToString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseXmlToString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseXmlToString could not complete the requested XML operation.", exception);
        }
    }
}