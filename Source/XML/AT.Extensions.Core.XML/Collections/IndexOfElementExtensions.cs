using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class IndexOfElementExtensions
    {
    public static IEnumerable<XElement> IndexOfElement(this XDocument source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XElement source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XNode source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XContainer source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XmlDocument source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XmlElement source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this XmlNode source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this string source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this StringBuilder source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this char[] source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this byte[] source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this Stream source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this MemoryStream source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this TextReader source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this FileInfo source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this Uri source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this HttpResponseMessage source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this HttpContent source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this DirectoryInfo source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this JsonDocument source)
        {
        return IndexOfElementPrivate(source);
    }

    public static IEnumerable<XElement> IndexOfElement(this object source)
        {
        return IndexOfElementPrivate(source);
    }

    private static IEnumerable<XElement> IndexOfElementPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for IndexOfElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IndexOfElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IndexOfElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IndexOfElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IndexOfElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IndexOfElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IndexOfElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IndexOfElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IndexOfElement could not complete the requested XML operation.", exception);
        }
    }
}