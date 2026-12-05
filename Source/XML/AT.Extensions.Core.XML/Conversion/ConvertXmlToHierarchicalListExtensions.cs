using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToHierarchicalListExtensions
    {
    public static List<XElement> ConvertXmlToHierarchicalList(this object source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XDocument source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XElement source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XNode source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XContainer source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XmlDocument source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XmlElement source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this XmlNode source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this string source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this StringBuilder source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this char[] source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this byte[] source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this Stream source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this MemoryStream source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this TextReader source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this FileInfo source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this DirectoryInfo source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this Uri source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this HttpResponseMessage source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this HttpContent source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this JsonDocument source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    public static List<XElement> ConvertXmlToHierarchicalList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToHierarchicalListPrivate(source);
    }

    private static List<XElement> ConvertXmlToHierarchicalListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToHierarchicalList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToHierarchicalList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToHierarchicalList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToHierarchicalList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToHierarchicalList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToHierarchicalList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToHierarchicalList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToHierarchicalList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToHierarchicalList could not complete the requested XML operation.", exception);
        }
    }
}