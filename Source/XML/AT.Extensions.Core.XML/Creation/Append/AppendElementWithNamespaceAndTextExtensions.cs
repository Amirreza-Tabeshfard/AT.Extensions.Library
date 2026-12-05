using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithNamespaceAndTextExtensions
    {
    public static XElement AppendElementWithNamespaceAndText(this XDocument source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XElement source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XNode source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XContainer source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XmlDocument source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XmlElement source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this XmlNode source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this string source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this StringBuilder source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this char[] source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this byte[] source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this Stream source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this MemoryStream source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this TextReader source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this FileInfo source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this Uri source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this HttpResponseMessage source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this HttpContent source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this DirectoryInfo source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this JsonDocument source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    public static XElement AppendElementWithNamespaceAndText(this object source, string elementName, string namespaceUri, string text)
        {
        return AppendElementWithNamespaceAndTextPrivate(source, elementName, namespaceUri, text);
    }

    private static XElement AppendElementWithNamespaceAndTextPrivate(object? __xmlSource, string elementName, string namespaceUri, string text)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.Add(new XElement(XNamespace.Get(namespaceUri) + elementName, text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithNamespaceAndText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithNamespaceAndText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithNamespaceAndText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithNamespaceAndText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithNamespaceAndText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithNamespaceAndText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithNamespaceAndText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithNamespaceAndText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithNamespaceAndText could not complete the requested XML operation.", exception);
        }
    }
}