using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndCommentExtensions
    {
    public static XElement AppendElementWithTextAndComment(this XDocument source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XElement source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XNode source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XContainer source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XmlDocument source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XmlElement source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this XmlNode source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this string source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this StringBuilder source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this char[] source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this byte[] source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this Stream source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this MemoryStream source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this TextReader source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this FileInfo source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this Uri source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this HttpResponseMessage source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this HttpContent source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this DirectoryInfo source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this JsonDocument source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    public static XElement AppendElementWithTextAndComment(this object source, string elementName, string text, string commentText)
        {
        return AppendElementWithTextAndCommentPrivate(source, elementName, text, commentText);
    }

    private static XElement AppendElementWithTextAndCommentPrivate(object? __xmlSource, string elementName, string text, string commentText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(commentText); source.Add(new XElement(source.Name.Namespace + elementName, new XText(text ?? string.Empty), new XComment(commentText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndComment could not complete the requested XML operation.", exception);
        }
    }
}