using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToIndexedListExtensions
    {
    public static List<XElement> ConvertXmlToIndexedList(this object source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XDocument source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XElement source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XNode source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XContainer source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XmlDocument source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XmlElement source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this XmlNode source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this string source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this StringBuilder source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this char[] source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this byte[] source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this Stream source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this MemoryStream source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this TextReader source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this FileInfo source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this DirectoryInfo source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this Uri source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this HttpResponseMessage source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this HttpContent source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this JsonDocument source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToIndexedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToIndexedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToIndexedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToIndexedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToIndexedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToIndexedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToIndexedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToIndexedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToIndexedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToIndexedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToIndexedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToIndexedList could not complete the requested XML operation.", exception);
        }
    }
}