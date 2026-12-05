using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithMultipleChildrenAndNamespaceExtensions
    {
    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XDocument source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XElement source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XNode source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XContainer source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XmlDocument source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XmlElement source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this XmlNode source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this string source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this StringBuilder source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this char[] source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this byte[] source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this Stream source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this MemoryStream source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this TextReader source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this FileInfo source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this Uri source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this HttpResponseMessage source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this HttpContent source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this DirectoryInfo source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this JsonDocument source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    public static XElement AppendElementWithMultipleChildrenAndNamespace(this object source, string elementName, IEnumerable<XElement> children, string namespaceUri)
        {
        return AppendElementWithMultipleChildrenAndNamespacePrivate(source, elementName, children, namespaceUri);
    }

    private static XElement AppendElementWithMultipleChildrenAndNamespacePrivate(object? __xmlSource, string elementName, IEnumerable<XElement> children, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(children); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, children.Select(__LocalFunction0))); return source;

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithMultipleChildrenAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithMultipleChildrenAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithMultipleChildrenAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithMultipleChildrenAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithMultipleChildrenAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithMultipleChildrenAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithMultipleChildrenAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithMultipleChildrenAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithMultipleChildrenAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}