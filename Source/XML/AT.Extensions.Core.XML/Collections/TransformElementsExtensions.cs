using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class TransformElementsExtensions
    {
    public static IEnumerable<XElement> TransformElements(this XDocument source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XElement source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XNode source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XContainer source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XmlDocument source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XmlElement source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this XmlNode source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this string source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this StringBuilder source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this char[] source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this byte[] source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this Stream source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this MemoryStream source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this TextReader source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this FileInfo source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this Uri source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this HttpResponseMessage source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this HttpContent source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this DirectoryInfo source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this JsonDocument source)
        {
        return TransformElementsPrivate(source);
    }

    public static IEnumerable<XElement> TransformElements(this object source)
        {
        return TransformElementsPrivate(source);
    }

    private static IEnumerable<XElement> TransformElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for TransformElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to TransformElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for TransformElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for TransformElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during TransformElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before TransformElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by TransformElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation TransformElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("TransformElements could not complete the requested XML operation.", exception);
        }
    }
}