using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetLastDescendantElementExtensions
    {
    public static XElement? GetLastDescendantElement(this XDocument source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XElement source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XNode source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XContainer source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XmlDocument source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XmlElement source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this XmlNode source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this string source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this StringBuilder source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this char[] source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this byte[] source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this Stream source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this MemoryStream source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this TextReader source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this FileInfo source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this Uri source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this HttpResponseMessage source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this HttpContent source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this DirectoryInfo source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this JsonDocument source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    public static XElement? GetLastDescendantElement(this object source, string? elementName = null)
        {
        return GetLastDescendantElementPrivate(source, elementName);
    }

    private static XElement? GetLastDescendantElementPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var elements = source.Descendants(); return string.IsNullOrWhiteSpace(elementName) ? elements.LastOrDefault() : elements.LastOrDefault(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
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
            throw new InvalidOperationException("A required argument for GetLastDescendantElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetLastDescendantElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetLastDescendantElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetLastDescendantElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetLastDescendantElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetLastDescendantElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetLastDescendantElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetLastDescendantElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetLastDescendantElement could not complete the requested XML operation.", exception);
        }
    }
}