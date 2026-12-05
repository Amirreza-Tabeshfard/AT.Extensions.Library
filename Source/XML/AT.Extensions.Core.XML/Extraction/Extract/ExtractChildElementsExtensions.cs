using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractChildElementsExtensions
    {
    public static IEnumerable<XElement> ExtractChildElements(this XDocument source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XElement source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XNode source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XContainer source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XmlDocument source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XmlElement source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this XmlNode source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this string source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this StringBuilder source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this char[] source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this byte[] source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this Stream source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this MemoryStream source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this TextReader source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this FileInfo source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this Uri source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this HttpResponseMessage source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this HttpContent source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this DirectoryInfo source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this JsonDocument source)
        {
        return ExtractChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExtractChildElements(this object source)
        {
        return ExtractChildElementsPrivate(source);
    }

    private static IEnumerable<XElement> ExtractChildElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ExtractChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractChildElements could not complete the requested XML operation.", exception);
        }
    }
}