using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToBatchCollectionExtensions
    {
    public static List<XElement> ConvertXmlToBatchCollection(this object source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XDocument source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XElement source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XNode source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XContainer source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XmlDocument source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XmlElement source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this XmlNode source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this string source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this StringBuilder source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this char[] source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this byte[] source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this Stream source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this MemoryStream source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this TextReader source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this FileInfo source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this DirectoryInfo source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this Uri source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this HttpContent source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this JsonDocument source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToBatchCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToBatchCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToBatchCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToBatchCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToBatchCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToBatchCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToBatchCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToBatchCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToBatchCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToBatchCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToBatchCollection could not complete the requested XML operation.", exception);
        }
    }
}