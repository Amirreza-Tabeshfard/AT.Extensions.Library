using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToGroupedListExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this object source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XDocument source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XElement source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XNode source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XContainer source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XmlDocument source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XmlElement source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this XmlNode source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this string source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this StringBuilder source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this char[] source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this byte[] source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this Stream source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this MemoryStream source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this TextReader source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this FileInfo source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this DirectoryInfo source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this Uri source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this HttpResponseMessage source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this HttpContent source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this JsonDocument source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToGroupedListPrivate(source);
    }

    private static IEnumerable<IGrouping<string, XElement>> ConvertXmlToGroupedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToGroupedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToGroupedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToGroupedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToGroupedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToGroupedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToGroupedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToGroupedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToGroupedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToGroupedList could not complete the requested XML operation.", exception);
        }
    }
}