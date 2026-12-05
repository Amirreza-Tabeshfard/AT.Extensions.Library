using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToBatchListExtensions
    {
    public static List<XElement> ConvertXmlToBatchList(this object source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XDocument source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XElement source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XNode source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XContainer source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XmlDocument source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XmlElement source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this XmlNode source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this string source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this StringBuilder source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this char[] source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this byte[] source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this Stream source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this MemoryStream source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this TextReader source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this FileInfo source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this DirectoryInfo source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this Uri source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this HttpResponseMessage source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this HttpContent source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this JsonDocument source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    public static List<XElement> ConvertXmlToBatchList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToBatchListPrivate(source);
    }

    private static List<XElement> ConvertXmlToBatchListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToBatchList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToBatchList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToBatchList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToBatchList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToBatchList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToBatchList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToBatchList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToBatchList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToBatchList could not complete the requested XML operation.", exception);
        }
    }
}