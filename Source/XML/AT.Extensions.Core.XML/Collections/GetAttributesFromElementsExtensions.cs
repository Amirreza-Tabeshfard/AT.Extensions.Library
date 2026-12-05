using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetAttributesFromElementsExtensions
    {
    public static IEnumerable<XAttribute> GetAttributesFromElements(this XDocument source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XElement source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XNode source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XContainer source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XmlDocument source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XmlElement source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this XmlNode source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this string source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this StringBuilder source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this char[] source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this byte[] source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this Stream source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this MemoryStream source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this TextReader source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this FileInfo source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this Uri source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this HttpResponseMessage source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this HttpContent source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this DirectoryInfo source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this JsonDocument source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    public static IEnumerable<XAttribute> GetAttributesFromElements(this object source)
        {
        return GetAttributesFromElementsPrivate(source);
    }

    private static IEnumerable<XAttribute> GetAttributesFromElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributesFromElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributesFromElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributesFromElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributesFromElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributesFromElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributesFromElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributesFromElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributesFromElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributesFromElements could not complete the requested XML operation.", exception);
        }
    }
}