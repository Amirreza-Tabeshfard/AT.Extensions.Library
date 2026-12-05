using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSegmentedListExtensions
    {
    public static List<XElement> ConvertXmlToSegmentedList(this object source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XDocument source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XElement source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XNode source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XContainer source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XmlDocument source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XmlElement source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this XmlNode source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this string source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this StringBuilder source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this char[] source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this byte[] source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this Stream source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this MemoryStream source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this TextReader source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this FileInfo source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this DirectoryInfo source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this Uri source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this HttpResponseMessage source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this HttpContent source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this JsonDocument source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToSegmentedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSegmentedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToSegmentedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSegmentedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSegmentedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSegmentedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSegmentedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSegmentedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSegmentedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSegmentedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSegmentedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSegmentedList could not complete the requested XML operation.", exception);
        }
    }
}