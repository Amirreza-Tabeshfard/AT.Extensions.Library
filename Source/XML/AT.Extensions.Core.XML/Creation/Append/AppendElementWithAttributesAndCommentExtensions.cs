using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithAttributesAndCommentExtensions
    {
    public static XElement AppendElementWithAttributesAndComment(this XDocument source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XElement source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XNode source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XContainer source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XmlDocument source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XmlElement source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this XmlNode source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this string source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this StringBuilder source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this char[] source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this byte[] source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this Stream source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this MemoryStream source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this TextReader source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this FileInfo source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this Uri source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this HttpResponseMessage source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this HttpContent source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this DirectoryInfo source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this JsonDocument source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    public static XElement AppendElementWithAttributesAndComment(this object source, string elementName, IEnumerable<XAttribute> attributes, string commentText)
        {
        return AppendElementWithAttributesAndCommentPrivate(source, elementName, attributes, commentText);
    }

    private static XElement AppendElementWithAttributesAndCommentPrivate(object? __xmlSource, string elementName, IEnumerable<XAttribute> attributes, string commentText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); ArgumentNullException.ThrowIfNull(commentText); var child = new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0)); child.Add(new XComment(commentText)); source.Add(child); return source;

            XAttribute __LocalFunction0(XAttribute a)
                {
            return new XAttribute(a);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithAttributesAndComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithAttributesAndComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithAttributesAndComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithAttributesAndComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithAttributesAndComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithAttributesAndComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithAttributesAndComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithAttributesAndComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithAttributesAndComment could not complete the requested XML operation.", exception);
        }
    }
}