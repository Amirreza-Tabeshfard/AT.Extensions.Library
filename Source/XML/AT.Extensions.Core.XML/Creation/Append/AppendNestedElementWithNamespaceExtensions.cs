using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendNestedElementWithNamespaceExtensions
    {
    public static XElement AppendNestedElementWithNamespace(this XDocument source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XElement source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XNode source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XContainer source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XmlDocument source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XmlElement source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this XmlNode source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this string source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this StringBuilder source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this char[] source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this byte[] source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this Stream source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this MemoryStream source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this TextReader source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this FileInfo source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this Uri source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this HttpResponseMessage source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this HttpContent source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this DirectoryInfo source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this JsonDocument source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    public static XElement AppendNestedElementWithNamespace(this object source, string parentName, string childName, string namespaceUri, string? value = null)
        {
        return AppendNestedElementWithNamespacePrivate(source, parentName, childName, namespaceUri, value);
    }

    private static XElement AppendNestedElementWithNamespacePrivate(object? __xmlSource, string parentName, string childName, string namespaceUri, string? value)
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
            if (string.IsNullOrWhiteSpace(parentName)) throw new ArgumentException("A non-empty value is required.", nameof(parentName)); if (string.IsNullOrWhiteSpace(childName)) throw new ArgumentException("A non-empty value is required.", nameof(childName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); var ns = XNamespace.Get(namespaceUri); source.Add(new XElement(ns + parentName, new XElement(ns + childName, value))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendNestedElementWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendNestedElementWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendNestedElementWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendNestedElementWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendNestedElementWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendNestedElementWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendNestedElementWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendNestedElementWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendNestedElementWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}