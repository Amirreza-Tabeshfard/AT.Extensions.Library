using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseFirstChildElementByTagExtensions
    {
    public static XElement? ParseFirstChildElementByTag(this XDocument source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XElement source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XNode source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XContainer source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XmlDocument source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XmlElement source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this XmlNode source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this string source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this StringBuilder source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this char[] source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this byte[] source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this Stream source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this MemoryStream source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this TextReader source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this FileInfo source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this Uri source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this HttpResponseMessage source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this HttpContent source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this DirectoryInfo source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this JsonDocument source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    public static XElement? ParseFirstChildElementByTag(this object source)
        {
        return ParseFirstChildElementByTagPrivate(source);
    }

    private static XElement? ParseFirstChildElementByTagPrivate(object? __xmlSource)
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
            return source.Elements().FirstOrDefault() is null ? null : new XElement(source.Elements().FirstOrDefault());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseFirstChildElementByTag was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseFirstChildElementByTag is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseFirstChildElementByTag.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseFirstChildElementByTag.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseFirstChildElementByTag.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseFirstChildElementByTag completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseFirstChildElementByTag.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseFirstChildElementByTag could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseFirstChildElementByTag could not complete the requested XML operation.", exception);
        }
    }
}