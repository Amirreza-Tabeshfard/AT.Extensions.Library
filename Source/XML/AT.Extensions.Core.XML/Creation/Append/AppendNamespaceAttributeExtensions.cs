using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendNamespaceAttributeExtensions
    {
    public static XElement AppendNamespaceAttribute(this XDocument source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XElement source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XNode source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XContainer source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XmlDocument source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XmlElement source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this XmlNode source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this string source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this StringBuilder source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this char[] source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this byte[] source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this Stream source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this MemoryStream source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this TextReader source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this FileInfo source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this Uri source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this HttpResponseMessage source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this HttpContent source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this DirectoryInfo source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this JsonDocument source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    public static XElement AppendNamespaceAttribute(this object source, string prefix, string namespaceUri)
        {
        return AppendNamespaceAttributePrivate(source, prefix, namespaceUri);
    }

    private static XElement AppendNamespaceAttributePrivate(object? __xmlSource, string prefix, string namespaceUri)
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
            if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("A non-empty value is required.", nameof(prefix)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); source.SetAttributeValue(XNamespace.Xmlns + prefix, namespaceUri); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendNamespaceAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendNamespaceAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendNamespaceAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendNamespaceAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendNamespaceAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendNamespaceAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendNamespaceAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendNamespaceAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendNamespaceAttribute could not complete the requested XML operation.", exception);
        }
    }
}