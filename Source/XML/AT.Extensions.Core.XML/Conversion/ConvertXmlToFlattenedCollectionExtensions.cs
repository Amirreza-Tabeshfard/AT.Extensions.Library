using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToFlattenedCollectionExtensions
    {
    public static List<XElement> ConvertXmlToFlattenedCollection(this object source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XDocument source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XElement source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XNode source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XContainer source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XmlDocument source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XmlElement source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this XmlNode source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this string source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this StringBuilder source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this char[] source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this byte[] source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this Stream source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this MemoryStream source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this TextReader source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this FileInfo source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this DirectoryInfo source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this Uri source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this HttpContent source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this JsonDocument source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToFlattenedCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToFlattenedCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToFlattenedCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToFlattenedCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToFlattenedCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToFlattenedCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToFlattenedCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToFlattenedCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToFlattenedCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToFlattenedCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToFlattenedCollection could not complete the requested XML operation.", exception);
        }
    }
}