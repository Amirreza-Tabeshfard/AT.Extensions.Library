using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractAttributeValueByTagNameAndAttributeExtensions
    {
    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XElement source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XNode source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XContainer source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XmlDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XmlElement source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this XmlNode source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this string source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this StringBuilder source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this char[] source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this byte[] source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this Stream source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this MemoryStream source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this TextReader source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this FileInfo source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this Uri source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this HttpResponseMessage source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this HttpContent source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this DirectoryInfo source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this JsonDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractAttributeValueByTagNameAndAttribute(this object source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractAttributeValueByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    private static string? ExecuteExtractAttributeValueByTagNameAndAttributePrivate(object? __xmlSource, string attributeName, string elementName, string value)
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
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction2(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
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
            throw new InvalidOperationException("A required argument for ExecuteExtractAttributeValueByTagNameAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractAttributeValueByTagNameAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractAttributeValueByTagNameAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractAttributeValueByTagNameAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractAttributeValueByTagNameAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractAttributeValueByTagNameAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractAttributeValueByTagNameAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractAttributeValueByTagNameAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractAttributeValueByTagNameAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}