using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithNamespaceAndAttributesExtensions
    {
    public static XElement AppendElementWithNamespaceAndAttributes(this XDocument source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XElement source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XNode source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XContainer source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XmlDocument source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XmlElement source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this XmlNode source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this string source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this StringBuilder source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this char[] source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this byte[] source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this Stream source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this MemoryStream source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this TextReader source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this FileInfo source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this Uri source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this HttpResponseMessage source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this HttpContent source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this DirectoryInfo source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this JsonDocument source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    public static XElement AppendElementWithNamespaceAndAttributes(this object source, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithNamespaceAndAttributesPrivate(source, elementName, namespaceUri, attributes);
    }

    private static XElement AppendElementWithNamespaceAndAttributesPrivate(object? __xmlSource, string elementName, string namespaceUri, IEnumerable<XAttribute> attributes)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); ArgumentNullException.ThrowIfNull(attributes); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, attributes.Select(__LocalFunction0))); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithNamespaceAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithNamespaceAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithNamespaceAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithNamespaceAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithNamespaceAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithNamespaceAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithNamespaceAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithNamespaceAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithNamespaceAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}