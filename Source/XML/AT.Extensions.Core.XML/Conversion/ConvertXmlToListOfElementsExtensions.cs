using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToListOfElementsExtensions
    {
    public static List<XElement> ConvertXmlToListOfElements(this object source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XDocument source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XElement source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XNode source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XContainer source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XmlDocument source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XmlElement source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this XmlNode source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this string source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this StringBuilder source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this char[] source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this byte[] source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this Stream source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this MemoryStream source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this TextReader source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this FileInfo source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this DirectoryInfo source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this Uri source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this HttpResponseMessage source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this HttpContent source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this JsonDocument source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    public static List<XElement> ConvertXmlToListOfElements(this IEnumerable<XElement> source)
        {
        return ConvertXmlToListOfElementsPrivate(source);
    }

    private static List<XElement> ConvertXmlToListOfElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToListOfElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToListOfElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToListOfElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToListOfElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToListOfElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToListOfElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToListOfElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToListOfElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToListOfElements could not complete the requested XML operation.", exception);
        }
    }
}