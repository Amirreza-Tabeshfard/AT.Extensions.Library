using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class UnionElementsExtensions
    {
    public static IEnumerable<XElement> UnionElements(this XDocument source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XElement source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XNode source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XContainer source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XmlDocument source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XmlElement source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this XmlNode source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this string source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this StringBuilder source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this char[] source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this byte[] source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this Stream source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this MemoryStream source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this TextReader source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this FileInfo source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this Uri source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this HttpResponseMessage source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this HttpContent source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this DirectoryInfo source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this JsonDocument source)
        {
        return UnionElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnionElements(this object source)
        {
        return UnionElementsPrivate(source);
    }

    private static IEnumerable<XElement> UnionElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for UnionElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to UnionElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for UnionElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for UnionElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during UnionElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before UnionElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by UnionElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation UnionElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("UnionElements could not complete the requested XML operation.", exception);
        }
    }
}