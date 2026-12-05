using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToGroupedPagedListExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this object source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XContainer source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XmlDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XmlElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this XmlNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this string source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this StringBuilder source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this char[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this byte[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this Stream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this MemoryStream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this TextReader source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this FileInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this DirectoryInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this Uri source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this HttpResponseMessage source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this HttpContent source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this JsonDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedList(this IEnumerable<XElement> source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToGroupedPagedListPrivate(source, pageIndex, pageSize);
    }

    private static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedPagedListPrivate(object? __xmlSource, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize)).Take(Math.Max(1, pageSize)).ToList().GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToGroupedPagedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToGroupedPagedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToGroupedPagedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToGroupedPagedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToGroupedPagedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToGroupedPagedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToGroupedPagedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToGroupedPagedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToGroupedPagedList could not complete the requested XML operation.", exception);
        }
    }
}