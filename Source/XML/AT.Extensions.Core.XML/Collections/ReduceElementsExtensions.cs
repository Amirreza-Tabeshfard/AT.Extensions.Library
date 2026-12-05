using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ReduceElementsExtensions
    {
    public static IEnumerable<XElement> ReduceElements(this XDocument source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XElement source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XNode source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XContainer source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XmlDocument source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XmlElement source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this XmlNode source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this string source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this StringBuilder source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this char[] source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this byte[] source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this Stream source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this MemoryStream source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this TextReader source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this FileInfo source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this Uri source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this HttpResponseMessage source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this HttpContent source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this DirectoryInfo source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this JsonDocument source)
        {
        return ReduceElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReduceElements(this object source)
        {
        return ReduceElementsPrivate(source);
    }

    private static IEnumerable<XElement> ReduceElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ReduceElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReduceElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReduceElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReduceElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReduceElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReduceElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReduceElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReduceElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReduceElements could not complete the requested XML operation.", exception);
        }
    }
}