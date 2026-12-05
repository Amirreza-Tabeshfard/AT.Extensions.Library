using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ExpandElementsExtensions
    {
    public static IEnumerable<XElement> ExpandElements(this XDocument source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XElement source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XNode source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XContainer source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XmlDocument source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XmlElement source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this XmlNode source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this string source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this StringBuilder source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this char[] source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this byte[] source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this Stream source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this MemoryStream source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this TextReader source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this FileInfo source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this Uri source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this HttpResponseMessage source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this HttpContent source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this DirectoryInfo source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this JsonDocument source)
        {
        return ExpandElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExpandElements(this object source)
        {
        return ExpandElementsPrivate(source);
    }

    private static IEnumerable<XElement> ExpandElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ExpandElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExpandElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExpandElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExpandElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExpandElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExpandElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExpandElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExpandElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExpandElements could not complete the requested XML operation.", exception);
        }
    }
}