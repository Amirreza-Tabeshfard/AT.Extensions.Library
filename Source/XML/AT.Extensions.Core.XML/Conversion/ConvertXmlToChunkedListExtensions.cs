using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToChunkedListExtensions
    {
    public static List<XElement> ConvertXmlToChunkedList(this object source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XDocument source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XElement source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XNode source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XContainer source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XmlDocument source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XmlElement source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this XmlNode source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this string source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this StringBuilder source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this char[] source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this byte[] source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this Stream source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this MemoryStream source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this TextReader source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this FileInfo source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this DirectoryInfo source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this Uri source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this HttpResponseMessage source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this HttpContent source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this JsonDocument source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToChunkedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToChunkedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToChunkedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToChunkedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToChunkedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToChunkedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToChunkedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToChunkedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToChunkedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToChunkedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToChunkedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToChunkedList could not complete the requested XML operation.", exception);
        }
    }
}