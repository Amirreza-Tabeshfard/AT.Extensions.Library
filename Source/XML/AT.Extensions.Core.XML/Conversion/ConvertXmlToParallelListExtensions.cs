using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToParallelListExtensions
    {
    public static List<XElement> ConvertXmlToParallelList(this object source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XDocument source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XElement source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XNode source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XContainer source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XmlDocument source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XmlElement source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this XmlNode source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this string source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this StringBuilder source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this char[] source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this byte[] source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this Stream source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this MemoryStream source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this TextReader source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this FileInfo source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this DirectoryInfo source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this Uri source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this HttpResponseMessage source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this HttpContent source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this JsonDocument source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    public static List<XElement> ConvertXmlToParallelList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToParallelListPrivate(source);
    }

    private static List<XElement> ConvertXmlToParallelListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToParallelList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToParallelList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToParallelList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToParallelList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToParallelList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToParallelList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToParallelList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToParallelList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToParallelList could not complete the requested XML operation.", exception);
        }
    }
}