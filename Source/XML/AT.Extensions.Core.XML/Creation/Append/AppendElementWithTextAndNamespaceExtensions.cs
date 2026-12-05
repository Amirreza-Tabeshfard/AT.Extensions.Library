using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndNamespaceExtensions
    {
    public static XElement AppendElementWithTextAndNamespace(this XDocument source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XElement source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XNode source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XContainer source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XmlDocument source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XmlElement source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this XmlNode source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this string source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this StringBuilder source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this char[] source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this byte[] source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this Stream source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this MemoryStream source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this TextReader source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this FileInfo source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this Uri source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this HttpResponseMessage source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this HttpContent source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this DirectoryInfo source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this JsonDocument source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElementWithTextAndNamespace(this object source, string elementName, string text, string namespaceUri)
        {
        return AppendElementWithTextAndNamespacePrivate(source, elementName, text, namespaceUri);
    }

    private static XElement AppendElementWithTextAndNamespacePrivate(object? __xmlSource, string elementName, string text, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}