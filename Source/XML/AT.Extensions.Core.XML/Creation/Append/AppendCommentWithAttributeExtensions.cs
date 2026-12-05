using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendCommentWithAttributeExtensions
    {
    public static XElement AppendCommentWithAttribute(this XDocument source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XElement source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XNode source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XContainer source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XmlDocument source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XmlElement source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this XmlNode source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this string source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this StringBuilder source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this char[] source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this byte[] source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this Stream source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this MemoryStream source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this TextReader source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this FileInfo source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this Uri source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this HttpResponseMessage source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this HttpContent source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this DirectoryInfo source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this JsonDocument source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    public static XElement AppendCommentWithAttribute(this object source, string commentText, string attributeName, string attributeValue)
        {
        return AppendCommentWithAttributePrivate(source, commentText, attributeName, attributeValue);
    }

    private static XElement AppendCommentWithAttributePrivate(object? __xmlSource, string commentText, string attributeName, string attributeValue)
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
            ArgumentNullException.ThrowIfNull(commentText); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); source.SetAttributeValue(attributeName, attributeValue); source.Add(new XComment(commentText)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendCommentWithAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendCommentWithAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendCommentWithAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendCommentWithAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendCommentWithAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendCommentWithAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendCommentWithAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendCommentWithAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendCommentWithAttribute could not complete the requested XML operation.", exception);
        }
    }
}