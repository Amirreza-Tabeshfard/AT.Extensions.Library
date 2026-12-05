using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToMergedListExtensions
    {
    public static List<XElement> ConvertXmlToMergedList(this object source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XDocument source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XElement source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XNode source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XContainer source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XmlDocument source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XmlElement source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this XmlNode source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this string source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this StringBuilder source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this char[] source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this byte[] source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this Stream source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this MemoryStream source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this TextReader source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this FileInfo source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this DirectoryInfo source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this Uri source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this HttpResponseMessage source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this HttpContent source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this JsonDocument source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToMergedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToMergedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToMergedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToMergedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToMergedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToMergedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToMergedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToMergedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToMergedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToMergedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToMergedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToMergedList could not complete the requested XML operation.", exception);
        }
    }
}