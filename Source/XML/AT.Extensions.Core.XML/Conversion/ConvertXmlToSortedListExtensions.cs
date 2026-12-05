using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedListExtensions
    {
    public static SortedList<string, XElement> ConvertXmlToSortedList(this object source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XDocument source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XElement source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XNode source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XContainer source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XmlDocument source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XmlElement source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this XmlNode source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this string source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this StringBuilder source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this char[] source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this byte[] source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this Stream source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this MemoryStream source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this TextReader source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this FileInfo source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this DirectoryInfo source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this Uri source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this HttpResponseMessage source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this HttpContent source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this JsonDocument source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ConvertXmlToSortedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSortedListPrivate(source);
    }

    private static SortedList<string, XElement> ConvertXmlToSortedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedList could not complete the requested XML operation.", exception);
        }
    }
}