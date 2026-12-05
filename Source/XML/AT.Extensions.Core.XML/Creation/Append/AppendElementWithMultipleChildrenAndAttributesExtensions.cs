using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithMultipleChildrenAndAttributesExtensions
    {
    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XDocument source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XElement source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XNode source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XContainer source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XmlDocument source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XmlElement source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this XmlNode source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this string source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this StringBuilder source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this char[] source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this byte[] source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this Stream source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this MemoryStream source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this TextReader source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this FileInfo source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this Uri source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this HttpResponseMessage source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this HttpContent source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this DirectoryInfo source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this JsonDocument source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    public static XElement AppendElementWithMultipleChildrenAndAttributes(this object source, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithMultipleChildrenAndAttributesPrivate(source, elementName, children, attributes);
    }

    private static XElement AppendElementWithMultipleChildrenAndAttributesPrivate(object? __xmlSource, string elementName, IEnumerable<XElement> children, IEnumerable<XAttribute> attributes)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(children); ArgumentNullException.ThrowIfNull(attributes); var child = new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0), children.Select(__LocalFunction1)); source.Add(child); return source;

            XAttribute __LocalFunction0(XAttribute a)
                {
            return new XAttribute(a);
            }
            XElement __LocalFunction1(XElement e)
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
            throw new InvalidOperationException("A required argument for AppendElementWithMultipleChildrenAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithMultipleChildrenAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithMultipleChildrenAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithMultipleChildrenAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithMultipleChildrenAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithMultipleChildrenAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithMultipleChildrenAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithMultipleChildrenAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithMultipleChildrenAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}