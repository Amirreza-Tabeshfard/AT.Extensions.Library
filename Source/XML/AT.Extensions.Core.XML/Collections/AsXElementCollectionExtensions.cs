using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AsXElementCollectionExtensions
    {
    public static IEnumerable<XElement> AsXElementCollection(this XDocument source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XElement source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XNode source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XContainer source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XmlDocument source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XmlElement source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this XmlNode source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this string source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this StringBuilder source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this char[] source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this byte[] source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this Stream source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this MemoryStream source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this TextReader source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this FileInfo source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this Uri source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this HttpResponseMessage source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this HttpContent source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this DirectoryInfo source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this JsonDocument source)
        {
        return AsXElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> AsXElementCollection(this object source)
        {
        return AsXElementCollectionPrivate(source);
    }

    private static IEnumerable<XElement> AsXElementCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for AsXElementCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AsXElementCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AsXElementCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AsXElementCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AsXElementCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AsXElementCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AsXElementCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AsXElementCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AsXElementCollection could not complete the requested XML operation.", exception);
        }
    }
}