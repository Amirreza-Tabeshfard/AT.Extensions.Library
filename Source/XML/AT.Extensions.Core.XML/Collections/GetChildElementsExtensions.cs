using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetChildElementsExtensions
    {
    public static IEnumerable<XElement> GetChildElements(this XDocument source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XElement source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XNode source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XContainer source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XmlDocument source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XmlElement source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this XmlNode source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this string source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this StringBuilder source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this char[] source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this byte[] source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this Stream source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this MemoryStream source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this TextReader source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this FileInfo source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this Uri source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this HttpResponseMessage source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this HttpContent source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this DirectoryInfo source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this JsonDocument source)
        {
        return GetChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetChildElements(this object source)
        {
        return GetChildElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetChildElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetChildElements could not complete the requested XML operation.", exception);
        }
    }
}