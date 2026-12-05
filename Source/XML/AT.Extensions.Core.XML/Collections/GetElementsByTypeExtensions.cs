using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementsByTypeExtensions
    {
    public static IEnumerable<XElement> GetElementsByType(this XDocument source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XElement source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XNode source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XContainer source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XmlDocument source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XmlElement source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this XmlNode source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this string source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this StringBuilder source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this char[] source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this byte[] source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this Stream source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this MemoryStream source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this TextReader source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this FileInfo source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this Uri source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this HttpResponseMessage source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this HttpContent source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this DirectoryInfo source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this JsonDocument source)
        {
        return GetElementsByTypePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByType(this object source)
        {
        return GetElementsByTypePrivate(source);
    }

    private static IEnumerable<XElement> GetElementsByTypePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementsByType was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsByType is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsByType.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsByType.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsByType.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsByType completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsByType.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsByType could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsByType could not complete the requested XML operation.", exception);
        }
    }
}