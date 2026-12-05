using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithCommentAndAttributesExtensions
    {
    public static XElement AppendElementWithCommentAndAttributes(this XDocument source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XElement source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XNode source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XContainer source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XmlDocument source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XmlElement source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this XmlNode source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this string source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this StringBuilder source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this char[] source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this byte[] source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this Stream source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this MemoryStream source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this TextReader source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this FileInfo source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this Uri source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this HttpResponseMessage source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this HttpContent source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this DirectoryInfo source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this JsonDocument source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    public static XElement AppendElementWithCommentAndAttributes(this object source, string elementName, string commentText, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithCommentAndAttributesPrivate(source, elementName, commentText, attributes);
    }

    private static XElement AppendElementWithCommentAndAttributesPrivate(object? __xmlSource, string elementName, string commentText, IEnumerable<XAttribute> attributes)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(commentText); ArgumentNullException.ThrowIfNull(attributes); var child = new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0)); child.Add(new XComment(commentText)); source.Add(child); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithCommentAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithCommentAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithCommentAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithCommentAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithCommentAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithCommentAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithCommentAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithCommentAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithCommentAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}