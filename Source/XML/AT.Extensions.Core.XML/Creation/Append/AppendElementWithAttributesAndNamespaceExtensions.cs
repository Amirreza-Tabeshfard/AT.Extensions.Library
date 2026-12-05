using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithAttributesAndNamespaceExtensions
    {
    public static XElement AppendElementWithAttributesAndNamespace(this XDocument source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XElement source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XNode source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XContainer source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XmlDocument source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XmlElement source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this XmlNode source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this string source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this StringBuilder source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this char[] source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this byte[] source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this Stream source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this MemoryStream source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this TextReader source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this FileInfo source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this Uri source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this HttpResponseMessage source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this HttpContent source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this DirectoryInfo source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this JsonDocument source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    public static XElement AppendElementWithAttributesAndNamespace(this object source, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendElementWithAttributesAndNamespacePrivate(source, elementName, attributes, namespaceUri);
    }

    private static XElement AppendElementWithAttributesAndNamespacePrivate(object? __xmlSource, string elementName, IEnumerable<XAttribute> attributes, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); var child = new XElement(XNamespace.Get(namespaceUri) + elementName, attributes.Select(__LocalFunction0)); source.Add(child); return source;

            XAttribute __LocalFunction0(XAttribute a)
                {
            return new XAttribute(a);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithAttributesAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithAttributesAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithAttributesAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithAttributesAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithAttributesAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithAttributesAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithAttributesAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithAttributesAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithAttributesAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}