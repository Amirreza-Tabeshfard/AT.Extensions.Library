using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToOrderedListExtensions
    {
    public static List<XElement> ConvertXmlToOrderedList(this object source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XDocument source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XElement source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XNode source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XContainer source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XmlDocument source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XmlElement source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this XmlNode source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this string source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this StringBuilder source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this char[] source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this byte[] source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this Stream source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this MemoryStream source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this TextReader source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this FileInfo source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this DirectoryInfo source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this Uri source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this HttpResponseMessage source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this HttpContent source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this JsonDocument source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToOrderedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToOrderedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToOrderedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToOrderedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToOrderedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToOrderedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToOrderedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToOrderedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToOrderedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToOrderedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToOrderedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToOrderedList could not complete the requested XML operation.", exception);
        }
    }
}