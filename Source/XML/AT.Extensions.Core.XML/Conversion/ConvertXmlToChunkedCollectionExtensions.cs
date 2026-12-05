using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToChunkedCollectionExtensions
    {
    public static List<XElement> ConvertXmlToChunkedCollection(this object source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XDocument source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XElement source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XNode source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XContainer source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XmlDocument source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XmlElement source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this XmlNode source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this string source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this StringBuilder source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this char[] source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this byte[] source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this Stream source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this MemoryStream source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this TextReader source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this FileInfo source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this DirectoryInfo source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this Uri source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this HttpContent source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this JsonDocument source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToChunkedCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToChunkedCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToChunkedCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToChunkedCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToChunkedCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToChunkedCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToChunkedCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToChunkedCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToChunkedCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToChunkedCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToChunkedCollection could not complete the requested XML operation.", exception);
        }
    }
}