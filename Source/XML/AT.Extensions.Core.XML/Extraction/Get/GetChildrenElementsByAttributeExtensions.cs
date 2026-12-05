using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetChildrenElementsByAttributeExtensions
    {
    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XDocument source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XElement source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XNode source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XContainer source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XmlDocument source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XmlElement source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this XmlNode source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this string source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this StringBuilder source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this char[] source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this byte[] source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this Stream source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this MemoryStream source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this TextReader source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this FileInfo source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this Uri source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this HttpResponseMessage source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this HttpContent source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this DirectoryInfo source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this JsonDocument source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetChildrenElementsByAttribute(this object source, string attributeName, string? value = null)
        {
        return GetChildrenElementsByAttributePrivate(source, attributeName, value);
    }

    private static IEnumerable<XElement> GetChildrenElementsByAttributePrivate(object? __xmlSource, string attributeName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return source.Elements().Where(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetChildrenElementsByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetChildrenElementsByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetChildrenElementsByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetChildrenElementsByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetChildrenElementsByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetChildrenElementsByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetChildrenElementsByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetChildrenElementsByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetChildrenElementsByAttribute could not complete the requested XML operation.", exception);
        }
    }
}