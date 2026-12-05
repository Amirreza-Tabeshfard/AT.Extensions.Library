using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSiblingElementsExtensions
    {
    public static bool HasSiblingElements(this XDocument source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XElement source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XNode source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XContainer source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XmlDocument source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XmlElement source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this XmlNode source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this string source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this StringBuilder source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this char[] source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this byte[] source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this Stream source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this MemoryStream source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this TextReader source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this FileInfo source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this Uri source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this HttpResponseMessage source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this HttpContent source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this DirectoryInfo source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this JsonDocument source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    public static bool HasSiblingElements(this object source, string? elementName = null)
        {
        return HasSiblingElementsPrivate(source, elementName);
    }

    private static bool HasSiblingElementsPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (source is not XElement element || element.Parent is null) return false; var siblings = element.Parent.Elements().Where(__LocalFunction0); return string.IsNullOrWhiteSpace(elementName) ? siblings.Any() : siblings.Any(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return !ReferenceEquals(e, element);
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSiblingElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSiblingElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSiblingElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSiblingElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSiblingElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSiblingElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSiblingElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSiblingElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSiblingElements could not complete the requested XML operation.", exception);
        }
    }
}