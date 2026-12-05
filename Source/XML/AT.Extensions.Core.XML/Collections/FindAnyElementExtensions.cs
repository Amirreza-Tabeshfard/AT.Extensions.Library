using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FindAnyElementExtensions
    {
    public static XElement? FindAnyElement(this XDocument source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XElement source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XNode source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XContainer source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XmlDocument source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XmlElement source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this XmlNode source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this string source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this StringBuilder source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this char[] source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this byte[] source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this Stream source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this MemoryStream source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this TextReader source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this FileInfo source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this Uri source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this HttpResponseMessage source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this HttpContent source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this DirectoryInfo source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this JsonDocument source)
        {
        return FindAnyElementPrivate(source);
    }

    public static XElement? FindAnyElement(this object source)
        {
        return FindAnyElementPrivate(source);
    }

    private static XElement? FindAnyElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for FindAnyElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FindAnyElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FindAnyElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FindAnyElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FindAnyElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FindAnyElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FindAnyElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FindAnyElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FindAnyElement could not complete the requested XML operation.", exception);
        }
    }
}