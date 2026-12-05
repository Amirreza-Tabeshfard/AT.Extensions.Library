using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class StoreElementsExtensions
    {
    public static IEnumerable<XElement> StoreElements(this XDocument source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XElement source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XNode source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XContainer source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XmlDocument source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XmlElement source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this XmlNode source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this string source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this StringBuilder source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this char[] source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this byte[] source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this Stream source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this MemoryStream source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this TextReader source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this FileInfo source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this Uri source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this HttpResponseMessage source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this HttpContent source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this DirectoryInfo source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this JsonDocument source)
        {
        return StoreElementsPrivate(source);
    }

    public static IEnumerable<XElement> StoreElements(this object source)
        {
        return StoreElementsPrivate(source);
    }

    private static IEnumerable<XElement> StoreElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for StoreElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to StoreElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for StoreElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for StoreElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during StoreElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before StoreElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by StoreElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation StoreElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("StoreElements could not complete the requested XML operation.", exception);
        }
    }
}