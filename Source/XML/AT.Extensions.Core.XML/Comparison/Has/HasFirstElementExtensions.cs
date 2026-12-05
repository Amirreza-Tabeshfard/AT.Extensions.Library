using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasFirstElementExtensions
    {
    public static bool HasFirstElement(this XDocument source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XElement source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XNode source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XContainer source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XmlDocument source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XmlElement source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this XmlNode source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this string source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this StringBuilder source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this char[] source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this byte[] source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this Stream source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this MemoryStream source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this TextReader source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this FileInfo source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this Uri source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this HttpResponseMessage source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this HttpContent source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this DirectoryInfo source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this JsonDocument source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    public static bool HasFirstElement(this object source, string? elementName = null)
        {
        return HasFirstElementPrivate(source, elementName);
    }

    private static bool HasFirstElementPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var first = XmlExtensionRuntime.AllElements(source).FirstOrDefault(); return first is not null && (string.IsNullOrWhiteSpace(elementName) || first.Name.LocalName == elementName);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasFirstElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasFirstElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasFirstElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasFirstElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasFirstElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasFirstElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasFirstElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasFirstElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasFirstElement could not complete the requested XML operation.", exception);
        }
    }
}