using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseFirstChildTextExtensions
    {
    public static string? ParseFirstChildText(this XDocument source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XElement source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XNode source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XContainer source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XmlDocument source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XmlElement source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this XmlNode source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this string source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this StringBuilder source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this char[] source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this byte[] source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this Stream source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this MemoryStream source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this TextReader source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this FileInfo source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this Uri source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this HttpResponseMessage source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this HttpContent source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this DirectoryInfo source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this JsonDocument source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    public static string? ParseFirstChildText(this object source)
        {
        return ParseFirstChildTextPrivate(source);
    }

    private static string? ParseFirstChildTextPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ParseFirstChildText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseFirstChildText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseFirstChildText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseFirstChildText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseFirstChildText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseFirstChildText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseFirstChildText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseFirstChildText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseFirstChildText could not complete the requested XML operation.", exception);
        }
    }
}