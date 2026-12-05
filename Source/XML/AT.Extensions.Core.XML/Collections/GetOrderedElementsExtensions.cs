using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetOrderedElementsExtensions
    {
    public static IEnumerable<XElement> GetOrderedElements(this XDocument source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XElement source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XNode source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XContainer source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XmlDocument source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XmlElement source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this XmlNode source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this string source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this StringBuilder source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this char[] source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this byte[] source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this Stream source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this MemoryStream source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this TextReader source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this FileInfo source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this Uri source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this HttpResponseMessage source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this HttpContent source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this DirectoryInfo source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this JsonDocument source)
        {
        return GetOrderedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetOrderedElements(this object source)
        {
        return GetOrderedElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetOrderedElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .OrderBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetOrderedElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetOrderedElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetOrderedElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetOrderedElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetOrderedElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetOrderedElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetOrderedElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetOrderedElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetOrderedElements could not complete the requested XML operation.", exception);
        }
    }
}