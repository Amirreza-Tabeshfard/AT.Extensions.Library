using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendEmptyElementWithNamespaceExtensions
    {
    public static XElement AppendEmptyElementWithNamespace(this XDocument source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XElement source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XNode source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XContainer source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XmlDocument source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XmlElement source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this XmlNode source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this string source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this StringBuilder source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this char[] source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this byte[] source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this Stream source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this MemoryStream source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this TextReader source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this FileInfo source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this Uri source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this HttpResponseMessage source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this HttpContent source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this DirectoryInfo source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this JsonDocument source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendEmptyElementWithNamespace(this object source, string elementName, string namespaceUri)
        {
        return AppendEmptyElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    private static XElement AppendEmptyElementWithNamespacePrivate(object? __xmlSource, string elementName, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendEmptyElementWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendEmptyElementWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendEmptyElementWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendEmptyElementWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendEmptyElementWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendEmptyElementWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendEmptyElementWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendEmptyElementWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendEmptyElementWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}