using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToOrderedCollectionExtensions
    {
    public static List<XElement> ConvertXmlToOrderedCollection(this object source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XDocument source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XElement source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XNode source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XContainer source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XmlDocument source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XmlElement source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this XmlNode source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this string source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this StringBuilder source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this char[] source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this byte[] source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this Stream source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this MemoryStream source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this TextReader source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this FileInfo source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this DirectoryInfo source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this Uri source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this HttpContent source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this JsonDocument source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToOrderedCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToOrderedCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToOrderedCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToOrderedCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToOrderedCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToOrderedCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToOrderedCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToOrderedCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToOrderedCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToOrderedCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToOrderedCollection could not complete the requested XML operation.", exception);
        }
    }
}