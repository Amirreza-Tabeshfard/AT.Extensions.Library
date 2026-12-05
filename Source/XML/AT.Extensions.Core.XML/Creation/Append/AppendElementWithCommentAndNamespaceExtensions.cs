using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithCommentAndNamespaceExtensions
    {
    public static XElement AppendElementWithCommentAndNamespace(this XDocument source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XElement source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XNode source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XContainer source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XmlDocument source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XmlElement source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this XmlNode source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this string source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this StringBuilder source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this char[] source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this byte[] source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this Stream source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this MemoryStream source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this TextReader source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this FileInfo source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this Uri source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this HttpResponseMessage source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this HttpContent source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this DirectoryInfo source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this JsonDocument source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    public static XElement AppendElementWithCommentAndNamespace(this object source, string elementName, string commentText, string namespaceUri)
        {
        return AppendElementWithCommentAndNamespacePrivate(source, elementName, commentText, namespaceUri);
    }

    private static XElement AppendElementWithCommentAndNamespacePrivate(object? __xmlSource, string elementName, string commentText, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(commentText); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); var child = new XElement(XNamespace.Get(namespaceUri) + elementName, new XComment(commentText)); source.Add(child); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithCommentAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithCommentAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithCommentAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithCommentAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithCommentAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithCommentAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithCommentAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithCommentAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithCommentAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}