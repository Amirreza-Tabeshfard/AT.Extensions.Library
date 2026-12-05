using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetNodesFromElementsExtensions
    {
    public static IEnumerable<XElement> GetNodesFromElements(this XDocument source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XElement source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XNode source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XContainer source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XmlDocument source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XmlElement source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this XmlNode source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this string source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this StringBuilder source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this char[] source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this byte[] source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this Stream source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this MemoryStream source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this TextReader source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this FileInfo source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this Uri source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this HttpResponseMessage source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this HttpContent source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this DirectoryInfo source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this JsonDocument source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetNodesFromElements(this object source)
        {
        return GetNodesFromElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetNodesFromElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetNodesFromElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetNodesFromElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetNodesFromElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetNodesFromElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetNodesFromElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetNodesFromElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetNodesFromElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetNodesFromElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetNodesFromElements could not complete the requested XML operation.", exception);
        }
    }
}