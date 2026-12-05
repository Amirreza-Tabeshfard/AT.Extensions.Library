using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasLastElementExtensions
    {
    public static bool HasLastElement(this XDocument source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XElement source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XNode source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XContainer source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XmlDocument source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XmlElement source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this XmlNode source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this string source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this StringBuilder source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this char[] source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this byte[] source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this Stream source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this MemoryStream source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this TextReader source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this FileInfo source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this Uri source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this HttpResponseMessage source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this HttpContent source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this DirectoryInfo source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this JsonDocument source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    public static bool HasLastElement(this object source, string? elementName = null)
        {
        return HasLastElementPrivate(source, elementName);
    }

    private static bool HasLastElementPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var last = XmlExtensionRuntime.AllElements(source).LastOrDefault(); return last is not null && (string.IsNullOrWhiteSpace(elementName) || last.Name.LocalName == elementName);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasLastElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasLastElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasLastElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasLastElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasLastElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasLastElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasLastElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasLastElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasLastElement could not complete the requested XML operation.", exception);
        }
    }
}