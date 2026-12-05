using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithChildTextAndCommentExtensions
{
    public static XElement AppendElementWithChildTextAndComment(this XDocument source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XElement source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XNode source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XContainer source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XmlDocument source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XmlElement source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this XmlNode source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this string source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this StringBuilder source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this char[] source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this byte[] source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this Stream source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this MemoryStream source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this TextReader source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this FileInfo source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this Uri source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this HttpResponseMessage source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this HttpContent source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this DirectoryInfo source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this JsonDocument source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    public static XElement AppendElementWithChildTextAndComment(this object source, string elementName, string childText, string commentText)
    {
        return AppendElementWithChildTextAndCommentPrivate(source, elementName, childText, commentText);
    }

    private static XElement AppendElementWithChildTextAndCommentPrivate(object? __xmlSource, string elementName, string childText, string commentText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(childText); ArgumentNullException.ThrowIfNull(commentText); source.Add(new XElement(source.Name.Namespace + elementName, new XText(childText), new XComment(commentText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("A required argument for AppendElementWithChildTextAndComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("An argument supplied to AppendElementWithChildTextAndComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
        {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithChildTextAndComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithChildTextAndComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithChildTextAndComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
        {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithChildTextAndComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithChildTextAndComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The XML operation AppendElementWithChildTextAndComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
        {
            throw new InvalidOperationException("AppendElementWithChildTextAndComment could not complete the requested XML operation.", exception);
        }
    }
}