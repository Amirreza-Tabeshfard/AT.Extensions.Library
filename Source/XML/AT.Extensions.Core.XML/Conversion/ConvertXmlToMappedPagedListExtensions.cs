using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToMappedPagedListExtensions
    {
    public static List<T> ConvertXmlToMappedPagedList<T>(this object source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XDocument source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XElement source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XNode source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XContainer source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XmlDocument source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XmlElement source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this XmlNode source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this string source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this StringBuilder source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this char[] source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this byte[] source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this Stream source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this MemoryStream source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this TextReader source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this FileInfo source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this DirectoryInfo source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this Uri source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this HttpResponseMessage source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this HttpContent source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this JsonDocument source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    public static List<T> ConvertXmlToMappedPagedList<T>(this IEnumerable<XElement> source, Func<XElement, T> selector, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToMappedPagedListPrivate<T>(source, selector, pageIndex, pageSize);
    }

    private static List<T> ConvertXmlToMappedPagedListPrivate<T>(object? __xmlSource, Func<XElement, T> selector, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(selector);
            var size = Math.Max(1, pageSize);
            var offset = Math.Max(0, pageIndex) * size;
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).Skip(offset).Take(size).Select(selector).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToMappedPagedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToMappedPagedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToMappedPagedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToMappedPagedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToMappedPagedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToMappedPagedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToMappedPagedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToMappedPagedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToMappedPagedList could not complete the requested XML operation.", exception);
        }
    }
}