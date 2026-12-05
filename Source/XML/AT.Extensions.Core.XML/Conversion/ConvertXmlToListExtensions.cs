using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToListExtensions
    {
    public static List<XElement> ConvertXmlToList(this object source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XDocument source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XElement source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XNode source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XContainer source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XmlDocument source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XmlElement source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this XmlNode source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this string source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this StringBuilder source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this char[] source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this byte[] source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this Stream source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this MemoryStream source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this TextReader source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this FileInfo source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this DirectoryInfo source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this Uri source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this HttpResponseMessage source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this HttpContent source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this JsonDocument source)
        {
        return ConvertXmlToListPrivate(source);
    }

    public static List<XElement> ConvertXmlToList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToListPrivate(source);
    }

    private static List<XElement> ConvertXmlToListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToList could not complete the requested XML operation.", exception);
        }
    }
}