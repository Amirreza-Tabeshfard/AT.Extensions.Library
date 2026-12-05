using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToQueryableExtensions
    {
    public static IQueryable<XElement> ConvertXmlToQueryable(this object source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XDocument source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XElement source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XNode source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XContainer source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XmlDocument source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XmlElement source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this XmlNode source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this string source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this StringBuilder source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this char[] source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this byte[] source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this Stream source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this MemoryStream source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this TextReader source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this FileInfo source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this DirectoryInfo source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this Uri source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this HttpResponseMessage source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this HttpContent source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this JsonDocument source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    public static IQueryable<XElement> ConvertXmlToQueryable(this IEnumerable<XElement> source)
        {
        return ConvertXmlToQueryablePrivate(source);
    }

    private static IQueryable<XElement> ConvertXmlToQueryablePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().AsQueryable();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToQueryable was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToQueryable is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToQueryable.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToQueryable.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToQueryable.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToQueryable completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToQueryable.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToQueryable could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToQueryable could not complete the requested XML operation.", exception);
        }
    }
}