using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToFilteredCollectionExtensions
    {
    public static List<XElement> ConvertXmlToFilteredCollection(this object source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XDocument source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XElement source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XNode source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XContainer source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XmlDocument source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XmlElement source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this XmlNode source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this string source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this StringBuilder source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this char[] source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this byte[] source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this Stream source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this MemoryStream source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this TextReader source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this FileInfo source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this DirectoryInfo source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this Uri source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this HttpContent source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this JsonDocument source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToFilteredCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToFilteredCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToFilteredCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToFilteredCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToFilteredCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToFilteredCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToFilteredCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToFilteredCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToFilteredCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToFilteredCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToFilteredCollection could not complete the requested XML operation.", exception);
        }
    }
}