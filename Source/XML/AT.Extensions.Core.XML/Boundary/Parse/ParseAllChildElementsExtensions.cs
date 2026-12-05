using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAllChildElementsExtensions
    {
    public static IEnumerable<XElement> ParseAllChildElements(this XDocument source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XElement source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XNode source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XContainer source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XmlDocument source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XmlElement source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this XmlNode source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this string source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this StringBuilder source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this char[] source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this byte[] source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this Stream source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this MemoryStream source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this TextReader source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this FileInfo source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this Uri source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this HttpResponseMessage source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this HttpContent source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this DirectoryInfo source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this JsonDocument source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllChildElements(this object source)
        {
        return ParseAllChildElementsPrivate(source);
    }

    private static IEnumerable<XElement> ParseAllChildElementsPrivate(object? __xmlSource)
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
            return source.Elements();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAllChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAllChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAllChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAllChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAllChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAllChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAllChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAllChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAllChildElements could not complete the requested XML operation.", exception);
        }
    }
}