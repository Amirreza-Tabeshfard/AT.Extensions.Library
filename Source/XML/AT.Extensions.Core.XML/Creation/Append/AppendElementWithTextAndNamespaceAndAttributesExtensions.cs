using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndNamespaceAndAttributesExtensions
    {
    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XDocument source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XElement source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XNode source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XContainer source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XmlDocument source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XmlElement source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this XmlNode source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this string source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this StringBuilder source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this char[] source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this byte[] source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this Stream source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this MemoryStream source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this TextReader source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this FileInfo source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this Uri source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this HttpResponseMessage source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this HttpContent source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this DirectoryInfo source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this JsonDocument source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    public static XElement AppendElementWithTextAndNamespaceAndAttributes(this object source, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndNamespaceAndAttributesPrivate(source, elementName, text, namespaceUri, attributes);
    }

    private static XElement AppendElementWithTextAndNamespaceAndAttributesPrivate(object? __xmlSource, string elementName, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); ArgumentNullException.ThrowIfNull(attributes); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, attributes.Select(__LocalFunction0), new XText(text ?? string.Empty))); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndNamespaceAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndNamespaceAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndNamespaceAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndNamespaceAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndNamespaceAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndNamespaceAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndNamespaceAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndNamespaceAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndNamespaceAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}