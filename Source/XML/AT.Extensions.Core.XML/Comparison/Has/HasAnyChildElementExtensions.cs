using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAnyChildElementExtensions
    {
    public static bool HasAnyChildElement(this XDocument source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XElement source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XNode source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XContainer source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XmlDocument source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XmlElement source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this XmlNode source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this string source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this StringBuilder source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this char[] source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this byte[] source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this Stream source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this MemoryStream source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this TextReader source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this FileInfo source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this Uri source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this HttpResponseMessage source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this HttpContent source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this DirectoryInfo source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this JsonDocument source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    public static bool HasAnyChildElement(this object source, string? elementName = null)
        {
        return HasAnyChildElementPrivate(source, elementName);
    }

    private static bool HasAnyChildElementPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var children = source.Elements(); return string.IsNullOrWhiteSpace(elementName) ? children.Any() : children.Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAnyChildElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAnyChildElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAnyChildElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAnyChildElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAnyChildElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAnyChildElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAnyChildElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAnyChildElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAnyChildElement could not complete the requested XML operation.", exception);
        }
    }
}