using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementTextByAttributeExtensions
    {
    public static string? ExecuteExtractChildElementTextByAttribute(this XDocument source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XElement source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XNode source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XContainer source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XmlDocument source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XmlElement source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this XmlNode source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this string source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this StringBuilder source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this char[] source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this byte[] source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this Stream source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this MemoryStream source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this TextReader source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this FileInfo source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this Uri source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this HttpResponseMessage source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this HttpContent source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this DirectoryInfo source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this JsonDocument source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractChildElementTextByAttribute(this object source, string attributeName, string value)
        {
        return ExecuteExtractChildElementTextByAttributePrivate(source, attributeName, value);
    }

    private static string? ExecuteExtractChildElementTextByAttributePrivate(object? __xmlSource, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction2(XElement e)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementTextByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementTextByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementTextByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementTextByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementTextByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementTextByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementTextByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementTextByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementTextByAttribute could not complete the requested XML operation.", exception);
        }
    }
}