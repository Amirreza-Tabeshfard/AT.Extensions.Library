using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeValueTrimmedExtensions
    {
    public static string? GetAttributeValueTrimmed(this XDocument source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XElement source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XNode source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XContainer source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XmlDocument source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XmlElement source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this XmlNode source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this string source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this StringBuilder source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this char[] source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this byte[] source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this Stream source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this MemoryStream source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this TextReader source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this FileInfo source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this Uri source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this HttpResponseMessage source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this HttpContent source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this DirectoryInfo source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this JsonDocument source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    public static string? GetAttributeValueTrimmed(this object source, string attributeName)
        {
        return GetAttributeValueTrimmedPrivate(source, attributeName);
    }

    private static string? GetAttributeValueTrimmedPrivate(object? __xmlSource, string attributeName)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return source.Attribute(attributeName)?.Value.Trim();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeValueTrimmed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeValueTrimmed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeValueTrimmed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeValueTrimmed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeValueTrimmed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeValueTrimmed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeValueTrimmed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeValueTrimmed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeValueTrimmed could not complete the requested XML operation.", exception);
        }
    }
}