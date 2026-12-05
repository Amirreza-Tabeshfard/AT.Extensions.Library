using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractAttributeValueWithNamespaceExtensions
    {
    public static string? ExtractAttributeValueWithNamespace(this XDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XElement source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XNode source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XContainer source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XmlDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XmlElement source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this XmlNode source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this string source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this StringBuilder source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this char[] source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this byte[] source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this Stream source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this MemoryStream source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this TextReader source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this FileInfo source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this Uri source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this HttpResponseMessage source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this HttpContent source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this DirectoryInfo source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this JsonDocument source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    public static string? ExtractAttributeValueWithNamespace(this object source, string attributeName, string value, XNamespace xmlNamespace)
        {
        return ExtractAttributeValueWithNamespacePrivate(source, attributeName, value, xmlNamespace);
    }

    private static string? ExtractAttributeValueWithNamespacePrivate(object? __xmlSource, string attributeName, string value, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Where(__LocalFunction2).Select(__LocalFunction3).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            Boolean __LocalFunction2(XElement e)
                {
            return e.Name.Namespace == xmlNamespace;
            }
            String? __LocalFunction3(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractAttributeValueWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractAttributeValueWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractAttributeValueWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractAttributeValueWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractAttributeValueWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractAttributeValueWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractAttributeValueWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractAttributeValueWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractAttributeValueWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}