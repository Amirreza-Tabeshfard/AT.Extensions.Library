using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetLastElementExtensions
    {
    public static XElement? GetLastElement(this XDocument source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XElement source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XNode source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XContainer source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XmlDocument source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XmlElement source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this XmlNode source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this string source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this StringBuilder source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this char[] source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this byte[] source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this Stream source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this MemoryStream source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this TextReader source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this FileInfo source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this Uri source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this HttpResponseMessage source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this HttpContent source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this DirectoryInfo source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this JsonDocument source)
        {
        return GetLastElementPrivate(source);
    }

    public static XElement? GetLastElement(this object source)
        {
        return GetLastElementPrivate(source);
    }

    private static XElement? GetLastElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).LastOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetLastElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetLastElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetLastElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetLastElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetLastElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetLastElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetLastElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetLastElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetLastElement could not complete the requested XML operation.", exception);
        }
    }
}