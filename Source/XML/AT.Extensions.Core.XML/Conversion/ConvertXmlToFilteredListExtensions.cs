using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToFilteredListExtensions
    {
    public static List<XElement> ConvertXmlToFilteredList(this object source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XDocument source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XElement source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XNode source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XContainer source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XmlDocument source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XmlElement source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this XmlNode source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this string source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this StringBuilder source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this char[] source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this byte[] source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this Stream source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this MemoryStream source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this TextReader source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this FileInfo source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this DirectoryInfo source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this Uri source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this HttpResponseMessage source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this HttpContent source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this JsonDocument source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFilteredList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToFilteredListPrivate(source);
    }

    private static List<XElement> ConvertXmlToFilteredListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToFilteredList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToFilteredList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToFilteredList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToFilteredList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToFilteredList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToFilteredList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToFilteredList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToFilteredList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToFilteredList could not complete the requested XML operation.", exception);
        }
    }
}