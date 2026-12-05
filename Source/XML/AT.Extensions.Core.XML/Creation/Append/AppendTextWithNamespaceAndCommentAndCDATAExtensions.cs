using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithNamespaceAndCommentAndCDATAExtensions
    {
    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XDocument source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XElement source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XNode source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XContainer source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XmlDocument source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XmlElement source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this XmlNode source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this string source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this StringBuilder source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this char[] source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this byte[] source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this Stream source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this MemoryStream source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this TextReader source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this FileInfo source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this Uri source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this HttpResponseMessage source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this HttpContent source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this DirectoryInfo source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this JsonDocument source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    public static XElement AppendTextWithNamespaceAndCommentAndCDATA(this object source, string text, string namespaceUri, string commentText, string cdataText)
        {
        return AppendTextWithNamespaceAndCommentAndCDATAPrivate(source, text, namespaceUri, commentText, cdataText);
    }

    private static XElement AppendTextWithNamespaceAndCommentAndCDATAPrivate(object? __xmlSource, string text, string namespaceUri, string commentText, string cdataText)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); ArgumentNullException.ThrowIfNull(commentText); ArgumentNullException.ThrowIfNull(cdataText); source.SetAttributeValue("xmlns", namespaceUri); source.Add(new XText(text), new XComment(commentText), new XCData(cdataText)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithNamespaceAndCommentAndCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithNamespaceAndCommentAndCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithNamespaceAndCommentAndCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithNamespaceAndCommentAndCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithNamespaceAndCommentAndCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithNamespaceAndCommentAndCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithNamespaceAndCommentAndCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithNamespaceAndCommentAndCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithNamespaceAndCommentAndCDATA could not complete the requested XML operation.", exception);
        }
    }
}