using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SanitizeElementsExtensions
    {
    public static IEnumerable<XElement> SanitizeElements(this XDocument source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XElement source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XNode source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XContainer source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XmlDocument source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XmlElement source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this XmlNode source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this string source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this StringBuilder source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this char[] source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this byte[] source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this Stream source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this MemoryStream source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this TextReader source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this FileInfo source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this Uri source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this HttpResponseMessage source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this HttpContent source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this DirectoryInfo source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this JsonDocument source)
        {
        return SanitizeElementsPrivate(source);
    }

    public static IEnumerable<XElement> SanitizeElements(this object source)
        {
        return SanitizeElementsPrivate(source);
    }

    private static IEnumerable<XElement> SanitizeElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for SanitizeElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SanitizeElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SanitizeElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SanitizeElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SanitizeElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SanitizeElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SanitizeElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SanitizeElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SanitizeElements could not complete the requested XML operation.", exception);
        }
    }
}