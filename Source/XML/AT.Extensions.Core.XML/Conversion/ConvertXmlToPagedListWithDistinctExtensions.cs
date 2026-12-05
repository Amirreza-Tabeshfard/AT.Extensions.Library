using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToPagedListWithDistinctExtensions
    {
    public static List<XElement> ConvertXmlToPagedListWithDistinct(this object source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XContainer source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XmlDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XmlElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this XmlNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this string source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this StringBuilder source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this char[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this byte[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this Stream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this MemoryStream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this TextReader source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this FileInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this DirectoryInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this Uri source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this HttpResponseMessage source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this HttpContent source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this JsonDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedListWithDistinct(this IEnumerable<XElement> source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListWithDistinctPrivate(source, pageIndex, pageSize);
    }

    private static List<XElement> ConvertXmlToPagedListWithDistinctPrivate(object? __xmlSource, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize)).Take(Math.Max(1, pageSize)).ToList().GroupBy(__LocalFunction0).Select(__LocalFunction1).ToList();

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
            }
            XElement __LocalFunction1(IGrouping<String, XElement> g)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToPagedListWithDistinct was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToPagedListWithDistinct is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToPagedListWithDistinct.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToPagedListWithDistinct.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToPagedListWithDistinct.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToPagedListWithDistinct completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToPagedListWithDistinct.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToPagedListWithDistinct could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToPagedListWithDistinct could not complete the requested XML operation.", exception);
        }
    }
}