using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AsEnumerableElementsExtensions
    {
    public static IEnumerable<XElement> AsEnumerableElements(this XDocument source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XElement source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XNode source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XContainer source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XmlDocument source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XmlElement source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this XmlNode source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this string source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this StringBuilder source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this char[] source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this byte[] source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this Stream source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this MemoryStream source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this TextReader source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this FileInfo source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this Uri source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this HttpResponseMessage source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this HttpContent source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this DirectoryInfo source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this JsonDocument source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsEnumerableElements(this object source)
        {
        return AsEnumerableElementsPrivate(source);
    }

    private static IEnumerable<XElement> AsEnumerableElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for AsEnumerableElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AsEnumerableElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AsEnumerableElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AsEnumerableElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AsEnumerableElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AsEnumerableElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AsEnumerableElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AsEnumerableElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AsEnumerableElements could not complete the requested XML operation.", exception);
        }
    }
}