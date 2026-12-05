using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendNamespaceWithPrefixAndElementExtensions
    {
    public static XElement AppendNamespaceWithPrefixAndElement(this XDocument source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XElement source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XNode source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XContainer source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XmlDocument source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XmlElement source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this XmlNode source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this string source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this StringBuilder source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this char[] source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this byte[] source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this Stream source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this MemoryStream source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this TextReader source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this FileInfo source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this Uri source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this HttpResponseMessage source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this HttpContent source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this DirectoryInfo source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this JsonDocument source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    public static XElement AppendNamespaceWithPrefixAndElement(this object source, string prefix, string namespaceUri, string elementName, string? text = null)
        {
        return AppendNamespaceWithPrefixAndElementPrivate(source, prefix, namespaceUri, elementName, text);
    }

    private static XElement AppendNamespaceWithPrefixAndElementPrivate(object? __xmlSource, string prefix, string namespaceUri, string elementName, string? text)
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
            if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("A non-empty value is required.", nameof(prefix)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); var ns = XNamespace.Get(namespaceUri); source.SetAttributeValue(XNamespace.Xmlns + prefix, namespaceUri); source.Add(new XElement(ns + elementName, text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendNamespaceWithPrefixAndElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendNamespaceWithPrefixAndElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendNamespaceWithPrefixAndElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendNamespaceWithPrefixAndElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendNamespaceWithPrefixAndElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendNamespaceWithPrefixAndElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendNamespaceWithPrefixAndElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendNamespaceWithPrefixAndElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendNamespaceWithPrefixAndElement could not complete the requested XML operation.", exception);
        }
    }
}