using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithMultipleChildrenExtensions
    {
    public static XElement AppendElementWithMultipleChildren(this XDocument source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XElement source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XNode source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XContainer source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XmlDocument source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XmlElement source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this XmlNode source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this string source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this StringBuilder source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this char[] source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this byte[] source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this Stream source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this MemoryStream source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this TextReader source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this FileInfo source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this Uri source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this HttpResponseMessage source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this HttpContent source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this DirectoryInfo source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this JsonDocument source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    public static XElement AppendElementWithMultipleChildren(this object source, string elementName, IEnumerable<XElement> children)
        {
        return AppendElementWithMultipleChildrenPrivate(source, elementName, children);
    }

    private static XElement AppendElementWithMultipleChildrenPrivate(object? __xmlSource, string elementName, IEnumerable<XElement> children)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(children); source.Add(new XElement(source.Name.Namespace + elementName, children.Select(__LocalFunction0))); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithMultipleChildren was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithMultipleChildren is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithMultipleChildren.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithMultipleChildren.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithMultipleChildren.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithMultipleChildren completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithMultipleChildren.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithMultipleChildren could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithMultipleChildren could not complete the requested XML operation.", exception);
        }
    }
}