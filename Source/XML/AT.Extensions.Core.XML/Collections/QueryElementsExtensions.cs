using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class QueryElementsExtensions
    {
    public static IQueryable<XElement> QueryElements(this XDocument source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XElement source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XNode source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XContainer source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XmlDocument source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XmlElement source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this XmlNode source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this string source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this StringBuilder source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this char[] source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this byte[] source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this Stream source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this MemoryStream source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this TextReader source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this FileInfo source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this Uri source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this HttpResponseMessage source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this HttpContent source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this DirectoryInfo source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this JsonDocument source)
        {
        return QueryElementsPrivate(source);
    }

    public static IQueryable<XElement> QueryElements(this object source)
        {
        return QueryElementsPrivate(source);
    }

    private static IQueryable<XElement> QueryElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).AsQueryable();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for QueryElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to QueryElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for QueryElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for QueryElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during QueryElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before QueryElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by QueryElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation QueryElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("QueryElements could not complete the requested XML operation.", exception);
        }
    }
}