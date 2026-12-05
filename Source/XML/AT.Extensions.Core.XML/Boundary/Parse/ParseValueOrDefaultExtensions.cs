using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseValueOrDefaultExtensions
    {
    public static string? ParseValueOrDefault(this XDocument source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XElement source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XNode source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XContainer source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XmlDocument source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XmlElement source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this XmlNode source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this string source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this StringBuilder source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this char[] source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this byte[] source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this Stream source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this MemoryStream source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this TextReader source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this FileInfo source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this Uri source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this HttpResponseMessage source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this HttpContent source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this DirectoryInfo source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this JsonDocument source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    public static string? ParseValueOrDefault(this object source)
        {
        return ParseValueOrDefaultPrivate(source);
    }

    private static string? ParseValueOrDefaultPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ParseValueOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseValueOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseValueOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseValueOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseValueOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseValueOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseValueOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseValueOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseValueOrDefault could not complete the requested XML operation.", exception);
        }
    }
}