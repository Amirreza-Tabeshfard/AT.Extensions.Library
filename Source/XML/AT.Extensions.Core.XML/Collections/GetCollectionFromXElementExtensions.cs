using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetCollectionFromXElementExtensions
    {
    public static IEnumerable<XElement> GetCollectionFromXElement(this XDocument source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XElement source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XNode source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XContainer source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XmlDocument source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XmlElement source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this XmlNode source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this string source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this StringBuilder source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this char[] source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this byte[] source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this Stream source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this MemoryStream source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this TextReader source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this FileInfo source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this Uri source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this HttpResponseMessage source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this HttpContent source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this DirectoryInfo source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this JsonDocument source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXElement(this object source)
        {
        return GetCollectionFromXElementPrivate(source);
    }

    private static IEnumerable<XElement> GetCollectionFromXElementPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetCollectionFromXElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetCollectionFromXElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetCollectionFromXElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetCollectionFromXElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetCollectionFromXElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetCollectionFromXElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetCollectionFromXElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetCollectionFromXElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetCollectionFromXElement could not complete the requested XML operation.", exception);
        }
    }
}