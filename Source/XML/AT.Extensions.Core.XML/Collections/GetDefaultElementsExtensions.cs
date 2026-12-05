using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetDefaultElementsExtensions
    {
    public static IEnumerable<XElement> GetDefaultElements(this XDocument source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XElement source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XNode source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XContainer source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XmlDocument source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XmlElement source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this XmlNode source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this string source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this StringBuilder source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this char[] source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this byte[] source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this Stream source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this MemoryStream source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this TextReader source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this FileInfo source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this Uri source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this HttpResponseMessage source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this HttpContent source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this DirectoryInfo source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this JsonDocument source)
        {
        return GetDefaultElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDefaultElements(this object source)
        {
        return GetDefaultElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetDefaultElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetDefaultElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetDefaultElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetDefaultElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetDefaultElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetDefaultElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetDefaultElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetDefaultElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetDefaultElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetDefaultElements could not complete the requested XML operation.", exception);
        }
    }
}