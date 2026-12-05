using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithElementAndNamespaceExtensions
    {
    public static XElement AppendTextWithElementAndNamespace(this XDocument source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XElement source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XNode source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XContainer source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XmlDocument source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XmlElement source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this XmlNode source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this string source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this StringBuilder source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this char[] source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this byte[] source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this Stream source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this MemoryStream source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this TextReader source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this FileInfo source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this Uri source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this HttpResponseMessage source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this HttpContent source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this DirectoryInfo source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this JsonDocument source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    public static XElement AppendTextWithElementAndNamespace(this object source, string text, string elementName, string namespaceUri)
        {
        return AppendTextWithElementAndNamespacePrivate(source, text, elementName, namespaceUri);
    }

    private static XElement AppendTextWithElementAndNamespacePrivate(object? __xmlSource, string text, string elementName, string namespaceUri)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.Add(new XText(text), new XElement(XNamespace.Get(namespaceUri) + elementName)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithElementAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithElementAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithElementAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithElementAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithElementAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithElementAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithElementAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithElementAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithElementAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}