using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FilterElementsByNamespaceExtensions
    {
    public static IEnumerable<string> FilterElementsByNamespace(this XDocument source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XElement source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XNode source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XContainer source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XmlDocument source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XmlElement source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this XmlNode source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this string source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this StringBuilder source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this char[] source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this byte[] source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this Stream source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this MemoryStream source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this TextReader source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this FileInfo source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this Uri source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this HttpResponseMessage source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this HttpContent source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this DirectoryInfo source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this JsonDocument source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    public static IEnumerable<string> FilterElementsByNamespace(this object source)
        {
        return FilterElementsByNamespacePrivate(source);
    }

    private static IEnumerable<string> FilterElementsByNamespacePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for FilterElementsByNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FilterElementsByNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FilterElementsByNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FilterElementsByNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FilterElementsByNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FilterElementsByNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FilterElementsByNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FilterElementsByNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FilterElementsByNamespace could not complete the requested XML operation.", exception);
        }
    }
}