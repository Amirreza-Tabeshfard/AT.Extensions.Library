using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToRangeListExtensions
    {
    public static List<XElement> ConvertXmlToRangeList(this object source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XDocument source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XElement source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XNode source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XContainer source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XmlDocument source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XmlElement source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this XmlNode source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this string source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this StringBuilder source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this char[] source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this byte[] source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this Stream source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this MemoryStream source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this TextReader source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this FileInfo source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this DirectoryInfo source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this Uri source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this HttpResponseMessage source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this HttpContent source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this JsonDocument source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    public static List<XElement> ConvertXmlToRangeList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToRangeListPrivate(source);
    }

    private static List<XElement> ConvertXmlToRangeListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToRangeList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToRangeList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToRangeList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToRangeList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToRangeList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToRangeList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToRangeList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToRangeList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToRangeList could not complete the requested XML operation.", exception);
        }
    }
}