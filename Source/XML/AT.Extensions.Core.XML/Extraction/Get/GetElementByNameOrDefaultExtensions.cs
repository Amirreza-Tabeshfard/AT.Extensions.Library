using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementByNameOrDefaultExtensions
    {
    public static XElement? GetElementByNameOrDefault(this XDocument source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XElement source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XNode source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XContainer source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XmlDocument source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XmlElement source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this XmlNode source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this string source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this StringBuilder source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this char[] source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this byte[] source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this Stream source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this MemoryStream source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this TextReader source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this FileInfo source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this Uri source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this HttpResponseMessage source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this HttpContent source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this DirectoryInfo source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this JsonDocument source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static XElement? GetElementByNameOrDefault(this object source, string elementName, XElement? defaultValue = null)
        {
        return GetElementByNameOrDefaultPrivate(source, elementName, defaultValue);
    }

    private static XElement? GetElementByNameOrDefaultPrivate(object? __xmlSource, string elementName, XElement? defaultValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(elementName)); return XmlExtensionRuntime.FindElement(source, elementName) ?? defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementByNameOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementByNameOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementByNameOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementByNameOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementByNameOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementByNameOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementByNameOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementByNameOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementByNameOrDefault could not complete the requested XML operation.", exception);
        }
    }
}