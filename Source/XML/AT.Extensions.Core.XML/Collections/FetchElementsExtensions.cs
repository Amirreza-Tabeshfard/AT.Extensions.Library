using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FetchElementsExtensions
    {
    public static IEnumerable<XElement> FetchElements(this XDocument source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XElement source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XNode source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XContainer source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XmlDocument source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XmlElement source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this XmlNode source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this string source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this StringBuilder source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this char[] source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this byte[] source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this Stream source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this MemoryStream source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this TextReader source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this FileInfo source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this Uri source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this HttpResponseMessage source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this HttpContent source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this DirectoryInfo source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this JsonDocument source)
        {
        return FetchElementsPrivate(source);
    }

    public static IEnumerable<XElement> FetchElements(this object source)
        {
        return FetchElementsPrivate(source);
    }

    private static IEnumerable<XElement> FetchElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for FetchElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FetchElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FetchElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FetchElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FetchElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FetchElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FetchElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FetchElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FetchElements could not complete the requested XML operation.", exception);
        }
    }
}