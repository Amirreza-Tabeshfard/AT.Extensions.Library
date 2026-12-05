using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToTransformedListExtensions
    {
    public static List<XElement> ConvertXmlToTransformedList(this object source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XDocument source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XElement source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XNode source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XContainer source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XmlDocument source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XmlElement source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this XmlNode source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this string source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this StringBuilder source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this char[] source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this byte[] source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this Stream source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this MemoryStream source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this TextReader source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this FileInfo source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this DirectoryInfo source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this Uri source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this HttpResponseMessage source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this HttpContent source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this JsonDocument source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToTransformedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToTransformedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToTransformedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToTransformedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToTransformedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToTransformedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToTransformedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToTransformedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToTransformedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToTransformedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToTransformedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToTransformedList could not complete the requested XML operation.", exception);
        }
    }
}