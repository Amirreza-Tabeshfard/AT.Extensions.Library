using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseNestedElementExtensions
    {
    public static XElement? ParseNestedElement(this XDocument source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XElement source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XNode source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XContainer source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XmlDocument source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XmlElement source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this XmlNode source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this string source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this StringBuilder source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this char[] source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this byte[] source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this Stream source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this MemoryStream source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this TextReader source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this FileInfo source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this Uri source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this HttpResponseMessage source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this HttpContent source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this DirectoryInfo source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this JsonDocument source)
        {
        return ParseNestedElementPrivate(source);
    }

    public static XElement? ParseNestedElement(this object source)
        {
        return ParseNestedElementPrivate(source);
    }

    private static XElement? ParseNestedElementPrivate(object? __xmlSource)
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
            return source.Descendants().Skip(1).FirstOrDefault() is null ? null : new XElement(source.Descendants().Skip(1).FirstOrDefault());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseNestedElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseNestedElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseNestedElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseNestedElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseNestedElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseNestedElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseNestedElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseNestedElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseNestedElement could not complete the requested XML operation.", exception);
        }
    }
}