using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedCollectionWithTransformExtensions
    {
    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this object source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XDocument source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XElement source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XNode source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XContainer source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XmlDocument source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XmlElement source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this XmlNode source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this string source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this StringBuilder source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this char[] source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this byte[] source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this Stream source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this MemoryStream source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this TextReader source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this FileInfo source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this DirectoryInfo source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this Uri source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this HttpResponseMessage source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this HttpContent source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this JsonDocument source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    public static List<XElement> ConvertXmlToSortedCollectionWithTransform(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSortedCollectionWithTransformPrivate(source);
    }

    private static List<XElement> ConvertXmlToSortedCollectionWithTransformPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedCollectionWithTransform was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedCollectionWithTransform is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedCollectionWithTransform.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedCollectionWithTransform.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedCollectionWithTransform.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedCollectionWithTransform completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedCollectionWithTransform.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedCollectionWithTransform could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedCollectionWithTransform could not complete the requested XML operation.", exception);
        }
    }
}