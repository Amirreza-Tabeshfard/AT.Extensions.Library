using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToFlattenedListExtensions
    {
    public static List<XElement> ConvertXmlToFlattenedList(this object source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XDocument source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XElement source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XNode source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XContainer source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XmlDocument source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XmlElement source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this XmlNode source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this string source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this StringBuilder source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this char[] source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this byte[] source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this Stream source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this MemoryStream source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this TextReader source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this FileInfo source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this DirectoryInfo source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this Uri source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this HttpResponseMessage source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this HttpContent source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this JsonDocument source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToFlattenedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToFlattenedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToFlattenedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToFlattenedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToFlattenedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToFlattenedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToFlattenedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToFlattenedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToFlattenedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToFlattenedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToFlattenedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToFlattenedList could not complete the requested XML operation.", exception);
        }
    }
}