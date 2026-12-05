using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ParseElementsExtensions
    {
    public static IEnumerable<XElement> ParseElements(this XDocument source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XElement source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XNode source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XContainer source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XmlDocument source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XmlElement source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this XmlNode source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this string source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this StringBuilder source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this char[] source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this byte[] source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this Stream source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this MemoryStream source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this TextReader source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this FileInfo source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this Uri source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this HttpResponseMessage source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this HttpContent source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this DirectoryInfo source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this JsonDocument source)
        {
        return ParseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ParseElements(this object source)
        {
        return ParseElementsPrivate(source);
    }

    private static IEnumerable<XElement> ParseElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElements could not complete the requested XML operation.", exception);
        }
    }
}