using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithNamespaceAndTextAndAttributesExtensions
    {
    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XDocument source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XElement source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XNode source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XContainer source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XmlDocument source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XmlElement source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this XmlNode source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this string source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this StringBuilder source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this char[] source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this byte[] source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this Stream source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this MemoryStream source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this TextReader source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this FileInfo source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this Uri source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this HttpResponseMessage source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this HttpContent source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this DirectoryInfo source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this JsonDocument source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    public static XElement AppendElementWithNamespaceAndTextAndAttributes(this object source, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndTextAndAttributesPrivate(source, elementName, namespaceUri, text, attributes);
    }

    private static XElement AppendElementWithNamespaceAndTextAndAttributesPrivate(object? __xmlSource, string elementName, string namespaceUri, string text, IEnumerable<XAttribute> attributes)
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
            throw new InvalidOperationException("A required argument for AppendElementWithNamespaceAndTextAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithNamespaceAndTextAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithNamespaceAndTextAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithNamespaceAndTextAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithNamespaceAndTextAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithNamespaceAndTextAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithNamespaceAndTextAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithNamespaceAndTextAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithNamespaceAndTextAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}