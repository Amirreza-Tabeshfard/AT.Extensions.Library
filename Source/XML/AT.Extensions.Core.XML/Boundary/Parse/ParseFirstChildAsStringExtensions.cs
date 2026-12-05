using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseFirstChildAsStringExtensions
    {
    public static string? ParseFirstChildAsString(this XDocument source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XElement source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XNode source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XContainer source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XmlDocument source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XmlElement source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this XmlNode source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this string source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this StringBuilder source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this char[] source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this byte[] source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this Stream source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this MemoryStream source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this TextReader source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this FileInfo source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this Uri source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this HttpResponseMessage source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this HttpContent source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this DirectoryInfo source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this JsonDocument source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    public static string? ParseFirstChildAsString(this object source)
        {
        return ParseFirstChildAsStringPrivate(source);
    }

    private static string? ParseFirstChildAsStringPrivate(object? __xmlSource)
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
            return source.Elements().FirstOrDefault()?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseFirstChildAsString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseFirstChildAsString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseFirstChildAsString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseFirstChildAsString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseFirstChildAsString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseFirstChildAsString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseFirstChildAsString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseFirstChildAsString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseFirstChildAsString could not complete the requested XML operation.", exception);
        }
    }
}