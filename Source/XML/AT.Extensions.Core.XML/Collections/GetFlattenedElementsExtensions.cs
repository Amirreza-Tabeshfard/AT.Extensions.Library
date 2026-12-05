using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetFlattenedElementsExtensions
    {
    public static IEnumerable<XElement> GetFlattenedElements(this XDocument source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XElement source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XNode source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XContainer source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XmlDocument source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XmlElement source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this XmlNode source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this string source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this StringBuilder source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this char[] source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this byte[] source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this Stream source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this MemoryStream source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this TextReader source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this FileInfo source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this Uri source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this HttpResponseMessage source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this HttpContent source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this DirectoryInfo source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this JsonDocument source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetFlattenedElements(this object source)
        {
        return GetFlattenedElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetFlattenedElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetFlattenedElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetFlattenedElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetFlattenedElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetFlattenedElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetFlattenedElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetFlattenedElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetFlattenedElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetFlattenedElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetFlattenedElements could not complete the requested XML operation.", exception);
        }
    }
}