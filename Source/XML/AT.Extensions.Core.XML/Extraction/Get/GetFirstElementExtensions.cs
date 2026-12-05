using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetFirstElementExtensions
    {
    public static XElement? GetFirstElement(this XDocument source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XElement source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XNode source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XContainer source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XmlDocument source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XmlElement source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this XmlNode source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this string source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this StringBuilder source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this char[] source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this byte[] source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this Stream source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this MemoryStream source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this TextReader source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this FileInfo source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this Uri source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this HttpResponseMessage source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this HttpContent source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this DirectoryInfo source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this JsonDocument source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    public static XElement? GetFirstElement(this object source, string? elementName = null)
        {
        return GetFirstElementPrivate(source, elementName);
    }

    private static XElement? GetFirstElementPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var elements = XmlExtensionRuntime.AllElements(source); return string.IsNullOrWhiteSpace(elementName) ? elements.FirstOrDefault() : elements.FirstOrDefault(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetFirstElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetFirstElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetFirstElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetFirstElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetFirstElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetFirstElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetFirstElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetFirstElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetFirstElement could not complete the requested XML operation.", exception);
        }
    }
}