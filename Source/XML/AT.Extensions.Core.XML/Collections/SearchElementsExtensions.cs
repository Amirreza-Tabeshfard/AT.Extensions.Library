using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SearchElementsExtensions
    {
    public static IEnumerable<XElement> SearchElements(this XDocument source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XElement source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XNode source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XContainer source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XmlDocument source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XmlElement source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this XmlNode source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this string source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this StringBuilder source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this char[] source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this byte[] source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this Stream source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this MemoryStream source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this TextReader source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this FileInfo source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this Uri source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this HttpResponseMessage source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this HttpContent source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this DirectoryInfo source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this JsonDocument source)
        {
        return SearchElementsPrivate(source);
    }

    public static IEnumerable<XElement> SearchElements(this object source)
        {
        return SearchElementsPrivate(source);
    }

    private static IEnumerable<XElement> SearchElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for SearchElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SearchElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SearchElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SearchElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SearchElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SearchElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SearchElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SearchElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SearchElements could not complete the requested XML operation.", exception);
        }
    }
}