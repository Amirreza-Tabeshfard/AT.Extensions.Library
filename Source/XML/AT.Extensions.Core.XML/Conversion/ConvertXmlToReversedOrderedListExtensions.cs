using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToReversedOrderedListExtensions
    {
    public static List<XElement> ConvertXmlToReversedOrderedList(this object source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XDocument source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XElement source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XNode source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XContainer source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XmlDocument source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XmlElement source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this XmlNode source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this string source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this StringBuilder source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this char[] source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this byte[] source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this Stream source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this MemoryStream source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this TextReader source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this FileInfo source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this DirectoryInfo source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this Uri source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this HttpResponseMessage source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this HttpContent source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this JsonDocument source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedOrderedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToReversedOrderedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToReversedOrderedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().AsEnumerable().Reverse().ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToReversedOrderedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToReversedOrderedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToReversedOrderedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToReversedOrderedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToReversedOrderedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToReversedOrderedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToReversedOrderedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToReversedOrderedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToReversedOrderedList could not complete the requested XML operation.", exception);
        }
    }
}