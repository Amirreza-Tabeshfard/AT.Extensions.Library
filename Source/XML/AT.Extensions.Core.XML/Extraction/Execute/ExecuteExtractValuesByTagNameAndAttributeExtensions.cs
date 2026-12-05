using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractValuesByTagNameAndAttributeExtensions
    {
    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XElement source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XNode source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XContainer source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XmlDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XmlElement source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this XmlNode source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this string source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this StringBuilder source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this char[] source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this byte[] source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this Stream source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this MemoryStream source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this TextReader source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this FileInfo source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this Uri source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this HttpResponseMessage source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this HttpContent source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this DirectoryInfo source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this JsonDocument source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    public static string? ExecuteExtractValuesByTagNameAndAttribute(this object source, string attributeName, string elementName, string value)
        {
        return ExecuteExtractValuesByTagNameAndAttributePrivate(source, attributeName, elementName, value);
    }

    private static string? ExecuteExtractValuesByTagNameAndAttributePrivate(object? __xmlSource, string attributeName, string elementName, string value)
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
            String __LocalFunction3(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractValuesByTagNameAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractValuesByTagNameAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractValuesByTagNameAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractValuesByTagNameAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractValuesByTagNameAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractValuesByTagNameAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractValuesByTagNameAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractValuesByTagNameAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractValuesByTagNameAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}