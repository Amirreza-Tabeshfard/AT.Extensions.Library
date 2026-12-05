using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithNamespaceAndCommentExtensions
    {
    public static XElement AppendElementWithNamespaceAndComment(this XDocument source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XElement source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XNode source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XContainer source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XmlDocument source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XmlElement source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this XmlNode source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this string source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this StringBuilder source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this char[] source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this byte[] source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this Stream source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this MemoryStream source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this TextReader source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this FileInfo source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this Uri source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this HttpResponseMessage source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this HttpContent source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this DirectoryInfo source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this JsonDocument source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    public static XElement AppendElementWithNamespaceAndComment(this object source, string elementName, string namespaceUri, string commentText)
        {
        return AppendElementWithNamespaceAndCommentPrivate(source, elementName, namespaceUri, commentText);
    }

    private static XElement AppendElementWithNamespaceAndCommentPrivate(object? __xmlSource, string elementName, string namespaceUri, string commentText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); ArgumentNullException.ThrowIfNull(commentText); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, new XComment(commentText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithNamespaceAndComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithNamespaceAndComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithNamespaceAndComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithNamespaceAndComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithNamespaceAndComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithNamespaceAndComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithNamespaceAndComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithNamespaceAndComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithNamespaceAndComment could not complete the requested XML operation.", exception);
        }
    }
}