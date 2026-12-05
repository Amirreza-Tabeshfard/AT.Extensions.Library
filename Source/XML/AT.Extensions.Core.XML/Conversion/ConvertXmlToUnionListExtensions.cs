using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToUnionListExtensions
    {
    public static List<XElement> ConvertXmlToUnionList(this object source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XDocument source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XElement source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XNode source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XContainer source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XmlDocument source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XmlElement source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this XmlNode source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this string source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this StringBuilder source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this char[] source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this byte[] source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this Stream source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this MemoryStream source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this TextReader source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this FileInfo source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this DirectoryInfo source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this Uri source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this HttpResponseMessage source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this HttpContent source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this JsonDocument source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUnionList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToUnionListPrivate(source);
    }

    private static List<XElement> ConvertXmlToUnionListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToUnionList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToUnionList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToUnionList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToUnionList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToUnionList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToUnionList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToUnionList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToUnionList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToUnionList could not complete the requested XML operation.", exception);
        }
    }
}