using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithNamespaceExtensions
    {
    public static XElement CreateElementWithNamespace(this string elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this StringBuilder elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this char[] elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this byte[] elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this XDocument elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this XElement elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this XmlDocument elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this XmlNode elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this Stream elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this MemoryStream elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this TextReader elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this FileInfo elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this Uri elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    public static XElement CreateElementWithNamespace(this object elementName, XNamespace xmlNamespace, string? value = null)
        {
        return CreateElementWithNamespacePrivate(elementName, xmlNamespace, value);
    }

    private static XElement CreateElementWithNamespacePrivate(object? __xmlSource, XNamespace xmlNamespace, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(xmlNamespace); return new XElement(xmlNamespace + elementName, value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}