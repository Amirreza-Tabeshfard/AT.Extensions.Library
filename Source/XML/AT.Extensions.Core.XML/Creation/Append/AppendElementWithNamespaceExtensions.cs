using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithNamespaceExtensions
    {
    public static XElement AppendElementWithNamespace(this XDocument source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XElement source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XNode source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XContainer source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XmlDocument source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XmlElement source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this XmlNode source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this string source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this StringBuilder source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this char[] source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this byte[] source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this Stream source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this MemoryStream source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this TextReader source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this FileInfo source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this Uri source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this HttpResponseMessage source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this HttpContent source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this DirectoryInfo source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this JsonDocument source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    public static XElement AppendElementWithNamespace(this object source, string elementName, string namespaceUri)
        {
        return AppendElementWithNamespacePrivate(source, elementName, namespaceUri);
    }

    private static XElement AppendElementWithNamespacePrivate(object? __xmlSource, string elementName, string namespaceUri)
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
            throw new InvalidOperationException("A required argument for AppendElementWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}