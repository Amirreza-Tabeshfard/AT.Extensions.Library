using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToPagedListExtensions
    {
    public static List<XElement> ConvertXmlToPagedList(this object source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XContainer source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XmlDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XmlElement source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this XmlNode source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this string source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this StringBuilder source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this char[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this byte[] source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this Stream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this MemoryStream source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this TextReader source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this FileInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this DirectoryInfo source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this Uri source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this HttpResponseMessage source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this HttpContent source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this JsonDocument source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    public static List<XElement> ConvertXmlToPagedList(this IEnumerable<XElement> source, int pageIndex = 0, int pageSize = 20)
        {
        return ConvertXmlToPagedListPrivate(source, pageIndex, pageSize);
    }

    private static List<XElement> ConvertXmlToPagedListPrivate(object? __xmlSource, int pageIndex, int pageSize)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize)).Take(Math.Max(1, pageSize)).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToPagedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToPagedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToPagedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToPagedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToPagedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToPagedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToPagedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToPagedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToPagedList could not complete the requested XML operation.", exception);
        }
    }
}