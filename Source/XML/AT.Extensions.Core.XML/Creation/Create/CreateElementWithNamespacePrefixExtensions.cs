using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithNamespacePrefixExtensions
    {
    public static XElement CreateElementWithNamespacePrefix(this string elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this StringBuilder elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this char[] elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this byte[] elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this XDocument elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this XElement elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this XmlDocument elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this XmlNode elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this Stream elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this MemoryStream elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this TextReader elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this FileInfo elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this Uri elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespacePrefix(this object elementName, string prefix, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrefixPrivate(elementName, prefix, xmlNamespace, value);
    }

    private static XElement CreateElementWithNamespacePrefixPrivate(object? __xmlSource, string prefix, XNamespace xmlNamespace, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("A non-empty value is required.", nameof(prefix)); ArgumentNullException.ThrowIfNull(xmlNamespace); return new XElement(xmlNamespace + elementName, new XAttribute(XNamespace.Xmlns + prefix, xmlNamespace.NamespaceName), value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithNamespacePrefix was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithNamespacePrefix is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithNamespacePrefix.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithNamespacePrefix.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithNamespacePrefix.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithNamespacePrefix completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithNamespacePrefix.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithNamespacePrefix could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithNamespacePrefix could not complete the requested XML operation.", exception);
        }
    }
}