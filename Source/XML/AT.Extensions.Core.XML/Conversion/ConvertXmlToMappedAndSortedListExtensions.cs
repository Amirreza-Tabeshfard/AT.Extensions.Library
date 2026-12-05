using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToMappedAndSortedListExtensions
    {
    public static List<T> ConvertXmlToMappedAndSortedList<T>(this object source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XDocument source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XElement source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XNode source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XContainer source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XmlDocument source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XmlElement source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this XmlNode source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this string source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this StringBuilder source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this char[] source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this byte[] source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this Stream source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this MemoryStream source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this TextReader source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this FileInfo source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this DirectoryInfo source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this Uri source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this HttpResponseMessage source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this HttpContent source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this JsonDocument source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    public static List<T> ConvertXmlToMappedAndSortedList<T>(this IEnumerable<XElement> source, Func<XElement, T> selector)
        {
        return ConvertXmlToMappedAndSortedListPrivate<T>(source, selector);
    }

    private static List<T> ConvertXmlToMappedAndSortedListPrivate<T>(object? __xmlSource, Func<XElement, T> selector)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).Select(selector).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToMappedAndSortedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToMappedAndSortedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToMappedAndSortedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToMappedAndSortedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToMappedAndSortedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToMappedAndSortedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToMappedAndSortedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToMappedAndSortedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToMappedAndSortedList could not complete the requested XML operation.", exception);
        }
    }
}