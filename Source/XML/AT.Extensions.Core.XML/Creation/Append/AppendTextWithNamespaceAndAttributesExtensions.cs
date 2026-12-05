using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithNamespaceAndAttributesExtensions
    {
    public static XElement AppendTextWithNamespaceAndAttributes(this XDocument source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XElement source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XNode source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XContainer source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XmlDocument source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XmlElement source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this XmlNode source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this string source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this StringBuilder source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this char[] source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this byte[] source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this Stream source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this MemoryStream source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this TextReader source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this FileInfo source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this Uri source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this HttpResponseMessage source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this HttpContent source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this DirectoryInfo source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this JsonDocument source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    public static XElement AppendTextWithNamespaceAndAttributes(this object source, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithNamespaceAndAttributesPrivate(source, text, namespaceUri, attributes);
    }

    private static XElement AppendTextWithNamespaceAndAttributesPrivate(object? __xmlSource, string text, string namespaceUri, IEnumerable<XAttribute> attributes)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); ArgumentNullException.ThrowIfNull(attributes); source.SetAttributeValue("xmlns", namespaceUri); foreach (var attribute in attributes) source.SetAttributeValue(attribute.Name, attribute.Value); source.Add(new XText(text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithNamespaceAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithNamespaceAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithNamespaceAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithNamespaceAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithNamespaceAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithNamespaceAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithNamespaceAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithNamespaceAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithNamespaceAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}