using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToListOfNestedElementsExtensions
    {
    public static List<XElement> ConvertXmlToListOfNestedElements(this object source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XDocument source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XElement source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XNode source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XContainer source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XmlDocument source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XmlElement source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this XmlNode source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this string source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this StringBuilder source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this char[] source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this byte[] source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this Stream source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this MemoryStream source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this TextReader source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this FileInfo source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this DirectoryInfo source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this Uri source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this HttpResponseMessage source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this HttpContent source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this JsonDocument source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfNestedElements(this IEnumerable<XElement> source)
        {
        return ConvertXmlToListOfNestedElementsPrivate(source);
    }

    private static List<XElement> ConvertXmlToListOfNestedElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToListOfNestedElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToListOfNestedElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToListOfNestedElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToListOfNestedElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToListOfNestedElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToListOfNestedElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToListOfNestedElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToListOfNestedElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToListOfNestedElements could not complete the requested XML operation.", exception);
        }
    }
}