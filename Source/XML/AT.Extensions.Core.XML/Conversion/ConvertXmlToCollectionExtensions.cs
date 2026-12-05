using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToCollectionExtensions
    {
    public static List<XElement> ConvertXmlToCollection(this object source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XDocument source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XElement source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XNode source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XContainer source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XmlDocument source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XmlElement source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this XmlNode source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this string source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this StringBuilder source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this char[] source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this byte[] source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this Stream source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this MemoryStream source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this TextReader source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this FileInfo source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this DirectoryInfo source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this Uri source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this HttpContent source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this JsonDocument source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToCollection could not complete the requested XML operation.", exception);
        }
    }
}