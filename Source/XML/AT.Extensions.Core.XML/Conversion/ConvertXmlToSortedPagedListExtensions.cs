using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedPagedListExtensions
    {
    public static List<XElement> ConvertXmlToSortedPagedList(this object source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XContainer source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XmlDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XmlElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this XmlNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this string source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this StringBuilder source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this char[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this byte[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this Stream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this MemoryStream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this TextReader source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this FileInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this DirectoryInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this Uri source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this HttpResponseMessage source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this HttpContent source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this JsonDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToSortedPagedList(this IEnumerable<XElement> source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToSortedPagedListPrivate(source, pageIndex, pageSize);
    }

    private static List<XElement> ConvertXmlToSortedPagedListPrivate(object? __xmlSource, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize)).Take(Math.Max(1, pageSize)).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedPagedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedPagedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedPagedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedPagedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedPagedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedPagedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedPagedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedPagedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedPagedList could not complete the requested XML operation.", exception);
        }
    }
}