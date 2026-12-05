using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseChildElementsExtensions
    {
    public static IEnumerable<XElement> ParseChildElements(this XDocument source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XElement source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XNode source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XContainer source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XmlDocument source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XmlElement source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this XmlNode source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this string source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this StringBuilder source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this char[] source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this byte[] source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this Stream source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this MemoryStream source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this TextReader source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this FileInfo source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this Uri source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this HttpResponseMessage source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this HttpContent source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this DirectoryInfo source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this JsonDocument source)
        {
        return ParseChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElements(this object source)
        {
        return ParseChildElementsPrivate(source);
    }

    private static IEnumerable<XElement> ParseChildElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ParseChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseChildElements could not complete the requested XML operation.", exception);
        }
    }
}