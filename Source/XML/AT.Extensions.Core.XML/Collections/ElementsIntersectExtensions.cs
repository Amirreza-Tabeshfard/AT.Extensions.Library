using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsIntersectExtensions
    {
    public static IEnumerable<XElement> ElementsIntersect(this XDocument source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XElement source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XNode source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XContainer source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XmlDocument source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XmlElement source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this XmlNode source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this string source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this StringBuilder source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this char[] source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this byte[] source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this Stream source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this MemoryStream source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this TextReader source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this FileInfo source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this Uri source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this HttpResponseMessage source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this HttpContent source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this DirectoryInfo source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this JsonDocument source)
        {
        return ElementsIntersectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsIntersect(this object source)
        {
        return ElementsIntersectPrivate(source);
    }

    private static IEnumerable<XElement> ElementsIntersectPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsIntersect was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsIntersect is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsIntersect.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsIntersect.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsIntersect.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsIntersect completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsIntersect.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsIntersect could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsIntersect could not complete the requested XML operation.", exception);
        }
    }
}