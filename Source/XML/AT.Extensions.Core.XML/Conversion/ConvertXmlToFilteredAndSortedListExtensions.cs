using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToFilteredAndSortedListExtensions
    {
    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this object source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XDocument source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XElement source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XNode source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XContainer source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XmlDocument source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XmlElement source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this XmlNode source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this string source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this StringBuilder source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this char[] source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this byte[] source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this Stream source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this MemoryStream source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this TextReader source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this FileInfo source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this DirectoryInfo source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this Uri source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this HttpResponseMessage source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this HttpContent source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this JsonDocument source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToFilteredAndSortedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToFilteredAndSortedListPrivate(source);
    }

    private static SortedList<string, XElement> ConvertXmlToFilteredAndSortedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new SortedList<string, XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().GroupBy(__LocalFunction0).ToDictionary(__LocalFunction1, __LocalFunction2), StringComparer.OrdinalIgnoreCase);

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
            throw new InvalidOperationException("A required argument for ConvertXmlToFilteredAndSortedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToFilteredAndSortedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToFilteredAndSortedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToFilteredAndSortedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToFilteredAndSortedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToFilteredAndSortedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToFilteredAndSortedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToFilteredAndSortedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToFilteredAndSortedList could not complete the requested XML operation.", exception);
        }
    }
}