using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToEnumerableExtensions
    {
    public static IEnumerable<XElement> ConvertXmlToEnumerable(this object source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XDocument source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XElement source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XNode source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XContainer source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XmlDocument source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XmlElement source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this XmlNode source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this string source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this StringBuilder source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this char[] source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this byte[] source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this Stream source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this MemoryStream source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this TextReader source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this FileInfo source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this DirectoryInfo source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this Uri source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this HttpResponseMessage source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this HttpContent source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this JsonDocument source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    public static IEnumerable<XElement> ConvertXmlToEnumerable(this IEnumerable<XElement> source)
        {
        return ConvertXmlToEnumerablePrivate(source);
    }

    private static IEnumerable<XElement> ConvertXmlToEnumerablePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToEnumerable was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToEnumerable is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToEnumerable.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToEnumerable.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToEnumerable.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToEnumerable completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToEnumerable.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToEnumerable could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToEnumerable could not complete the requested XML operation.", exception);
        }
    }
}