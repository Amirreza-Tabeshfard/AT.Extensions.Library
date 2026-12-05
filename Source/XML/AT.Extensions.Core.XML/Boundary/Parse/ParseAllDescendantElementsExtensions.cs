using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseAllDescendantElementsExtensions
    {
    public static IEnumerable<XElement> ParseAllDescendantElements(this XDocument source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XElement source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XNode source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XContainer source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XmlDocument source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XmlElement source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this XmlNode source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this string source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this StringBuilder source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this char[] source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this byte[] source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this Stream source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this MemoryStream source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this TextReader source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this FileInfo source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this Uri source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this HttpResponseMessage source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this HttpContent source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this DirectoryInfo source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this JsonDocument source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseAllDescendantElements(this object source)
        {
        return ParseAllDescendantElementsPrivate(source);
    }

    private static IEnumerable<XElement> ParseAllDescendantElementsPrivate(object? __xmlSource)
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
            return source.Descendants();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseAllDescendantElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseAllDescendantElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseAllDescendantElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseAllDescendantElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseAllDescendantElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseAllDescendantElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseAllDescendantElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseAllDescendantElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseAllDescendantElements could not complete the requested XML operation.", exception);
        }
    }
}