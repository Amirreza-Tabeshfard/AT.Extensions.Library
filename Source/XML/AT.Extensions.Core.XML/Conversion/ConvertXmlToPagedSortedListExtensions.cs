using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToPagedSortedListExtensions
    {
    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this object source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XContainer source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XmlDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XmlElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this XmlNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this string source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this StringBuilder source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this char[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this byte[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this Stream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this MemoryStream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this TextReader source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this FileInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this DirectoryInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this Uri source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this HttpResponseMessage source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this HttpContent source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this JsonDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    public static SortedList<string, XElement> ConvertXmlToPagedSortedList(this IEnumerable<XElement> source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedSortedListPrivate(source, pageIndex, pageSize);
    }

    private static SortedList<string, XElement> ConvertXmlToPagedSortedListPrivate(object? __xmlSource, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new SortedList<string, XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize)).Take(Math.Max(1, pageSize)).ToList().GroupBy(__LocalFunction0).ToDictionary(__LocalFunction1, __LocalFunction2), StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
            }
            String __LocalFunction1(IGrouping<String, XElement> g)
                {
            return g.Key;
            }
            XElement __LocalFunction2(IGrouping<String, XElement> g)
                {
            return g.First();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToPagedSortedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToPagedSortedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToPagedSortedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToPagedSortedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToPagedSortedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToPagedSortedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToPagedSortedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToPagedSortedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToPagedSortedList could not complete the requested XML operation.", exception);
        }
    }
}