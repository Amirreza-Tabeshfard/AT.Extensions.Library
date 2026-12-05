using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetSortedElementsExtensions
    {
    public static IEnumerable<XElement> GetSortedElements(this XDocument source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XElement source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XNode source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XContainer source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XmlDocument source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XmlElement source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this XmlNode source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this string source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this StringBuilder source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this char[] source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this byte[] source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this Stream source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this MemoryStream source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this TextReader source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this FileInfo source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this Uri source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this HttpResponseMessage source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this HttpContent source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this DirectoryInfo source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this JsonDocument source)
        {
        return GetSortedElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetSortedElements(this object source)
        {
        return GetSortedElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetSortedElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetSortedElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetSortedElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetSortedElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetSortedElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetSortedElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetSortedElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetSortedElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetSortedElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetSortedElements could not complete the requested XML operation.", exception);
        }
    }
}