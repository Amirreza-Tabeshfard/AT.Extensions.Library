using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetRootElementsExtensions
    {
    public static IEnumerable<XElement> GetRootElements(this XDocument source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XElement source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XNode source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XContainer source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XmlDocument source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XmlElement source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this XmlNode source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this string source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this StringBuilder source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this char[] source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this byte[] source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this Stream source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this MemoryStream source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this TextReader source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this FileInfo source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this Uri source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this HttpResponseMessage source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this HttpContent source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this DirectoryInfo source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this JsonDocument source)
        {
        return GetRootElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetRootElements(this object source)
        {
        return GetRootElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetRootElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetRootElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetRootElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetRootElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetRootElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetRootElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetRootElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetRootElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetRootElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetRootElements could not complete the requested XML operation.", exception);
        }
    }
}