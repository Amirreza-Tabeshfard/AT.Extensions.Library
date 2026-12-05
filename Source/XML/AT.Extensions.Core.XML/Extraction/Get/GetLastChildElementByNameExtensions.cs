using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetLastChildElementByNameExtensions
    {
    public static XElement? GetLastChildElementByName(this XDocument source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XElement source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XNode source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XContainer source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XmlDocument source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XmlElement source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this XmlNode source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this string source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this StringBuilder source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this char[] source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this byte[] source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this Stream source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this MemoryStream source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this TextReader source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this FileInfo source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this Uri source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this HttpResponseMessage source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this HttpContent source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this DirectoryInfo source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this JsonDocument source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    public static XElement? GetLastChildElementByName(this object source, string? elementName = null)
        {
        return GetLastChildElementByNamePrivate(source, elementName);
    }

    private static XElement? GetLastChildElementByNamePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var children = source.Elements(); return string.IsNullOrWhiteSpace(elementName) ? children.LastOrDefault() : children.LastOrDefault(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetLastChildElementByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetLastChildElementByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetLastChildElementByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetLastChildElementByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetLastChildElementByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetLastChildElementByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetLastChildElementByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetLastChildElementByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetLastChildElementByName could not complete the requested XML operation.", exception);
        }
    }
}