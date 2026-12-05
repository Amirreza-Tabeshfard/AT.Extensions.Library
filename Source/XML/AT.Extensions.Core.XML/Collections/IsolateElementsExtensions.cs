using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class IsolateElementsExtensions
    {
    public static IEnumerable<XElement> IsolateElements(this XDocument source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XElement source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XNode source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XContainer source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XmlDocument source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XmlElement source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this XmlNode source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this string source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this StringBuilder source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this char[] source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this byte[] source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this Stream source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this MemoryStream source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this TextReader source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this FileInfo source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this Uri source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this HttpResponseMessage source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this HttpContent source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this DirectoryInfo source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this JsonDocument source)
        {
        return IsolateElementsPrivate(source);
    }

    public static IEnumerable<XElement> IsolateElements(this object source)
        {
        return IsolateElementsPrivate(source);
    }

    private static IEnumerable<XElement> IsolateElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for IsolateElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsolateElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsolateElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsolateElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsolateElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsolateElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsolateElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsolateElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsolateElements could not complete the requested XML operation.", exception);
        }
    }
}