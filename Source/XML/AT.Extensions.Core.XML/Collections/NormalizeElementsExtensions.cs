using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class NormalizeElementsExtensions
    {
    public static IEnumerable<XElement> NormalizeElements(this XDocument source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XElement source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XNode source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XContainer source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XmlDocument source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XmlElement source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this XmlNode source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this string source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this StringBuilder source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this char[] source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this byte[] source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this Stream source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this MemoryStream source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this TextReader source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this FileInfo source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this Uri source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this HttpResponseMessage source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this HttpContent source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this DirectoryInfo source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this JsonDocument source)
        {
        return NormalizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> NormalizeElements(this object source)
        {
        return NormalizeElementsPrivate(source);
    }

    private static IEnumerable<XElement> NormalizeElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for NormalizeElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to NormalizeElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for NormalizeElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for NormalizeElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during NormalizeElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before NormalizeElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by NormalizeElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation NormalizeElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("NormalizeElements could not complete the requested XML operation.", exception);
        }
    }
}