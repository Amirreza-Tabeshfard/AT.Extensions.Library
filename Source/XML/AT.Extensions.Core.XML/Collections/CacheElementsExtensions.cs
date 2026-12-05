using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CacheElementsExtensions
    {
    public static IEnumerable<XElement> CacheElements(this XDocument source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XElement source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XNode source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XContainer source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XmlDocument source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XmlElement source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this XmlNode source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this string source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this StringBuilder source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this char[] source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this byte[] source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this Stream source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this MemoryStream source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this TextReader source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this FileInfo source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this Uri source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this HttpResponseMessage source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this HttpContent source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this DirectoryInfo source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this JsonDocument source)
        {
        return CacheElementsPrivate(source);
    }

    public static IEnumerable<XElement> CacheElements(this object source)
        {
        return CacheElementsPrivate(source);
    }

    private static IEnumerable<XElement> CacheElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).ToArray();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CacheElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CacheElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CacheElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CacheElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CacheElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CacheElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CacheElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CacheElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CacheElements could not complete the requested XML operation.", exception);
        }
    }
}