using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedAndGroupedListExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this object source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XDocument source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XElement source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XNode source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XContainer source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XmlDocument source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XmlElement source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this XmlNode source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this string source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this StringBuilder source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this char[] source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this byte[] source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this Stream source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this MemoryStream source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this TextReader source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this FileInfo source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this DirectoryInfo source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this Uri source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this HttpResponseMessage source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this HttpContent source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this JsonDocument source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSortedAndGroupedListPrivate(source);
    }

    private static IEnumerable<IGrouping<string, XElement>> ConvertXmlToSortedAndGroupedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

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
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedAndGroupedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedAndGroupedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedAndGroupedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedAndGroupedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedAndGroupedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedAndGroupedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedAndGroupedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedAndGroupedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedAndGroupedList could not complete the requested XML operation.", exception);
        }
    }
}