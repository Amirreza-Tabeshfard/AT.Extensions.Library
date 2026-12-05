using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseFirstChildElementOrNullExtensions
    {
    public static XElement? ParseFirstChildElementOrNull(this XDocument source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XElement source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XNode source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XContainer source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XmlDocument source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XmlElement source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this XmlNode source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this string source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this StringBuilder source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this char[] source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this byte[] source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this Stream source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this MemoryStream source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this TextReader source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this FileInfo source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this Uri source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this HttpResponseMessage source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this HttpContent source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this DirectoryInfo source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this JsonDocument source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrNull(this object source)
        {
        return ParseFirstChildElementOrNullPrivate(source);
    }

    private static XElement? ParseFirstChildElementOrNullPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ParseFirstChildElementOrNull was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseFirstChildElementOrNull is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseFirstChildElementOrNull.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseFirstChildElementOrNull.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseFirstChildElementOrNull.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseFirstChildElementOrNull completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseFirstChildElementOrNull.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseFirstChildElementOrNull could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseFirstChildElementOrNull could not complete the requested XML operation.", exception);
        }
    }
}