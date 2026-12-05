using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetFirstChildElementByNameExtensions
    {
    public static XElement? GetFirstChildElementByName(this XDocument source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XElement source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XNode source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XContainer source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XmlDocument source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XmlElement source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this XmlNode source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this string source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this StringBuilder source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this char[] source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this byte[] source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this Stream source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this MemoryStream source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this TextReader source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this FileInfo source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this Uri source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this HttpResponseMessage source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this HttpContent source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this DirectoryInfo source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this JsonDocument source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetFirstChildElementByName(this object source, string? elementName = null)
        {
        return GetFirstChildElementByNamePrivate(source, elementName);
    }

    private static XElement? GetFirstChildElementByNamePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var children = source.Elements(); return string.IsNullOrWhiteSpace(elementName) ? children.FirstOrDefault() : children.FirstOrDefault(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetFirstChildElementByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetFirstChildElementByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetFirstChildElementByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetFirstChildElementByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetFirstChildElementByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetFirstChildElementByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetFirstChildElementByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetFirstChildElementByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetFirstChildElementByName could not complete the requested XML operation.", exception);
        }
    }
}