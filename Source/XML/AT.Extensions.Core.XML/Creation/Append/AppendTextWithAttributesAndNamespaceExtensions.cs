using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithAttributesAndNamespaceExtensions
    {
    public static XElement AppendTextWithAttributesAndNamespace(this XDocument source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XElement source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XNode source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XContainer source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XmlDocument source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XmlElement source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this XmlNode source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this string source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this StringBuilder source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this char[] source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this byte[] source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this Stream source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this MemoryStream source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this TextReader source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this FileInfo source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this Uri source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this HttpResponseMessage source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this HttpContent source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this DirectoryInfo source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this JsonDocument source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    public static XElement AppendTextWithAttributesAndNamespace(this object source, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
        {
        return AppendTextWithAttributesAndNamespacePrivate(source, text, attributes, namespaceUri);
    }

    private static XElement AppendTextWithAttributesAndNamespacePrivate(object? __xmlSource, string text, IEnumerable<XAttribute> attributes, string namespaceUri)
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
            ArgumentNullException.ThrowIfNull(text); ArgumentNullException.ThrowIfNull(attributes); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.SetAttributeValue("xmlns", namespaceUri); foreach (var attribute in attributes) source.SetAttributeValue(attribute.Name, attribute.Value); source.Add(new XText(text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithAttributesAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithAttributesAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithAttributesAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithAttributesAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithAttributesAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithAttributesAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithAttributesAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithAttributesAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithAttributesAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}