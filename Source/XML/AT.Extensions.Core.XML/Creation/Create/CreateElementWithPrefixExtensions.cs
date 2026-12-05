using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithPrefixExtensions
    {
    public static XElement CreateElementWithPrefix(this string elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this StringBuilder elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this char[] elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this byte[] elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this XDocument elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this XElement elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this XmlDocument elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this XmlNode elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this Stream elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this MemoryStream elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this TextReader elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this FileInfo elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this Uri elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    public static XElement CreateElementWithPrefix(this object elementName, string prefix, string namespaceUri, string? value = null)
        {
        return CreateElementWithPrefixPrivate(elementName, prefix, namespaceUri, value);
    }

    private static XElement CreateElementWithPrefixPrivate(object? __xmlSource, string prefix, string namespaceUri, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentException("A non-empty value is required.", nameof(prefix)); if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); var ns = XNamespace.Get(namespaceUri); return new XElement(ns + elementName, new XAttribute(XNamespace.Xmlns + prefix, namespaceUri), value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithPrefix was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithPrefix is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithPrefix.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithPrefix.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithPrefix.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithPrefix completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithPrefix.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithPrefix could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithPrefix could not complete the requested XML operation.", exception);
        }
    }
}