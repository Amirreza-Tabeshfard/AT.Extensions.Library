using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendCommentWithTextAndNamespaceExtensions
    {
    public static XElement AppendCommentWithTextAndNamespace(this XDocument source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XElement source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XNode source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XContainer source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XmlDocument source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XmlElement source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this XmlNode source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this string source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this StringBuilder source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this char[] source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this byte[] source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this Stream source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this MemoryStream source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this TextReader source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this FileInfo source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this Uri source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this HttpResponseMessage source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this HttpContent source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this DirectoryInfo source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this JsonDocument source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    public static XElement AppendCommentWithTextAndNamespace(this object source, string commentText, string text, string namespaceUri)
        {
        return AppendCommentWithTextAndNamespacePrivate(source, commentText, text, namespaceUri);
    }

    private static XElement AppendCommentWithTextAndNamespacePrivate(object? __xmlSource, string commentText, string text, string namespaceUri)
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
            ArgumentNullException.ThrowIfNull(commentText); ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.SetAttributeValue("xmlns", namespaceUri); source.Add(new XText(text), new XComment(commentText)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendCommentWithTextAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendCommentWithTextAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendCommentWithTextAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendCommentWithTextAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendCommentWithTextAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendCommentWithTextAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendCommentWithTextAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendCommentWithTextAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendCommentWithTextAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}