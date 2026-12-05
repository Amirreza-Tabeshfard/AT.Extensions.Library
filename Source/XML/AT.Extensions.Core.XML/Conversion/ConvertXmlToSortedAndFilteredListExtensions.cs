using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedAndFilteredListExtensions
    {
    public static List<XElement> ConvertXmlToSortedAndFilteredList(this object source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XDocument source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XElement source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XNode source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XContainer source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XmlDocument source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XmlElement source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this XmlNode source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this string source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this StringBuilder source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this char[] source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this byte[] source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this Stream source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this MemoryStream source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this TextReader source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this FileInfo source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this DirectoryInfo source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this Uri source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this HttpResponseMessage source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this HttpContent source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this JsonDocument source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedAndFilteredList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSortedAndFilteredListPrivate(source);
    }

    private static List<XElement> ConvertXmlToSortedAndFilteredListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedAndFilteredList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedAndFilteredList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedAndFilteredList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedAndFilteredList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedAndFilteredList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedAndFilteredList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedAndFilteredList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedAndFilteredList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedAndFilteredList could not complete the requested XML operation.", exception);
        }
    }
}