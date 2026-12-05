using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementWithAttributeValueExtensions
    {
    public static XElement? GetElementWithAttributeValue(this XDocument source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XElement source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XNode source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XContainer source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XmlDocument source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XmlElement source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this XmlNode source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this string source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this StringBuilder source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this char[] source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this byte[] source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this Stream source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this MemoryStream source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this TextReader source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this FileInfo source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this Uri source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this HttpResponseMessage source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this HttpContent source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this DirectoryInfo source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this JsonDocument source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    public static XElement? GetElementWithAttributeValue(this object source, string attributeName, string? value = null)
        {
        return GetElementWithAttributeValuePrivate(source, attributeName, value);
    }

    private static XElement? GetElementWithAttributeValuePrivate(object? __xmlSource, string attributeName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return XmlExtensionRuntime.AllElements(source).FirstOrDefault(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is XAttribute attribute && (value is null || attribute.Value == value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementWithAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementWithAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementWithAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementWithAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementWithAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementWithAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementWithAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementWithAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementWithAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}