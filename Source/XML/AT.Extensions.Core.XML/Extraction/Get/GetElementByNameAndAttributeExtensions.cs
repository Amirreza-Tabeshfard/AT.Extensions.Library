using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementByNameAndAttributeExtensions
    {
    public static string? GetElementByNameAndAttribute(this XDocument source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XElement source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XNode source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XContainer source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XmlDocument source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XmlElement source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this XmlNode source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this string source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this StringBuilder source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this char[] source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this byte[] source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this Stream source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this MemoryStream source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this TextReader source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this FileInfo source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this Uri source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this HttpResponseMessage source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this HttpContent source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this DirectoryInfo source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this JsonDocument source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    public static string? GetElementByNameAndAttribute(this object source, string elementName, string attributeName)
        {
        return GetElementByNameAndAttributePrivate(source, elementName, attributeName);
    }

    private static string? GetElementByNameAndAttributePrivate(object? __xmlSource, string elementName, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(elementName)); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return XmlExtensionRuntime.FindElement(source, elementName)?.Attribute(attributeName)?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementByNameAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementByNameAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementByNameAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementByNameAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementByNameAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementByNameAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementByNameAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementByNameAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementByNameAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}