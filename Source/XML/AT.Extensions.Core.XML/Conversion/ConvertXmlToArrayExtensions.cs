using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToArrayExtensions
    {
    public static XElement[] ConvertXmlToArray(this object source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XDocument source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XElement source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XNode source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XContainer source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XmlDocument source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XmlElement source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this XmlNode source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this string source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this StringBuilder source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this char[] source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this byte[] source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this Stream source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this MemoryStream source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this TextReader source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this FileInfo source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this DirectoryInfo source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this Uri source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this HttpResponseMessage source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this HttpContent source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this JsonDocument source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    public static XElement[] ConvertXmlToArray(this IEnumerable<XElement> source)
        {
        return ConvertXmlToArrayPrivate(source);
    }

    private static XElement[] ConvertXmlToArrayPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().ToArray();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToArray was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToArray is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToArray.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToArray.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToArray.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToArray completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToArray.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToArray could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToArray could not complete the requested XML operation.", exception);
        }
    }
}