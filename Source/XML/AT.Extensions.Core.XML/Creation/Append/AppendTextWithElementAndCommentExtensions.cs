using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithElementAndCommentExtensions
    {
    public static XElement AppendTextWithElementAndComment(this XDocument source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XElement source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XNode source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XContainer source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XmlDocument source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XmlElement source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this XmlNode source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this string source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this StringBuilder source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this char[] source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this byte[] source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this Stream source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this MemoryStream source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this TextReader source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this FileInfo source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this Uri source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this HttpResponseMessage source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this HttpContent source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this DirectoryInfo source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this JsonDocument source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    public static XElement AppendTextWithElementAndComment(this object source, string text, string elementName, string commentText)
        {
        return AppendTextWithElementAndCommentPrivate(source, text, elementName, commentText);
    }

    private static XElement AppendTextWithElementAndCommentPrivate(object? __xmlSource, string text, string elementName, string commentText)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(commentText); source.Add(new XText(text), new XElement(source.Name.Namespace + elementName, new XComment(commentText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithElementAndComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithElementAndComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithElementAndComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithElementAndComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithElementAndComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithElementAndComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithElementAndComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithElementAndComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithElementAndComment could not complete the requested XML operation.", exception);
        }
    }
}