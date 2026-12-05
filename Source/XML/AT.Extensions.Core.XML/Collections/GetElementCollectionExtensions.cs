using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementCollectionExtensions
    {
    public static XElement? GetElementCollection(this XDocument source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XElement source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XNode source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XContainer source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XmlDocument source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XmlElement source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this XmlNode source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this string source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this StringBuilder source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this char[] source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this byte[] source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this Stream source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this MemoryStream source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this TextReader source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this FileInfo source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this Uri source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this HttpResponseMessage source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this HttpContent source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this DirectoryInfo source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this JsonDocument source)
        {
        return GetElementCollectionPrivate(source);
    }

    public static XElement? GetElementCollection(this object source)
        {
        return GetElementCollectionPrivate(source);
    }

    private static XElement? GetElementCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementCollection could not complete the requested XML operation.", exception);
        }
    }
}