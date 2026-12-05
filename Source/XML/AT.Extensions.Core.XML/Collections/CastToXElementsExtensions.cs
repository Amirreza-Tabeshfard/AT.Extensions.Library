using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CastToXElementsExtensions
    {
    public static IEnumerable<XElement> CastToXElements(this XDocument source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XElement source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XNode source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XContainer source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XmlDocument source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XmlElement source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this XmlNode source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this string source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this StringBuilder source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this char[] source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this byte[] source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this Stream source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this MemoryStream source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this TextReader source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this FileInfo source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this Uri source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this HttpResponseMessage source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this HttpContent source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this DirectoryInfo source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this JsonDocument source)
        {
        return CastToXElementsPrivate(source);
    }

    public static IEnumerable<XElement> CastToXElements(this object source)
        {
        return CastToXElementsPrivate(source);
    }

    private static IEnumerable<XElement> CastToXElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for CastToXElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CastToXElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CastToXElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CastToXElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CastToXElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CastToXElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CastToXElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CastToXElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CastToXElements could not complete the requested XML operation.", exception);
        }
    }
}