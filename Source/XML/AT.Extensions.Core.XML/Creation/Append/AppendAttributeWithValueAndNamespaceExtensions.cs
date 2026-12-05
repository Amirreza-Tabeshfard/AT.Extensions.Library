using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendAttributeWithValueAndNamespaceExtensions
    {
    public static XElement AppendAttributeWithValueAndNamespace(this XDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XElement source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XNode source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XContainer source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XmlDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XmlElement source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this XmlNode source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this string source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this StringBuilder source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this char[] source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this byte[] source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this Stream source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this MemoryStream source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this TextReader source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this FileInfo source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this Uri source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this HttpResponseMessage source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this HttpContent source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this DirectoryInfo source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this JsonDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static XElement AppendAttributeWithValueAndNamespace(this object source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return AppendAttributeWithValueAndNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    private static XElement AppendAttributeWithValueAndNamespacePrivate(object? __xmlSource, string attributeName, string value, XNamespace xmlNamespace)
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
            if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); ArgumentNullException.ThrowIfNull(xmlNamespace); source.SetAttributeValue(xmlNamespace + attributeName, value); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendAttributeWithValueAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendAttributeWithValueAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendAttributeWithValueAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendAttributeWithValueAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendAttributeWithValueAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendAttributeWithValueAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendAttributeWithValueAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendAttributeWithValueAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendAttributeWithValueAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}