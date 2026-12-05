using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToExpandedListExtensions
    {
    public static List<XElement> ConvertXmlToExpandedList(this object source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XDocument source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XElement source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XNode source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XContainer source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XmlDocument source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XmlElement source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this XmlNode source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this string source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this StringBuilder source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this char[] source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this byte[] source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this Stream source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this MemoryStream source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this TextReader source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this FileInfo source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this DirectoryInfo source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this Uri source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this HttpResponseMessage source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this HttpContent source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this JsonDocument source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToExpandedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToExpandedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToExpandedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToExpandedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToExpandedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToExpandedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToExpandedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToExpandedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToExpandedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToExpandedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToExpandedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToExpandedList could not complete the requested XML operation.", exception);
        }
    }
}