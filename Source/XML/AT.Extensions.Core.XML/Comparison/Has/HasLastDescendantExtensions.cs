using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasLastDescendantExtensions
    {
    public static bool HasLastDescendant(this XDocument source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XElement source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XNode source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XContainer source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XmlDocument source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XmlElement source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this XmlNode source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this string source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this StringBuilder source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this char[] source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this byte[] source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this Stream source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this MemoryStream source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this TextReader source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this FileInfo source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this Uri source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this HttpResponseMessage source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this HttpContent source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this DirectoryInfo source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this JsonDocument source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    public static bool HasLastDescendant(this object source, string? elementName = null)
        {
        return HasLastDescendantPrivate(source, elementName);
    }

    private static bool HasLastDescendantPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var last = source.Descendants().LastOrDefault(); return last is not null && (string.IsNullOrWhiteSpace(elementName) || last.Name.LocalName == elementName);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasLastDescendant was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasLastDescendant is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasLastDescendant.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasLastDescendant.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasLastDescendant.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasLastDescendant completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasLastDescendant.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasLastDescendant could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasLastDescendant could not complete the requested XML operation.", exception);
        }
    }
}