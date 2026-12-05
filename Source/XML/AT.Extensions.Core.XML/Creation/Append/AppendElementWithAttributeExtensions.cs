using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithAttributeExtensions
    {
    public static XElement AppendElementWithAttribute(this XDocument source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XElement source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XNode source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XContainer source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XmlDocument source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XmlElement source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this XmlNode source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this string source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this StringBuilder source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this char[] source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this byte[] source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this Stream source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this MemoryStream source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this TextReader source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this FileInfo source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this Uri source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this HttpResponseMessage source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this HttpContent source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this DirectoryInfo source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this JsonDocument source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    public static XElement AppendElementWithAttribute(this object source, string elementName, string attributeName, string value, string? text = null)
        {
        return AppendElementWithAttributePrivate(source, elementName, attributeName, value, text);
    }

    private static XElement AppendElementWithAttributePrivate(object? __xmlSource, string elementName, string attributeName, string value, string? text)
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
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); source.Add(new XElement(source.Name.Namespace + elementName, new XAttribute(attributeName, value), text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithAttribute could not complete the requested XML operation.", exception);
        }
    }
}