using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndMultipleChildrenExtensions
    {
    public static XElement AppendElementWithTextAndMultipleChildren(this XDocument source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XElement source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XNode source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XContainer source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XmlDocument source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XmlElement source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this XmlNode source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this string source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this StringBuilder source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this char[] source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this byte[] source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this Stream source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this MemoryStream source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this TextReader source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this FileInfo source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this Uri source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this HttpResponseMessage source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this HttpContent source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this DirectoryInfo source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this JsonDocument source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    public static XElement AppendElementWithTextAndMultipleChildren(this object source, string elementName, string text, IEnumerable<XElement> children)
        {
        return AppendElementWithTextAndMultipleChildrenPrivate(source, elementName, text, children);
    }

    private static XElement AppendElementWithTextAndMultipleChildrenPrivate(object? __xmlSource, string elementName, string text, IEnumerable<XElement> children)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(children); source.Add(new XElement(source.Name.Namespace + elementName, new XText(text ?? string.Empty), children.Select(__LocalFunction0))); return source;

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndMultipleChildren was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndMultipleChildren is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndMultipleChildren.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndMultipleChildren.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndMultipleChildren.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndMultipleChildren completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndMultipleChildren.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndMultipleChildren could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndMultipleChildren could not complete the requested XML operation.", exception);
        }
    }
}