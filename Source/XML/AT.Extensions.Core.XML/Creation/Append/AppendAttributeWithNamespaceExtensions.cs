using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendAttributeWithNamespaceExtensions
    {
    public static XElement AppendAttributeWithNamespace(this XDocument source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XElement source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XNode source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XContainer source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XmlDocument source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XmlElement source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this XmlNode source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this string source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this StringBuilder source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this char[] source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this byte[] source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this Stream source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this MemoryStream source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this TextReader source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this FileInfo source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this Uri source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this HttpResponseMessage source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this HttpContent source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this DirectoryInfo source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this JsonDocument source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    public static XElement AppendAttributeWithNamespace(this object source, string attributeName, string value, string namespaceUri)
        {
        return AppendAttributeWithNamespacePrivate(source, attributeName, value, namespaceUri);
    }

    private static XElement AppendAttributeWithNamespacePrivate(object? __xmlSource, string attributeName, string value, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.SetAttributeValue(XName.Get(attributeName, namespaceUri), value); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendAttributeWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendAttributeWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendAttributeWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendAttributeWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendAttributeWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendAttributeWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendAttributeWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendAttributeWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendAttributeWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}