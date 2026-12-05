using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CreateElementCollectionExtensions
    {
    public static IEnumerable<XElement> CreateElementCollection(this XDocument source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XElement source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XNode source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XContainer source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XmlDocument source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XmlElement source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this XmlNode source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this string source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this StringBuilder source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this char[] source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this byte[] source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this Stream source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this MemoryStream source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this TextReader source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this FileInfo source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this Uri source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this HttpResponseMessage source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this HttpContent source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this DirectoryInfo source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this JsonDocument source)
        {
        return CreateElementCollectionPrivate(source);
    }

    public static IEnumerable<XElement> CreateElementCollection(this object source)
        {
        return CreateElementCollectionPrivate(source);
    }

    private static IEnumerable<XElement> CreateElementCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for CreateElementCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementCollection could not complete the requested XML operation.", exception);
        }
    }
}